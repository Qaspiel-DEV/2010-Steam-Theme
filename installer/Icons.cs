// 2010 Steam icons: replaces the icons inside steam.exe and steamwebhelper.exe (taskbar, title bar, Alt+Tab, volume mixer) and Steam's tray icons
// with the 2010 ones, and keeps them in place after Steam updates. Steam's launcher verifies its files by SIZE only, so every change keeps the exact
// original file size: icon images are written into the existing icon slots of the executables, and the tray files are same-size replacements.
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Security.Cryptography;
using System.Diagnostics;
using System.Threading;

static class PEres
{
    static uint U32(byte[] b, long o) { return BitConverter.ToUInt32(b, (int)o); }
    static ushort U16(byte[] b, long o) { return BitConverter.ToUInt16(b, (int)o); }

    // returns {fileOffset, size} of the resource (type, id), or null
    public static long[] Find(byte[] b, int type, int id)
    {
        long pe = U32(b, 0x3C); if (U32(b, pe) != 0x4550) return null;
        int ns = U16(b, pe + 6); int osz = U16(b, pe + 20); long opt = pe + 24; int dd = (U16(b, opt) == 0x20B) ? 112 : 96;
        uint rrva = U32(b, opt + dd + 16); if (rrva == 0) return null; long sec = opt + osz;
        Func<uint, long> cv = delegate(uint rva)
        {
            for (int i = 0; i < ns; i++)
            {
                long s = sec + 40 * i; uint va = U32(b, s + 12), vs = U32(b, s + 8), raw = U32(b, s + 20), rs = U32(b, s + 16);
                uint ext = Math.Max(vs, rs);
                if (rva >= va && rva < va + ext) return raw + (rva - va);
            }
            return -1;
        };
        long rb = cv(rrva); if (rb < 0) return null;
        Func<long, int, long> sub = delegate(long dir, int want)
        {
            int n = U16(b, dir + 12) + U16(b, dir + 14);
            for (int i = 0; i < n; i++)
            {
                long e = dir + 16 + 8 * i; uint nm = U32(b, e), off = U32(b, e + 4);
                if (want < 0 || ((nm & 0x80000000) == 0 && nm == (uint)want)) return (off & 0x80000000) != 0 ? rb + (off & 0x7FFFFFFF) : -(long)off - 1;
            }
            return long.MinValue;
        };
        long d1 = sub(rb, type); if (d1 == long.MinValue || d1 < 0) return null;
        long d2 = sub(d1, id); if (d2 == long.MinValue || d2 < 0) return null;
        long d3 = sub(d2, -1); if (d3 == long.MinValue || d3 >= 0) return null; long de = rb + (-(d3 + 1));
        uint drva = U32(b, de), sz = U32(b, de + 4); long fo = cv(drva); if (fo < 0 || fo + sz > b.Length) return null;
        return new long[] { fo, sz };
    }
}

