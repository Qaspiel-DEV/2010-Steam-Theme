// 2010 Steam Theme - setup wizard (styled after the Steam installer of 2009-2022) and silent updater.
// Build: see build.ps1. The theme itself is embedded as the resource "theme.zip".
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Web.Script.Serialization;
using System.Windows.Forms;
using Microsoft.Win32;

static class App
{
    public const string Owner = "Qaspiel-DEV";
    public const string Repo = "2010-Steam-Theme";
    public const string ThemeId = "2010-Steam-Theme";   // folder name = Millennium theme id
    public const string Title = "2010 Steam Theme";
    public const string TaskName = "2010 Steam Theme Updater";

    [STAThread]
    static int Main(string[] args)
    {
        ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072 | SecurityProtocolType.Tls;
        Options o = new Options();
        bool silent = false, update = false, uninstall = false, background = false;
        foreach (string a0 in args)
        {
            string a = a0.Trim();
            string l = a.ToLowerInvariant();
            if (l == "/s" || l == "/silent") silent = true;
            else if (l == "/update") update = true;
            else if (l == "/background") background = true;
            else if (l == "/noicons") o.Icons = false;
            else if (l == "/nobackground") o.NoBackground = true;
            else if (l == "/uninstall") uninstall = true;
            else if (l == "/2015") o.Blue2015 = true;
            else if (l == "/nobase") o.ColourBase = false;
            else if (l == "/noupdater") o.AutoUpdate = false;
            else if (l == "/nostart") o.StartSteam = false;
            else if (l.StartsWith("/steam=")) o.SteamPath = a.Substring(7).Trim('"');
        }
        if (string.IsNullOrEmpty(o.SteamPath)) o.SteamPath = Core.FindSteam();

        if (background) return Core.Background(o.SteamPath);
        if (update) return Core.Update(o.SteamPath) ? 0 : 1;
        if (uninstall && silent) { try { Core.Uninstall(o.SteamPath, delegate(string s) { }); return 0; } catch { return 1; } }
        if (silent)
        {
            string err = Core.Check(o.SteamPath);
            if (err != null) { Console.Error.WriteLine(err); return 2; }
            try { Core.Install(o, delegate(int p, string s) { }); return 0; }
            catch (Exception e) { Core.Log("install failed: " + e); return 3; }
        }
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Application.Run(new Wizard(o));
        return 0;
    }
}

class Options
{
    public string SteamPath;
    public bool Blue2015 = false;
    public bool ColourBase = true;
    public bool AutoUpdate = true;
    public bool StartSteam = true;
    public bool Icons = true;
    public bool NoBackground = false;   // test switch: do not save settings, sign-in entry or start the helper
}

