/* Steam Community pages restyled to the August 2012 look (the version that was current alongside the 2011 client).
   Loaded by storehdr2011.js on steamcommunity.com pages. Swaps today's stylesheets for the archived 2012 ones and adds the 2012 header and footer. */
(function () {
  if (window.__hub12) return;
  if (!/(^|\.)steamcommunity\.com$/.test(location.hostname)) return;
  if (!/^\/(app\/\d+|workshop|sharedfiles|discussions|games)(\/|$)/.test(location.pathname)) return;
  window.__hub12 = 1;
  if (/^\/(workshop\/(browse|about)\/?|app\/\d+\/workshop\/?)$/.test(location.pathname)) { var ws = document.createElement('script'); ws.src = 'https://millennium.host/v1/themes/2010-Steam-Theme/communityworkshop2012.js'; (document.head || document.documentElement).appendChild(ws); }
  var T = 'https://millennium.host/v1/themes/2010-Steam-Theme/', IMG = T + 'img2011/hub12/';
  var cssN = 0;
  function tok(n) { window.__st11g ? window.__st11g.tok(n) : (window.__st11q = (window.__st11q || []).concat(n)); }
  function cssDone() { cssN++; chkReady(); }
  function chkReady() { if (cssN >= 3 && document.getElementById('hub12ftr') && !window.__hub12rdy) { window.__hub12rdy = 1; setTimeout(function () { tok('comm'); }, 30); } }
  function skin() {
    var ls = document.querySelectorAll('link[rel=stylesheet]');
    for (var i = ls.length - 1; i >= 0; i--) { var h = ls[i].href || ''; if (/steamstatic\.com|akamaihd|steamcommunity\.com\/public/.test(h)) ls[i].parentNode.removeChild(ls[i]); }
    if (!document.getElementById('hub12css')) {
      var l = document.createElement('link'); l.id = 'hub12css'; l.rel = 'stylesheet'; l.href = T + 'community2012.css'; l.onerror = cssDone; document.head.appendChild(l);
      var l3 = document.createElement('link'); l3.id = 'hub12css3'; l3.rel = 'stylesheet'; l3.href = T + 'community2012_modern.css'; l3.onload = l3.onerror = cssDone; document.head.appendChild(l3);
      var l2 = document.createElement('link'); l2.id = 'hub12css2'; l2.rel = 'stylesheet'; l2.href = T + 'community2012_fix.css'; l2.onload = l2.onerror = cssDone; document.head.appendChild(l2); l.onload = function () { cssDone(); [300, 1200, 3000].forEach(function (ms) { setTimeout(function () { window.dispatchEvent(new Event('resize')); }, ms); }); };
    }
  }
  function header() {
    if (document.getElementById('hub12hdr')) return;
    var h = document.createElement('div'); h.id = 'hub12hdr'; h.style.display = 'none';
    h.innerHTML = '<div id="global_header"><div class="content"><div class="logo"><span id="logo_holder"><a href="https://store.steampowered.com/"><img src="' + IMG + 'header/globalheader_logo.png" width="176" height="44" border="0" alt="Steam Logo"></a></span></div>'
      + '<a class="menuitem" href="https://store.steampowered.com/">STORE</a><a class="menuitem active" href="https://steamcommunity.com/">Community</a><a class="menuitem" href="https://store.steampowered.com/news/">NEWS</a><a class="menuitem" href="https://steamcommunity.com/discussions/">FORUMS</a><a class="menuitem" href="https://store.steampowered.com/about/">ABOUT</a><a class="menuitem" href="https://help.steampowered.com/">SUPPORT</a><a class="menuitem" href="https://store.steampowered.com/stats/">STATS</a></div></div>';
    document.body.insertBefore(h, document.body.firstChild); h.innerHTML = '';
    var f = document.createElement('div'); f.id = 'hub12ftr';
    f.innerHTML = '<center><div id="hub12footer"><div class="footer_content"><div id="footerLogo"><img src="' + IMG + 'skin_1/footerLogo_valve.png" width="96" height="26" border="0" alt="Valve Logo"></div><div id="footerText">&copy; Valve Corporation. All rights reserved. All trademarks are property of their respective owners in the US and other countries.</div></div></div></center>';
    document.body.appendChild(f);
  }
  function footerPlace() { var f = document.getElementById('hub12ftr'), host = document.querySelector('.responsive_page_template_content'); if (f && host && f.parentNode !== host) host.appendChild(f); }
  var MAP = { 'forum_icon_Comments.png': 'skin_1/comment_quoteicon.png', 'forum_icon_Unread.png': 'skin_1/forum_topicicon_unread.png' };
  function swap() {
    var im = document.querySelectorAll('img[src*="steamstatic.com/public/"]');
    for (var i = 0; i < im.length; i++) {
      var s = im[i].src, m = /\/public\/(?:shared\/)?images\/(.+?)(?:\?.*)?$/.exec(s); if (!m || im[i].__sw) continue; im[i].__sw = 1;
      var p = MAP[m[1].split('/').pop()] || m[1], pre = /\/public\/shared\//.test(s) ? 'shared/' : '';
      (function (el, orig, np) { el.onerror = function () { el.onerror = null; el.src = orig; }; el.src = IMG + np; })(im[i], s, (MAP[m[1].split('/').pop()] ? '' : pre) + p);
    }
  }  function storeInfo() {
    var m = /^\/app\/(\d+)\/?$/.exec(location.pathname), hb = document.querySelector('.apphub_HeaderBottom'); if (!m || !hb || document.getElementById('hub12store')) return;
    var id = m[1], box = document.createElement('div'); box.id = 'hub12store'; box.className = 'apphub_StoreInfoHeader';
    box.innerHTML = '<img class="apphub_StoreAppLogo" src="https://cdn.cloudflare.steamstatic.com/steam/apps/' + id + '/header.jpg"><div class="apphub_StoreAppText"></div><div class="apphub_StoreAppData"><div class="apphub_SwitchSitesBtn storeInfo" onclick="top.location.href=\'https://store.steampowered.com/app/' + id + '\'"><div class="leftcap"></div><div class="rightcap"></div><div class="middle">Visit the Store Page</div></div></div>';
    hb.parentNode.insertBefore(box, hb.nextSibling);
    fetch('https://store.steampowered.com/api/appdetails?appids=' + id + '&filters=basic&l=english').then(function (r) { return r.json(); }).then(function (j) { var x = j[id] && j[id].data, d = (x && x.short_description) || ''; if (x && x.header_image) { var lg = box.querySelector('.apphub_StoreAppLogo'); if (lg && lg.src !== x.header_image) lg.src = x.header_image; /* newer games keep their header under a hashed address */ } d = d.replace(/<[^>]*>/g, '').replace(/&quot;/g, '\"').replace(/&amp;/g, '&').replace(/&#39;/g, "'").replace(/\s+/g, ' ').trim(); box.querySelector('.apphub_StoreAppText').textContent = d.length > 330 ? d.slice(0, 327).replace(/\s+\S*$/, '') + '...' : d; }).catch(function () { });
  }  function storeBtn() {
    var a = document.querySelector('.apphub_OtherSiteInfo > a.btnv6_blue_hoverfade'); if (!a) return;
    var d = document.createElement('div'); d.className = 'apphub_SwitchSitesBtn'; d.innerHTML = '<div class="leftcap"></div><div class="rightcap"></div><div class="middle">Store Page</div>'; var href = a.href; d.onclick = function () { top.location.href = href; }; a.parentNode.replaceChild(d, a);
  }  function snapSocial() {
    var c = document.querySelector('.social_links'), l = document.querySelectorAll('.social_links a'); if (!c || !l.length) return; c.style.marginLeft = ''; c.style.marginTop = ''; for (var i = 0; i < l.length; i++) l[i].style.transform = '';
    var r = l[0].getBoundingClientRect(), fx = r.left - Math.floor(r.left), fy = r.top - Math.floor(r.top);
    if (fx > 0.01) c.style.marginLeft = (-fx) + 'px'; if (fy > 0.01) c.style.marginTop = (-fy) + 'px';
  }  window.addEventListener('resize', function () { snapSocial(); });  function fix() {
    skin(); if (document.body) { header(); document.body.classList.remove('responsive_page'); }
    if (!/^\/(workshop\/(browse|about)\/?|app\/\d+\/workshop\/?)$/.test(location.pathname)) document.body.classList.add('hub12flat'); storeInfo(); storeBtn(); snapSocial(); footerPlace(); swap(); chkReady(); var wl = document.querySelectorAll('a[href*="/workshop/"]'); for (var w = 0; w < wl.length; w++) { var wm = /\/app\/(\d+)\/workshop\/?$/.exec(wl[w].getAttribute('href') || ''); if (wm) wl[w].setAttribute('href', 'https://steamcommunity.com/workshop/browse/?appid=' + wm[1]); }
  }
  new MutationObserver(function () { fix(); }).observe(document.documentElement, { childList: true, subtree: true });
  if (document.body) fix(); else document.addEventListener('DOMContentLoaded', fix);
})();