static class Icons
{
    static string Dir
    {
        get
        {
            string d = Path.Combine(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), App.Title), "icons");
            Directory.CreateDirectory(d);
            return d;
        }
    }

    static byte[] Res(string name)
    {
        using (Stream s = Assembly.GetExecutingAssembly().GetManifestResourceStream(name))
        using (MemoryStream ms = new MemoryStream()) { s.CopyTo(ms); return ms.ToArray(); }
    }

    static string Hash(byte[] b) { using (SHA256 h = SHA256.Create()) return BitConverter.ToString(h.ComputeHash(b)).Replace("-", ""); }
    static string HashFile(string p) { return Hash(File.ReadAllBytes(p)); }

    // 'ok' after writing; anything else means the file was not touched
    static string PatchExe(string path, int[] groups, byte[] ib)
    {
        byte[] b = File.ReadAllBytes(path); int size = b.Length;
        int m = BitConverter.ToUInt16(ib, 4);
        List<int[]> imgs = new List<int[]>();   // {entryOffset, bytes, dataOffset}
        for (int i = 0; i < m; i++) { int e = 6 + 16 * i; imgs.Add(new int[] { e, (int)BitConverter.ToUInt32(ib, e + 8), (int)BitConverter.ToUInt32(ib, e + 12) }); }
        imgs.Sort(delegate(int[] x, int[] y) { return y[1].CompareTo(x[1]); });
        foreach (int gid in groups)
        {
            bool opt = gid != 101;   // group 101 is required, the tray-state groups are patched only if they fit
            long[] gl = PEres.Find(b, 14, gid);
            if (gl == null) { if (opt) continue; return "no group " + gid; }
            int go = (int)gl[0]; int n = BitConverter.ToUInt16(b, go + 4);
            if (n < 1 || 6 + 14 * n > gl[1]) { if (opt) continue; return "unexpected group size"; }
            List<int[]> slots = new List<int[]>();   // {id, offset, size, used}
            string bad = null;
            for (int i = 0; i < n; i++)
            {
                int e = go + 6 + 14 * i; int id = BitConverter.ToUInt16(b, e + 12);
                long[] l = PEres.Find(b, 3, id); if (l == null) { bad = "icon " + id + " not found"; break; }
                slots.Add(new int[] { id, (int)l[0], (int)l[1], 0 });
            }
            if (bad != null) { if (opt) continue; return bad; }
            if (6 + 14 * m > gl[1]) { if (opt) continue; return "group too small"; }
            List<int[][]> plan = new List<int[][]>();
            foreach (int[] im in imgs)
            {
                int[] best = null;
                foreach (int[] s in slots) if (s[3] == 0 && s[2] >= im[1] && (best == null || s[2] < best[2])) best = s;
                if (best == null) { bad = "icons do not fit the existing slots"; break; }
                best[3] = 1; plan.Add(new int[][] { im, best });
            }
            if (bad != null) { if (opt) continue; return bad; }
            b[go + 4] = (byte)(m & 255); b[go + 5] = (byte)(m >> 8); int k = 0;
            foreach (int[][] pl in plan)
            {
                int[] im = pl[0], s = pl[1];
                Array.Clear(b, s[1], s[2]); Array.Copy(ib, im[2], b, s[1], im[1]);
                int eo = go + 6 + 14 * k; Array.Copy(ib, im[0], b, eo, 8);
                BitConverter.GetBytes((uint)im[1]).CopyTo(b, eo + 8); BitConverter.GetBytes((ushort)s[0]).CopyTo(b, eo + 12); k++;
            }
        }
        if (b.Length != size) return "size mismatch before write";
        File.WriteAllBytes(path, b);
        if (new FileInfo(path).Length != size) return "size changed after write!";
        return "ok";
    }

    static string[] TrayAssets = { "steam_tray_2010_padded.ico", "steam_tray_16_2010.tga", "steam_tray_48_2010.tga" };
    static string[] TrayTargets = { "steam_tray.ico", "steam_tray.tga", "steam_tray_48.tga" };

    static void ApplyTray(string steam)
    {
        for (int i = 0; i < TrayTargets.Length; i++)
        {
            string dst = Path.Combine(Path.Combine(steam, "public"), TrayTargets[i]);
            if (!File.Exists(dst)) continue;
            byte[] want = Res("asset." + TrayAssets[i]);
            if (new FileInfo(dst).Length != want.Length) { Core.Log("tray " + TrayTargets[i] + ": size differs, left alone"); continue; }
            if (Hash(File.ReadAllBytes(dst)) == Hash(want)) continue;
            string bak = dst + ".backup";
            try { if (!File.Exists(bak)) File.Copy(dst, bak); File.WriteAllBytes(dst, want); Core.Log("tray icon applied: " + TrayTargets[i]); }
            catch (Exception e) { Core.Log("tray icon " + TrayTargets[i] + ": " + e.Message); }
        }
    }

    static List<string> Exes(string steam)
    {
        List<string> l = new List<string>();
        l.Add(Path.Combine(steam, "steam.exe"));
        foreach (string d in new string[] { "cef.win64", "cef.win7", "cef.win7x64" }) l.Add(Path.Combine(steam, @"bin\cef\" + d + @"\steamwebhelper.exe"));
        return l;
    }

    static bool SteamUp()
    {
        foreach (Process p in Process.GetProcesses())
        {
            try { string n = p.ProcessName.ToLowerInvariant(); if (n == "steam" || n == "steamwebhelper" || n == "steamservice") return true; } catch { }
        }
        return false;
    }

    // one pass: tray files, then the executables if Steam is not running. returns the number of failures
    public static int Pass(string steam, bool force)
    {
        int fails = 0;
        ApplyTray(steam);
        if (!force && SteamUp()) return 0;
        byte[] ib = Res("asset.steam2_2010.ico");
        foreach (string ex in Exes(steam))
        {
            if (!File.Exists(ex)) continue;
            bool main = ex.EndsWith("steam.exe", StringComparison.OrdinalIgnoreCase) && !ex.EndsWith("steamwebhelper.exe", StringComparison.OrdinalIgnoreCase);
            int[] groups = main ? new int[] { 101, 102, 103 } : new int[] { 101 };
            string tag = main ? ".g3" : "";
            string state = Path.Combine(Dir, "patched_" + System.Text.RegularExpressions.Regex.Replace(ex, "[^A-Za-z0-9]", "_") + ".hash");
            string cur = HashFile(ex), done = File.Exists(state) ? File.ReadAllText(state).Trim() : "";
            if (cur + tag == done) continue;
            try
            {
                if (!File.Exists(ex + ".backup")) File.Copy(ex, ex + ".backup");
                string r = PatchExe(ex, groups, ib);
                Core.Log("icons " + Path.GetFileName(ex) + ": " + r);
                if (r == "ok") File.WriteAllText(state, HashFile(ex) + tag); else fails++;
            }
            catch (Exception e) { Core.Log("icons " + ex + ": " + e.Message); fails++; }
        }
        return fails;
    }

    // Start menu / desktop shortcuts to steam.exe: use the 2010 icon library that ships with Steam
    public static void FixShortcuts(string steam)
    {
        string dll = Path.Combine(steam, "Steam2.dll");
        string icon = File.Exists(dll) ? dll + ",0" : Path.Combine(steam, "steam.exe") + ",0";
        string[] roots = {
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), @"Microsoft\Windows\Start Menu\Programs"),
            Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory) };
        Type t = Type.GetTypeFromProgID("WScript.Shell"); if (t == null) return;
        object sh = Activator.CreateInstance(t);
        foreach (string r in roots)
        {
            if (!Directory.Exists(r)) continue;
            foreach (string f in Directory.GetFiles(r, "*.lnk", SearchOption.AllDirectories))
            {
                try
                {
                    object lnk = t.InvokeMember("CreateShortcut", BindingFlags.InvokeMethod, null, sh, new object[] { f });
                    string target = Convert.ToString(lnk.GetType().InvokeMember("TargetPath", BindingFlags.GetProperty, null, lnk, null));
                    if (!target.EndsWith(@"\steam.exe", StringComparison.OrdinalIgnoreCase)) continue;
                    if (!string.Equals(Path.GetFullPath(target), Path.GetFullPath(Path.Combine(steam, "steam.exe")), StringComparison.OrdinalIgnoreCase)) continue;
                    lnk.GetType().InvokeMember("IconLocation", BindingFlags.SetProperty, null, lnk, new object[] { icon });
                    lnk.GetType().InvokeMember("Save", BindingFlags.InvokeMethod, null, lnk, null);
                    Core.Log("shortcut icon set: " + f);
                }
                catch (Exception e) { Core.Log("shortcut " + f + ": " + e.Message); }
            }
        }
    }

    // sign-in helper: keeps the icons in place. Only one copy runs.
    public static void Guard(string steam)
    {
        bool created;
        Mutex mtx = new Mutex(false, "Global\\2010SteamThemeIconGuard", out created);
        if (!mtx.WaitOne(0)) return;
        int quiet = 0, fails = 0;
        while (true)
        {
            try
            {
                if (SteamUp()) quiet = 0; else quiet++;
                ApplyTray(steam);
                if (quiet >= 3 && fails < 3) { int f = Pass(steam, true); if (f == 0) fails = 0; else { fails += f; Thread.Sleep(20000); } }
                if (!Settings.Get("icons", true)) return;
            }
            catch (Exception e) { Core.Log("guard: " + e.Message); fails++; }
            Thread.Sleep(2000);
        }
    }

    public static void Restore(string steam)
    {
        foreach (string ex in Exes(steam))
        {
            try
            {
                if (File.Exists(ex) && File.Exists(ex + ".backup") && new FileInfo(ex).Length == new FileInfo(ex + ".backup").Length) File.Copy(ex + ".backup", ex, true);
            }
            catch (Exception e) { Core.Log("restore " + ex + ": " + e.Message); }
        }
        for (int i = 0; i < TrayTargets.Length; i++)
        {
            string dst = Path.Combine(Path.Combine(steam, "public"), TrayTargets[i]);
            try { if (File.Exists(dst + ".backup")) File.Copy(dst + ".backup", dst, true); } catch { }
        }
        try { foreach (string f in Directory.GetFiles(Dir, "patched_*.hash")) File.Delete(f); } catch { }
    }
}

// tiny key=value settings file shared by the wizard and the sign-in helper
static class Settings
{
    static string FileName
    {
        get { return Path.Combine(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), App.Title), "settings.ini"); }
    }
    public static string Get(string k, string def)
    {
        try { foreach (string l in File.ReadAllLines(FileName)) { int i = l.IndexOf('='); if (i > 0 && l.Substring(0, i) == k) return l.Substring(i + 1); } } catch { }
        return def;
    }
    public static bool Get(string k, bool def) { string v = Get(k, def ? "1" : "0"); return v == "1"; }
    public static void Save(Dictionary<string, string> kv)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(FileName));
        List<string> lines = new List<string>(); foreach (KeyValuePair<string, string> p in kv) lines.Add(p.Key + "=" + p.Value);
        File.WriteAllLines(FileName, lines.ToArray());
    }
}