static class Core
{
    static string LogFile
    {
        get
        {
            string d = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), App.Title);
            Directory.CreateDirectory(d);
            return Path.Combine(d, "setup.log");
        }
    }

    public static void Log(string s)
    {
        try { File.AppendAllText(LogFile, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "  " + s + "\r\n"); } catch { }
    }

    public static string FindSteam()
    {
        string[] keys = { @"HKEY_CURRENT_USER\Software\Valve\Steam|SteamPath", @"HKEY_LOCAL_MACHINE\SOFTWARE\WOW6432Node\Valve\Steam|InstallPath", @"HKEY_LOCAL_MACHINE\SOFTWARE\Valve\Steam|InstallPath" };
        foreach (string k in keys)
        {
            try
            {
                string[] p = k.Split('|');
                object v = Registry.GetValue(p[0], p[1], null);
                if (v != null)
                {
                    string path = Path.GetFullPath(v.ToString().Replace('/', '\\'));
                    if (File.Exists(Path.Combine(path, "steam.exe"))) return path;
                }
            }
            catch { }
        }
        return null;
    }

    public static bool HasMillennium(string steam)
    {
        if (string.IsNullOrEmpty(steam)) return false;
        string m = Path.Combine(steam, "millennium");
        return File.Exists(Path.Combine(m, "config", "config.json")) || Directory.Exists(Path.Combine(m, "lib")) || Directory.Exists(Path.Combine(m, "themes"));
    }

    // returns null when the folder is a Steam folder with Millennium, otherwise a message
    public static string Check(string steam)
    {
        if (string.IsNullOrEmpty(steam) || !File.Exists(Path.Combine(steam, "steam.exe"))) return "Steam was not found in that folder.";
        if (!HasMillennium(steam)) return "Millennium is not installed in that Steam folder. Install Millennium first (steambrew.app), start Steam once, then run this setup again.";
        return null;
    }

    public static string ThemeDir(string steam) { return Path.Combine(steam, "millennium", "themes", App.ThemeId); }

    static bool SteamRunning(string steam)
    {
        string root = Path.GetFullPath(steam).TrimEnd('\\') + "\\";
        foreach (Process p in Process.GetProcesses())
        {
            try
            {
                string n = p.ProcessName.ToLowerInvariant();
                if (n != "steam" && n != "steamwebhelper") continue;
                string f = null;
                try { f = p.MainModule.FileName; } catch { }
                if (f == null || f.StartsWith(root, StringComparison.OrdinalIgnoreCase)) return true;
            }
            catch { }
        }
        return false;
    }

    public static bool StopSteam(string steam, Action<string> say)
    {
        if (!SteamRunning(steam)) return true;
        say("Closing Steam...");
        try { Process.Start(Path.Combine(steam, "steam.exe"), "-shutdown"); } catch { }
        for (int i = 0; i < 60; i++) { Thread.Sleep(500); if (!SteamRunning(steam)) { Thread.Sleep(1500); return true; } }
        return !SteamRunning(steam);
    }

    public static string LatestCommit()
    {
        try
        {
            HttpWebRequest r = (HttpWebRequest)WebRequest.Create("https://api.github.com/repos/" + App.Owner + "/" + App.Repo + "/commits/main");
            r.UserAgent = "2010-Steam-Theme-Setup"; r.Accept = "application/vnd.github.sha"; r.Timeout = 15000;
            using (WebResponse w = r.GetResponse())
            using (StreamReader sr = new StreamReader(w.GetResponseStream()))
            {
                string s = sr.ReadToEnd().Trim();
                if (s.Length == 40) return s;
            }
        }
        catch (Exception e) { Log("latest commit: " + e.Message); }
        return null;
    }

    static void ExtractZip(Stream zip, string dest, bool stripRoot, Action<int> progress)
    {
        using (ZipArchive za = new ZipArchive(zip, ZipArchiveMode.Read))
        {
            int n = 0, total = za.Entries.Count;
            foreach (ZipArchiveEntry e in za.Entries)
            {
                n++;
                string name = e.FullName.Replace('/', '\\');
                if (stripRoot) { int i = name.IndexOf('\\'); if (i < 0) continue; name = name.Substring(i + 1); }
                if (name.Length == 0) continue;
                string target = Path.GetFullPath(Path.Combine(dest, name));
                if (!target.StartsWith(Path.GetFullPath(dest), StringComparison.OrdinalIgnoreCase)) continue;
                if (name.EndsWith("\\")) { Directory.CreateDirectory(target); continue; }
                Directory.CreateDirectory(Path.GetDirectoryName(target));
                if (File.Exists(target)) File.SetAttributes(target, FileAttributes.Normal);
                e.ExtractToFile(target, true);
                if (progress != null && n % 20 == 0) progress(n * 100 / total);
            }
        }
    }

    static void WriteMetadata(string dir, string commit)
    {
        string json = "{\r\n    \"commit\": \"" + commit + "\",\r\n    \"owner\": \"" + App.Owner + "\",\r\n    \"repo\": \"" + App.Repo + "\"\r\n}";
        File.WriteAllText(Path.Combine(dir, "metadata.json"), json, new UTF8Encoding(false));
    }

    static Dictionary<string, object> Sub(Dictionary<string, object> d, string k)
    {
        object v;
        if (d.TryGetValue(k, out v) && v is Dictionary<string, object>) return (Dictionary<string, object>)v;
        Dictionary<string, object> n = new Dictionary<string, object>();
        d[k] = n;
        return n;
    }

    static void EditConfig(string steam, Options o, bool activate)
    {
        string cfg = Path.Combine(steam, "millennium", "config", "config.json");
        JavaScriptSerializer js = new JavaScriptSerializer(); js.MaxJsonLength = int.MaxValue;
        Dictionary<string, object> root = new Dictionary<string, object>();
        if (File.Exists(cfg))
        {
            string bak = cfg + ".before-2010-steam-theme";
            if (!File.Exists(bak)) File.Copy(cfg, bak);
            try { root = js.Deserialize<Dictionary<string, object>>(File.ReadAllText(cfg)); } catch { root = new Dictionary<string, object>(); }
        }
        Dictionary<string, object> general = Sub(root, "general");
        general["injectCSS"] = true; general["injectJavascript"] = true;
        Dictionary<string, object> themes = Sub(root, "themes");
        themes["allowedScripts"] = true; themes["allowedStyles"] = true;
        if (activate) themes["activeTheme"] = App.ThemeId;
        Dictionary<string, object> cond = Sub(themes, "conditions");
        Dictionary<string, object> mine = Sub(cond, App.ThemeId);
        mine["2015 Theme"] = o.Blue2015 ? "yes" : "no";
        mine["Game page colour base"] = o.ColourBase ? "yes" : "no";
        Directory.CreateDirectory(Path.GetDirectoryName(cfg));
        File.WriteAllText(cfg, js.Serialize(root), new UTF8Encoding(false));
    }

    static string InstalledExe()
    {
        return Path.Combine(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), App.Title), "2010-Steam-Theme-Setup.exe");
    }

    static int RunHidden(string file, string args)
    {
        ProcessStartInfo psi = new ProcessStartInfo(file, args);
        psi.CreateNoWindow = true; psi.UseShellExecute = false; psi.RedirectStandardOutput = true; psi.RedirectStandardError = true;
        using (Process p = Process.Start(psi)) { p.StandardOutput.ReadToEnd(); p.StandardError.ReadToEnd(); p.WaitForExit(); return p.ExitCode; }
    }

    // per-user sign-in entry (no administrator rights needed)
    static void SetUpdaterTask(bool on)
    {
        RegistryKey run = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run");
        if (!on) { run.DeleteValue(App.TaskName, false); run.Close(); return; }
        string exe = InstalledExe();
        Directory.CreateDirectory(Path.GetDirectoryName(exe));
        string me = Assembly.GetExecutingAssembly().Location;
        if (!string.Equals(Path.GetFullPath(me), Path.GetFullPath(exe), StringComparison.OrdinalIgnoreCase)) File.Copy(me, exe, true);
        run.SetValue(App.TaskName, "\"" + exe + "\" /background");
        run.Close();
    }

    public static void Install(Options o, Action<int, string> prog)
    {
        string steam = o.SteamPath;
        Log("install into " + steam);
        prog(2, "Checking Steam...");
        if (!StopSteam(steam, delegate(string s) { prog(5, s); })) throw new Exception("Steam could not be closed. Close Steam and try again.");
        string dir = ThemeDir(steam);
        Directory.CreateDirectory(dir);
        prog(10, "Copying theme files...");
        using (Stream s = Assembly.GetExecutingAssembly().GetManifestResourceStream("theme.zip"))
        {
            ExtractZip(s, dir, false, delegate(int p) { prog(10 + p * 60 / 100, "Copying theme files..."); });
        }
        prog(72, "Registering the theme with Millennium...");
        string commit = LatestCommit();
        if (commit == null)
        {
            using (Stream s = Assembly.GetExecutingAssembly().GetManifestResourceStream("commit.txt"))
            using (StreamReader sr = new StreamReader(s)) commit = sr.ReadToEnd().Trim();
        }
        WriteMetadata(dir, commit);
        prog(80, "Applying your options...");
        EditConfig(steam, o, true);
        if (o.Icons)
        {
            prog(84, "Applying the 2010 Steam icons...");
            try { Icons.Pass(steam, true); Icons.FixShortcuts(steam); } catch (Exception e) { Log("icons: " + e.Message); }
        }
        if (o.NoBackground) { prog(100, "Completed"); return; }
        prog(92, "Saving settings...");
        Dictionary<string, string> kv = new Dictionary<string, string>();
        kv["steam"] = steam; kv["updates"] = o.AutoUpdate ? "1" : "0"; kv["icons"] = o.Icons ? "1" : "0";
        try { Settings.Save(kv); } catch (Exception e) { Log("settings: " + e.Message); }
        try { SetUpdaterTask(o.AutoUpdate || o.Icons); if (o.AutoUpdate || o.Icons) StartBackground(); } catch (Exception e) { Log("background helper: " + e.Message); }
        prog(100, "Completed");
        Log("install done, commit " + commit);
    }

    static void StartBackground()
    {
        string exe = InstalledExe();
        if (File.Exists(exe)) { ProcessStartInfo psi = new ProcessStartInfo(exe, "/background"); psi.CreateNoWindow = true; psi.UseShellExecute = false; Process.Start(psi); }
    }

    // sign-in helper: one update check, then (if chosen) keeps the 2010 icons in place for as long as Windows is running
    public static int Background(string steam)
    {
        string sp = Settings.Get("steam", "");
        if (!string.IsNullOrEmpty(sp) && File.Exists(Path.Combine(sp, "steam.exe"))) steam = sp;
        if (string.IsNullOrEmpty(steam)) return 1;
        if (Settings.Get("updates", true)) Update(steam);
        if (Settings.Get("icons", true)) Icons.Guard(steam);
        return 0;
    }

    static void StopBackground()
    {
        int me = Process.GetCurrentProcess().Id;
        foreach (Process p in Process.GetProcessesByName("2010-Steam-Theme-Setup"))
            if (p.Id != me) { try { p.Kill(); } catch { } }
    }

    public static void Uninstall(string steam, Action<string> say)
    {
        try { SetUpdaterTask(false); } catch { }
        try { StopBackground(); } catch { }
        if (string.IsNullOrEmpty(steam)) return;
        StopSteam(steam, say);
        string cfg = Path.Combine(steam, "millennium", "config", "config.json");
        if (File.Exists(cfg))
        {
            JavaScriptSerializer js = new JavaScriptSerializer(); js.MaxJsonLength = int.MaxValue;
            Dictionary<string, object> root = js.Deserialize<Dictionary<string, object>>(File.ReadAllText(cfg));
            Dictionary<string, object> themes = Sub(root, "themes");
            if (themes.ContainsKey("activeTheme") && App.ThemeId.Equals(themes["activeTheme"])) themes["activeTheme"] = "__default__";
            File.WriteAllText(cfg, js.Serialize(root), new UTF8Encoding(false));
        }
        try { Icons.Restore(steam); } catch (Exception e) { Log("restore icons: " + e.Message); }
        string dir = ThemeDir(steam);
        if (Directory.Exists(dir)) Directory.Delete(dir, true);
    }

    // Silent update: used by the sign-in task. Millennium's own updater does the same once the theme is in its community store.
    public static bool Update(string steam)
    {
        try
        {
            if (string.IsNullOrEmpty(steam)) return false;
            string dir = ThemeDir(steam);
            string meta = Path.Combine(dir, "metadata.json");
            if (!File.Exists(meta)) return false;
            JavaScriptSerializer js = new JavaScriptSerializer();
            Dictionary<string, object> m = js.Deserialize<Dictionary<string, object>>(File.ReadAllText(meta));
            string have = m.ContainsKey("commit") ? Convert.ToString(m["commit"]) : "";
            string latest = LatestCommit();
            if (latest == null || latest == have) return true;
            Log("updating " + have + " -> " + latest);
            string tmp = Path.Combine(Path.GetTempPath(), "2010-steam-theme-" + latest + ".zip");
            using (WebClient wc = new WebClient())
            {
                wc.Headers[HttpRequestHeader.UserAgent] = "2010-Steam-Theme-Setup";
                wc.DownloadFile("https://github.com/" + App.Owner + "/" + App.Repo + "/archive/" + latest + ".zip", tmp);
            }
            using (FileStream fs = File.OpenRead(tmp)) ExtractZip(fs, dir, true, null);
            try { File.Delete(tmp); } catch { }
            WriteMetadata(dir, latest);
            Log("updated to " + latest);
            return true;
        }
        catch (Exception e) { Log("update failed: " + e.Message); return false; }
    }
}

