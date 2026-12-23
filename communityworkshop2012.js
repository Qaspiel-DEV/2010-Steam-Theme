/* Steam Workshop browse page rebuilt after the August 2012 layout (steamcommunity.com/workshop/browse/?appid=440 as archived 2012-08-21).
   Today's page is a React app with hashed class names, so this reads its embedded data and draws the 2012 markup with the archived stylesheets. */
(function () {
  if (window.__ws12) return;
  if (!/(^|\.)steamcommunity\.com$/.test(location.hostname) || !/^\/(workshop\/browse\/?|app\/\d+\/workshop\/?)$/.test(location.pathname)) return;
  window.__ws12 = 1;
  var am = /^\/app\/(\d+)\/workshop\/?$/.exec(location.pathname); if (am) { location.replace('https://steamcommunity.com/workshop/browse/?appid=' + am[1]); return; }
  var T = 'https://millennium.host/v1/themes/2010-Steam-Theme/', IMG = T + 'img2011/hub12/';
  var qs = { get: function (k) { return new URLSearchParams(location.search).get(k); }, getAll: function (k) { return new URLSearchParams(location.search).getAll(k); } }, APP = +(qs.get('appid') || (/\/app\/(\d+)\//.exec(location.pathname) || [])[1] || 0);
  if (!APP) return;
  function esc(s) { return String(s == null ? '' : s).replace(/[&<>"]/g, function (c) { return { '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;' }[c]; }); }
  function num(n) { return String(n).replace(/\B(?=(\d{3})+(?!\d))/g, ','); }
  function ssr(html) {
    var d = new DOMParser().parseFromString(html, 'text/html'), el = d.getElementById('valve-ssr-data'); if (!el) return null;
    try { return JSON.parse(JSON.parse(el.textContent).renderContext.queryData).queries; } catch (e) { return null; }
  }
  function find(q, k, pred) { for (var i = 0; i < q.length; i++) if (q[i].queryKey[0] === k && (!pred || pred(q[i]))) return q[i].state.data; return null; }
  function url(over) {
    var p = new URLSearchParams(location.search); p.set('appid', APP);
    Object.keys(over).forEach(function (k) { if (over[k] === null) p.delete(k); else p.set(k, over[k]); });
    return 'https://steamcommunity.com/workshop/browse/?' + p.toString();
  }
  function hide() { var st = document.createElement('style'); st.textContent = '#CommunityTemplate,.FullModalOverlay{display:none!important}'; document.head.appendChild(st); }
  function header(name, icon) {
    var tabs = [['All', '/app/' + APP + '/'], ['Discussions', '/app/' + APP + '/discussions/'], ['Screenshots', '/app/' + APP + '/screenshots/'], ['Artwork', '/app/' + APP + '/images/'], ['Broadcasts', '/app/' + APP + '/broadcasts/'], ['Videos', '/app/' + APP + '/videos/'], ['Workshop', '/workshop/browse/?appid=' + APP], ['News', '/app/' + APP + '/allnews/'], ['Guides', '/app/' + APP + '/guides/'], ['Reviews', '/app/' + APP + '/reviews/']];
    return '<div class="apphub_HeaderTop workshop"><div class="apphub_OtherSiteInfo"><div class="apphub_WorkshopPistonHolder"><div class="apphub_WorkshopPiston"></div></div>'
      + '<div class="apphub_SwitchSitesBtn" onclick="top.location.href=\'https://store.steampowered.com/app/' + APP + '\'"><div class="leftcap"></div><div class="rightcap"></div><div class="middle">Store Page</div></div></div>'
      + '<div class="apphub_AppIcon"><img src="' + icon + '"><div class="overlay"></div></div><div class="apphub_AppName">' + esc(name) + '</div><div style="clear: both"></div>'
      + '<div class="apphub_sectionTabs">' + tabs.map(function (t) { return t[0] === 'Workshop' ? '<div class="apphub_sectionTabActive"><div class="apphub_sectionTabActive_leftcap"></div><div class="apphub_sectionTabActive_rightcap"></div><a href="' + t[1] + '" class="apphub_sectionTabActive_content">' + t[0] + '</a></div>' : '<a href="' + t[1] + '" class="apphub_sectionTab">' + t[0] + '</a>'; }).join('') + '</div></div>'
      + '<div class="apphub_sectionTabsHR"></div><div style="position: relative; width: 948px; margin: 0px auto;"><div class="apphub_HeaderBottomBG"></div></div>';
  }
  function render(q) {
    var wb = null; for (var i = 0; i < q.length; i++) if (q[i].queryKey[0] === 'workshop_browse' && q[i].state.data && q[i].state.data.results) { wb = q[i]; break; }
    if (!wb) return false;
    var r = wb.state.data, key = wb.queryKey[1] || {}, cfg = find(q, 'workshop_config_v8') || {}, hub = find(q, 'apphub') || {}, as = find(q, 'StoreItem', function (x) { return /include_assets/.test(x.queryKey[2] || ''); }) || {};
    var name = hub.name || cfg.workshop_title || 'Workshop', icon = as.community_icon ? 'https://shared.fastly.steamstatic.com/community_assets/images/apps/' + APP + '/' + as.community_icon + '.jpg' : '';
    var people = {}; q.forEach(function (x) { if (x.queryKey[0] === 'PlayerLinkDetails' && x.state.data && x.state.data.public_data) people[x.queryKey[1]] = x.state.data.public_data.persona_name; });
    var tagsDef = find(q, 'declared_tags_v6') || {}, groups = (key.section === 'readytouseitems' ? tagsDef.readytouse_tags : null) || tagsDef.readytouse_tags || [];
    var req = qs.getAll('requiredtags[]').concat(qs.getAll('requiredtags%5B%5D')); for (var k = 0; k < 10; k++) { var v = qs.get('requiredtags[' + k + ']'); if (v) req.push(v); }
    var sort = qs.get('browsesort') || key.browse_sort || 'trend', pg = r.current_page || +(qs.get('p') || 1), pages = r.total_pages || 1, total = r.total_count || 0, per = key.num_per_page || 30;
    var sorts = [['trend', 'Most Popular'], ['toprated', 'Top Rated'], ['mostrecent', 'Most Recent'], ['lastupdated', 'Recently Updated'], ['totaluniquesubscribers', 'Most Subscribed']];
    var isCol = (key.section || qs.get('section')) === 'collections', itemsSec = (key.section && key.section !== 'collections') ? key.section : 'readytouseitems';
    var items = r.results || [], rows = '';
    for (var a = 0; a < items.length; a += 3) {
      rows += '<div class="workshopBrowseRow">';
      for (var b = 0; b < 3; b++) {
        var it = items[a + b]; if (!it) break; var pos = ['left', 'middle', 'right'][b], href = 'https://steamcommunity.com/sharedfiles/filedetails/?id=' + it.publishedfileid, who = people[it.creator] || 'Unknown';
        var star = it.star_rating > 0 ? it.star_rating : 0; /* -1 = not rated (collections) */
        rows += '<div class="workshopItem ' + pos + '"><a href="' + href + '"><div class="workshopItemPreviewHolder"><img class="workshopItemPreviewImage" src="' + esc(it.preview_url ? it.preview_url + (/\?/.test(it.preview_url) ? '&' : '?') + 'imw=200&imh=200&ima=fit&impolicy=Letterbox&imcolor=%23000000&letterbox=true' : IMG + 'trans.gif') + '"></div></a>'
          + (star ? '<img class="fileRating" src="' + IMG + 'sharedfiles/' + star + '-star.png">' : '') + '<a href="' + href + '"><div class="workshopItemTitle ellipsis">' + esc(it.title) + '</div></a>'
          + '<div class="workshopItemAuthorName">by:&nbsp;<a href="https://steamcommunity.com/profiles/' + it.creator + '/myworkshopfiles/?appid=' + APP + '">' + esc(who) + '</a></div><div style="clear: both"></div></div>';
      }
      rows += '</div>';
    }
    function pl(p, label) { return '<a class="pagelink" href="' + url({ p: p }) + '">' + (label || p) + '</a>&nbsp;&nbsp;'; }
    var pgHtml = (pg > 1 ? '<a class="pagebtn" href="' + url({ p: pg - 1 }) + '">&lt;</a>' : '<span class="pagebtn disabled">&lt;</span>') + '&nbsp;';
    var lo = Math.max(1, pg - 2), hi = Math.min(pages, pg + 2); if (lo > 1) { pgHtml += pl(1) + (lo > 2 ? '...&nbsp;' : ''); }
    for (var p = lo; p <= hi; p++) pgHtml += p === pg ? p + '&nbsp;&nbsp;' : pl(p);
    if (hi < pages) pgHtml += (hi < pages - 1 ? '...&nbsp;' : '') + pl(pages);
    pgHtml += (pg < pages ? '<a class="pagebtn" href="' + url({ p: pg + 1 }) + '">&gt;</a>' : '<span class="pagebtn disabled">&gt;</span>');
    var side = '<div class="rightSectionTopTitle">BROWSE BY:</div><div class="rightDetailsBlock">' + sorts.map(function (s) { return '<div style="position:relative;">' + (s[0] === sort ? '<img class="browseOptionImage" src="' + IMG + 'sharedfiles/filterselect_blue.png" />' : '') + '<div class="browseOption"><a href="' + url({ browsesort: s[0], actualsort: s[0], p: 1 }) + '">' + s[1] + '</a></div></div>'; }).join('') + '</div>';
    var tagHtml = '<div class="rightSectionHolder"><div class="rightDetailsBlock"><div class="rightSectionTitle"><div class="tagSearch">Showing items that match ALL of the following:</div></div>';
    groups.forEach(function (g) { tagHtml += '<div class="tag_category_desc">' + esc(g.name) + '</div>'; (g.tags || []).forEach(function (t) { var on = req.indexOf(t.name) >= 0; tagHtml += '<div><input type="checkbox" class="inputTagsFilter hub12tag" id="t_' + esc(t.id) + '" value="' + esc(t.name) + '"' + (on ? ' checked' : '') + '><label for="t_' + esc(t.id) + '">' + esc(t.display_name || t.name) + '</label></div>'; }); });
    tagHtml += '<div style="clear:both"></div></div></div>';
    var oldBox = document.getElementById('hub12ws'); if (oldBox) oldBox.parentNode.removeChild(oldBox);
    var box = document.createElement('div'); box.id = 'hub12ws';
    box.innerHTML = '<center>' + header(name, icon) + (cfg.workshop_header ? '<div style="position: relative"><div class="customBrowseBG" style="background-image:url(https://shared.fastly.steamstatic.com/community_assets/images/apps/' + APP + '/' + cfg.workshop_header + '.jpg);background-size:cover">&nbsp;</div></div>' : '') + '<div class="browseAppDetails"><div class="customBrowseDescContainer"><div class="customBrowseDesc"><div class="customBrowseTitle">' + esc(cfg.workshop_title || '') + '</div><div class="customBrowseText">' + esc(cfg.workshop_desc || '') + '</div></div></div></div></center>'
      + '<div id="ig_bottom" class="default "><div id="mainContents"><div class="sectionTabs">' + (isCol ? '<a href="' + url({ p: 1, section: itemsSec }) + '" class="sectionTab">Items</a><div class="sectionTabActive"><div class="sectionTabActive_leftcap"></div><div class="sectionTabActive_rightcap"></div><a href="' + url({ p: 1, section: 'collections' }) + '" class="sectionTabActive_content">Collections</a></div>' : '<div class="sectionTabActive"><div class="sectionTabActive_leftcap"></div><div class="sectionTabActive_rightcap"></div><a href="' + url({ p: 1, section: itemsSec }) + '" class="sectionTabActive_content">Items</a></div><a href="' + url({ p: 1, section: 'collections' }) + '" class="sectionTab">Collections</a>')
      + '<a href="https://steamcommunity.com/workshop/discussions/?appid=' + APP + '" class="sectionTab">Discussions</a></div><div style="clear: left"></div><div class="sectionTabsHR"><img src="' + IMG + 'trans.gif"></div>'
      + '<form class="smallForm searchForm" method="GET" id="hub12form" action="https://steamcommunity.com/workshop/browse/"><div class="searchTextContainer"><input id="workshopSearchText" class="searchText" type="text" name="searchtext" maxlength="64" value="' + esc(qs.get('searchtext') || '') + '" placeholder="Search the Workshop"><img id="hub12go" class="searchTextSubmitImg" src="' + IMG + 'sharedfiles/searchbox_workshop_submit.gif" width="23" height="18" border="0"></div></form>'
      + '<div id="rightContents"><div class="sidebar"><div class="panel">' + side + tagHtml + '</div></div></div>'
      + '<div class="browsePagePadding"></div><div id="profileBlock" class="clearfix"><div class="detailBox altFooter"><div class="searchedTermsContainer"></div><div class="workshopBrowsePagingWithBG"><div class="workshopBrowsePagingControls">' + pgHtml + '</div><div class="workshopBrowsePagingInfo">Showing ' + num((pg - 1) * per + 1) + ' - ' + num(Math.min(total, pg * per)) + ' of ' + num(total) + ' entries</div><div style="clear:right"></div></div>'
      + rows + '<div class="workshopBrowsePagingWithBG"><div class="workshopBrowsePagingControls">' + pgHtml + '</div><div style="clear:right"></div></div></div><div style="clear:both"></div></div><div style="clear:both;height:30px"></div></div>';
    var ref = document.getElementById('hub12hdr'); if (ref && ref.nextSibling) ref.parentNode.insertBefore(box, ref.nextSibling); else document.body.insertBefore(box, document.body.firstChild);
    var go = document.getElementById('hub12go'); if (go) go.onclick = function () { nav(url({ searchtext: document.getElementById('workshopSearchText').value, p: 1 })); };
    var f = document.getElementById('hub12form'); if (f) f.onsubmit = function (e) { e.preventDefault(); nav(url({ searchtext: document.getElementById('workshopSearchText').value, p: 1 })); };
    var cbs = document.querySelectorAll('.hub12tag'); for (var c = 0; c < cbs.length; c++) cbs[c].onclick = function () {
      var p = new URLSearchParams(location.search); ['requiredtags[]'].forEach(function (k) { p.delete(k); }); for (var n = 0; n < 10; n++) p.delete('requiredtags[' + n + ']');
      var on = [].filter.call(document.querySelectorAll('.hub12tag'), function (x) { return x.checked; }); on.forEach(function (x, n) { p.append('requiredtags[' + n + ']', x.value); }); p.set('appid', APP); p.set('p', 1);
      nav('https://steamcommunity.com/workshop/browse/?' + p.toString());
    };
    document.title = 'Steam Community :: Steam Workshop :: ' + name; return true;
  }
  var last = '';
  function nav(href) { history.pushState(null, '', href); load(); }
  function load(tries) {
    last = location.href; tries = tries || 0;
    var retry = function () { if (tries < 3 && last === location.href) setTimeout(function () { load(tries + 1); }, 1500); };
    fetch(location.href, { credentials: 'include' }).then(function (r) { return r.text(); }).then(function (t) { var q = ssr(t); if (q && render(q)) { hide(); window.__st11g ? window.__st11g.tok('ws') : (window.__st11q = (window.__st11q || []).concat('ws')); } else retry(); }).catch(retry);
  }
  document.addEventListener('click', function (e) {
    var a = e.target && e.target.closest ? e.target.closest('a[href]') : null; if (!a || !document.getElementById('hub12ws') || !document.getElementById('hub12ws').contains(a)) return;
    if (/^https:\/\/steamcommunity\.com\/workshop\/browse\/?\?/.test(a.href)) { e.preventDefault(); e.stopImmediatePropagation(); nav(a.href); }
  }, true);
  setInterval(function () { if (last && location.href !== last && /\/workshop\/browse/.test(location.pathname)) load(); }, 400);
  function go() {
    var n = 0; (function wait() {
      if (!document.getElementById('hub12hdr') && n++ < 40) return setTimeout(wait, 100);
      load();
    })();
  }
  if (document.body) go(); else document.addEventListener('DOMContentLoaded', go);
})();