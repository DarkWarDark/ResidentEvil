// @ts-nocheck
// Turns entry names inside [data-wiki-links] into links with a preview card.

// Splits text into plain strings and entries. Longest name wins; each entry is linked once.
function splitByNames(text, entries, used) {
    if (!entries.length) return [text];
    const names = entries.map(e => e.name)
        .sort((a, b) => b.length - a.length)
        .map(n => n.replace(/[.*+?^${}()|[\]\\]/g, '\\$&'));
    const pattern = new RegExp('(?<![\\p{L}\\p{N}])(' + names.join('|') + ')(?![\\p{L}\\p{N}])', 'gu');

    const parts = [];
    let last = 0;
    for (const match of text.matchAll(pattern)) {
        const entry = entries.find(e => e.name === match[0]);
        if (used.has(entry.id)) continue;
        used.add(entry.id);
        parts.push(text.slice(last, match.index), entry);
        last = match.index + match[0].length;
    }
    parts.push(text.slice(last));
    return parts;
}

async function addWikiLinks() {
    const areas = document.querySelectorAll('[data-wiki-links]');
    if (!areas.length) return;

    const response = await fetch('/Preview/Entries');
    if (!response.ok) return;
    const entries = (await response.json()).filter(e => e.name);

    const card = document.createElement('div');
    card.className = 'wiki-preview';
    card.hidden = true;
    document.body.appendChild(card);
    document.addEventListener('keydown', e => { if (e.key === 'Escape') card.hidden = true; });

    function add(tag, className, text) {
        const el = document.createElement(tag);
        el.className = className;
        el.textContent = text;
        card.appendChild(el);
        return el;
    }

    function show(link, entry) {
        card.textContent = '';
        if (entry.imageUrl) {
            const img = add('img', 'wiki-preview-image', '');
            img.alt = '';
            img.onerror = () => img.remove();
            img.src = entry.imageUrl.replace(/^~/, '');
        }
        add('strong', 'wiki-preview-name', entry.name);
        add('span', 'wiki-preview-category', entry.category);
        if (entry.description) add('p', 'wiki-preview-text', entry.description);

        card.hidden = false;
        const box = link.getBoundingClientRect();
        const maxLeft = document.documentElement.clientWidth - card.offsetWidth - 8;
        const below = box.bottom + 8 + card.offsetHeight <= window.innerHeight;
        const top = below ? box.bottom + 8 : Math.max(8, box.top - card.offsetHeight - 8);
        card.style.left = Math.max(8, Math.min(box.left, maxLeft)) + window.scrollX + 'px';
        card.style.top = top + window.scrollY + 'px';
    }

    function makeLink(entry) {
        const link = document.createElement('a');
        link.className = 'wiki-link';
        link.href = '/Home/Details/' + entry.id;
        link.textContent = entry.name;
        for (const name of ['mouseenter', 'focus']) link.addEventListener(name, () => show(link, entry));
        for (const name of ['mouseleave', 'blur']) link.addEventListener(name, () => { card.hidden = true; });
        return link;
    }

    // The page's own entry is never linked to itself.
    const currentId = Number((location.pathname.match(/\/Details\/(\d+)/i) || [])[1]);
    const others = entries.filter(e => e.id !== currentId);
    const used = new Set();

    for (const area of areas) {
        const walker = document.createTreeWalker(area, NodeFilter.SHOW_TEXT);
        const nodes = [];
        while (walker.nextNode()) {
            if (!walker.currentNode.parentElement.closest('a')) nodes.push(walker.currentNode);
        }
        for (const node of nodes) {
            const parts = splitByNames(node.textContent, others, used);
            if (parts.length > 1) node.replaceWith(...parts.map(p => typeof p === 'string' ? p : makeLink(p)));
        }
    }
}

if (typeof document !== 'undefined') addWikiLinks();
if (typeof module !== 'undefined') module.exports = { splitByNames };