// ---------------------------------------------------------------------------------------------------- wizard

class Wizard : Form
{
    const int W = 497, H = 372, HEADER = 58;
    Options o;
    Panel header; string hTitle = "", hSub = "";
    Panel[] pages = new Panel[6];
    int page = 0;
    Button back, next, cancel;
    Label lblMill, lblLoc;
    TextBox txtSteam;
    CheckBox chkAccept, chkBlue, chkBase, chkAuto, chkStart, chkIcons;
    Label status; ProgressBar bar;
    bool installing, done;
    string error;

    public Wizard(Options opts)
    {
        o = opts;
        Text = App.Title + " Setup";
        Font = new Font("Tahoma", 8.25f);
        FormBorderStyle = FormBorderStyle.FixedDialog; MaximizeBox = false; MinimizeBox = true;
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(W, H);
        BackColor = SystemColors.Control;
        try { Icon = Icon.ExtractAssociatedIcon(Assembly.GetExecutingAssembly().Location); } catch { }

        header = new Panel(); header.SetBounds(0, 0, W, HEADER); header.BackColor = Color.White; header.Paint += PaintHeader; Controls.Add(header);
        Panel line = new Panel(); line.SetBounds(0, HEADER, W, 2); line.Paint += delegate(object s, PaintEventArgs e) { e.Graphics.DrawLine(SystemPens.ControlDark, 0, 0, W, 0); e.Graphics.DrawLine(Pens.White, 0, 1, W, 1); }; Controls.Add(line);
        Panel foot = new Panel(); foot.SetBounds(0, H - 46, W, 2); foot.Paint += delegate(object s, PaintEventArgs e) { e.Graphics.DrawLine(SystemPens.ControlDark, 0, 0, W, 0); e.Graphics.DrawLine(Pens.White, 0, 1, W, 1); }; Controls.Add(foot);

        back = MakeBtn("< Back", W - 75 * 3 - 8 * 2 - 10 + 0);
        next = MakeBtn("Next >", W - 75 * 2 - 8 - 10 + 0);
        cancel = MakeBtn("Cancel", W - 75 - 10);
        back.Click += delegate { Go(page - 1); };
        next.Click += OnNext;
        cancel.Click += delegate { Close(); };
        AcceptButton = next;

        BuildPages();
        Go(0);
        FormClosing += OnClosing;
    }

    Button MakeBtn(string t, int x)
    {
        Button b = new Button(); b.Text = t; b.SetBounds(x, H - 34, 75, 23); b.FlatStyle = FlatStyle.System; Controls.Add(b); return b;
    }

    void PaintHeader(object s, PaintEventArgs e)
    {
        Graphics g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias;
        using (Brush b = new SolidBrush(Color.Black)) g.FillRectangle(b, 0, 0, 150, HEADER);
        // emblem: ring with a piston, drawn here (not Valve's logo)
        using (Pen p = new Pen(Color.White, 3f)) g.DrawEllipse(p, 14, 12, 34, 34);
        using (Brush b = new SolidBrush(Color.White)) { g.FillEllipse(b, 22, 20, 18, 18); g.FillEllipse(b, 6, 38, 12, 12); }
        using (Pen p = new Pen(Color.White, 3f)) g.DrawLine(p, 14, 44, 24, 34);
        using (Brush b = new SolidBrush(Color.Black)) g.FillEllipse(b, 28, 26, 6, 6);
        using (Font f = new Font("Arial", 11f, FontStyle.Bold)) g.DrawString("2010", f, Brushes.White, 56, 10);
        using (Font f = new Font("Arial", 8f, FontStyle.Bold)) g.DrawString("STEAM THEME", f, Brushes.White, 57, 30);
        using (Font f = new Font("Tahoma", 8.25f, FontStyle.Bold)) g.DrawString(hTitle, f, Brushes.Black, 162, 14);
        using (Font f = new Font("Tahoma", 8.25f)) g.DrawString(hSub, f, Brushes.Black, new RectangleF(172, 30, W - 180, 26));
    }

    Panel NewPage()
    {
        Panel p = new Panel(); p.SetBounds(0, HEADER + 2, W, H - HEADER - 2 - 46); p.Visible = false; Controls.Add(p); return p;
    }

    Label Lbl(Panel p, string t, int x, int y, int w, int h)
    {
        Label l = new Label(); l.Text = t; l.SetBounds(x, y, w, h); l.AutoSize = false; l.FlatStyle = FlatStyle.System; p.Controls.Add(l); return l;
    }

    CheckBox Chk(Panel p, string t, int x, int y, int w, bool v)
    {
        CheckBox c = new CheckBox(); c.Text = t; c.SetBounds(x, y, w, 18); c.Checked = v; c.FlatStyle = FlatStyle.System; p.Controls.Add(c); return c;
    }

    void BuildPages()
    {
        // 0 welcome
        Panel p = NewPage(); pages[0] = p;
        Lbl(p, "This wizard installs the 2010 Steam Theme.\r\n\r\nIt restyles Steam's Library, Store and Community pages to look the way they did from 2010 to 2014: the old game list and game pages, Recent News, the SHOW menu, the Grid and List views, and the classic store.\r\n\r\nThe theme runs on Millennium, which must already be installed. Steam will be closed while the theme is copied and can be started again when setup is done.\r\n\r\nClick Next to continue.", 20, 16, W - 40, 170);
        lblMill = Lbl(p, "", 20, 200, W - 40, 40);

        // 1 notice
        p = NewPage(); pages[1] = p;
        Lbl(p, "Please review the credits and notice below. You must accept it to continue.", 20, 12, W - 40, 28);
        TextBox tb = new TextBox(); tb.Multiline = true; tb.ReadOnly = true; tb.ScrollBars = ScrollBars.Vertical; tb.SetBounds(20, 44, W - 40, 150); tb.BackColor = Color.White;
        tb.Text = "CREDITS AND NOTICE\r\n\r\n" +
            "The 2010 Steam Theme is based on Classic Steam Library by naii_ (eyedine2) and extends it with the 2010-2014 library layout, store, community and installer.\r\n\r\n" +
            "Steam, the Steam logo and the Steam client interface of 2010 and 2014 (including the colour images, masks, icons and layouts that this theme recreates) are the property of Valve Corporation. This theme is a fan-made restyle. It is not made, endorsed or supported by Valve, and Valve artwork in it is used only to recreate the old look and will be removed on request.\r\n\r\n" +
            "The theme only changes how Steam looks. It does not touch your games or accounts. Its files live in Millennium's theme folder. If you choose the 2010 Steam icons, setup also replaces the icon images inside steam.exe and Steam's web helper (same file size, a .backup copy is kept) and Steam's tray icon files. It is provided as is, without any warranty. Steam updates can break parts of it until the theme is updated.\r\n\r\n" +
            "Source and updates: github.com/" + App.Owner + "/" + App.Repo;
        p.Controls.Add(tb);
        chkAccept = Chk(p, "I &understand and accept this notice", 20, 204, W - 40, false);
        chkAccept.CheckedChanged += delegate { UpdateButtons(); };

        // 2 location
        p = NewPage(); pages[2] = p;
        Lbl(p, "Setup will install the theme into the Millennium themes folder of the Steam installation below. To install into a different Steam folder, click Browse and select it.", 20, 14, W - 40, 44);
        Lbl(p, "Steam folder", 20, 72, 200, 15);
        txtSteam = new TextBox(); txtSteam.SetBounds(20, 90, W - 40 - 85, 21); txtSteam.Text = o.SteamPath ?? ""; p.Controls.Add(txtSteam);
        txtSteam.TextChanged += delegate { o.SteamPath = txtSteam.Text.Trim(); CheckLocation(); UpdateButtons(); };
        Button br = new Button(); br.Text = "Browse..."; br.SetBounds(W - 20 - 75, 89, 75, 23); br.FlatStyle = FlatStyle.System; p.Controls.Add(br);
        br.Click += delegate
        {
            using (FolderBrowserDialog d = new FolderBrowserDialog())
            {
                d.Description = "Select your Steam folder (the one that contains steam.exe)";
                if (!string.IsNullOrEmpty(txtSteam.Text) && Directory.Exists(txtSteam.Text)) d.SelectedPath = txtSteam.Text;
                if (d.ShowDialog(this) == DialogResult.OK) txtSteam.Text = d.SelectedPath;
            }
        };
        lblLoc = Lbl(p, "", 20, 124, W - 40, 60);
        Lbl(p, "Space required: 15 MB", 20, 196, 300, 15);

        // 3 options
        p = NewPage(); pages[3] = p;
        Lbl(p, "Choose how the theme should look and behave. You can change the first two later in Steam's settings.", 20, 12, W - 40, 30);
        chkBlue = Chk(p, "Use the bluer 2015 colours instead of the 2013 greys", 30, 50, W - 60, o.Blue2015);
        chkBase = Chk(p, "Show the coloured base behind the game page art (as in 2010)", 30, 76, W - 60, o.ColourBase);
        chkAuto = Chk(p, "Keep the theme up to date automatically (checks GitHub when you sign in to Windows)", 30, 102, W - 60, o.AutoUpdate);
        chkIcons = Chk(p, "Use the 2010 Steam icons (taskbar, title bar, Alt+Tab, tray)", 30, 128, W - 60, o.Icons);
        Lbl(p, "The icons are written into steam.exe and Steam's web helper without changing their size (backups are kept as .backup), and a small helper keeps them in place after Steam updates. Game icons in the left list follow Steam's own setting: Settings > Library > Show game icons in the left column.\r\n\r\nSetup will close Steam if it is running.", 30, 156, W - 60, 100);

        // 4 installing
        p = NewPage(); pages[4] = p;
        status = Lbl(p, "Preparing...", 20, 20, W - 40, 30);
        bar = new ProgressBar(); bar.SetBounds(20, 60, W - 40, 20); p.Controls.Add(bar);

        // 5 finish
        p = NewPage(); pages[5] = p;
        Lbl(p, "", 20, 16, W - 40, 20).Name = "finTitle";
        Label fin = Lbl(p, "", 20, 16, W - 40, 130); fin.Name = "finText";
        chkStart = Chk(p, "Start Steam now", 20, 160, W - 40, o.StartSteam);
        Lbl(p, "To change options later, open Steam and go to Settings > Millennium > Themes. Choose the cog next to \"" + App.Title + "\" to switch the 2015 colours and the colour base on or off. Updates arrive through Millennium (Settings > Millennium > Updates) or automatically at sign-in if you left that option ticked. To go back to Steam's own icons or stop the helper, run this setup again and untick the option.", 20, 188, W - 40, 80).Name = "finRemind";
    }

    void CheckLocation()
    {
        string err = Core.Check(o.SteamPath);
        if (lblLoc != null) { lblLoc.Text = err == null ? "Steam and Millennium were found. The theme will be installed to:\r\n" + Core.ThemeDir(o.SteamPath) : err; lblLoc.ForeColor = err == null ? Color.FromArgb(0, 110, 0) : Color.Firebrick; }
        if (lblMill != null)
        {
            string e2 = Core.Check(Core.FindSteam());
            lblMill.Text = e2 == null ? "Millennium was found. Setup is ready to install." : (Core.FindSteam() == null ? "Steam was not found automatically. You can choose its folder on the next pages." : "Millennium was not found in your Steam folder. Install it first (steambrew.app), start Steam once, then run this setup again.");
            lblMill.ForeColor = e2 == null ? Color.FromArgb(0, 110, 0) : Color.Firebrick;
        }
    }

    void SetHeader(string t, string s) { hTitle = t; hSub = s; header.Invalidate(); }

    void Go(int n)
    {
        page = n;
        for (int i = 0; i < pages.Length; i++) pages[i].Visible = i == n;
        switch (n)
        {
            case 0: SetHeader("Welcome", "Welcome to the " + App.Title + " Setup."); CheckLocation(); break;
            case 1: SetHeader("Credits and Notice", "Please review the credits and notice before installing."); break;
            case 2: SetHeader("Choose Install Location", "Choose the Steam folder to install the theme into."); CheckLocation(); break;
            case 3: SetHeader("Choose Options", "Choose how the theme should look and behave."); break;
            case 4: SetHeader("Installing", "Please wait while the theme is installed."); break;
            case 5: SetHeader(error == null ? "Installation Complete" : "Installation Failed", error == null ? "Setup was completed successfully." : "Setup could not finish."); ShowFinish(); break;
        }
        UpdateButtons();
        if (n == 4) StartInstall();
    }

    void ShowFinish()
    {
        Control[] t = pages[5].Controls.Find("finText", false);
        Control[] tt = pages[5].Controls.Find("finTitle", false);
        tt[0].Visible = false;
        t[0].Text = error == null ?
            "Completing the " + App.Title + " Setup\r\n\r\nThe theme has been installed and selected in Millennium. Start Steam to see it. The first start can take a moment while Millennium loads the theme.\r\n\r\nClick Finish to close this wizard." :
            "The theme could not be installed:\r\n\r\n" + error + "\r\n\r\nThe log is in %LocalAppData%\\" + App.Title + "\\setup.log";
        chkStart.Visible = error == null;
        pages[5].Controls.Find("finRemind", false)[0].Visible = error == null;
    }

    void UpdateButtons()
    {
        back.Enabled = page > 0 && page < 4;
        cancel.Enabled = !installing && !done;
        next.Text = page == 3 ? "Install" : page == 5 ? "Finish" : "Next >";
        bool ok = true;
        if (page == 1) ok = chkAccept.Checked;
        if (page == 2) ok = Core.Check(o.SteamPath) == null;
        if (page == 4) ok = false;
        next.Enabled = ok;
        cancel.Visible = page != 5;
        if (page == 5) { back.Visible = false; }
    }

    void OnNext(object s, EventArgs e)
    {
        if (page == 5)
        {
            if (error == null && chkStart.Checked) { try { Process.Start(Path.Combine(o.SteamPath, "steam.exe")); } catch { } }
            Close(); return;
        }
        if (page == 3) { o.Blue2015 = chkBlue.Checked; o.ColourBase = chkBase.Checked; o.AutoUpdate = chkAuto.Checked; o.Icons = chkIcons.Checked; }
        Go(page + 1);
    }

    void StartInstall()
    {
        installing = true; error = null; UpdateButtons();
        Thread t = new Thread(delegate()
        {
            try { Core.Install(o, delegate(int p, string m) { BeginInvoke((MethodInvoker)delegate { bar.Value = Math.Max(0, Math.Min(100, p)); status.Text = m; }); }); }
            catch (Exception ex) { error = ex.Message; Core.Log("install failed: " + ex); }
            BeginInvoke((MethodInvoker)delegate { installing = false; done = true; Go(5); });
        });
        t.IsBackground = true; t.Start();
    }

    void OnClosing(object s, FormClosingEventArgs e)
    {
        if (installing) { e.Cancel = true; return; }
        if (!done && e.CloseReason == CloseReason.UserClosing)
        {
            if (MessageBox.Show(this, "Are you sure you want to quit " + App.Title + " Setup?", App.Title + " Setup", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) e.Cancel = true;
        }
    }
}
