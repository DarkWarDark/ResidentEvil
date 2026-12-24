// @ts-nocheck
// Home page typewriter and full-screen gallery viewer.

function typewriter() {
    const title = document.querySelector('main h1');
    if (!title || matchMedia('(prefers-reduced-motion: reduce)').matches) return;
    const text = title.textContent.trim();
    title.style.minHeight = title.offsetHeight + 'px';
    title.setAttribute('aria-label', text);
    title.textContent = '';
    let i = 0;
    const timer = setInterval(() => {
        title.textContent = text.slice(0, ++i);
        if (i >= text.length) clearInterval(timer);
    }, 70);
}

function galleryViewer() {
    const images = [...document.querySelectorAll('main img')];
    if (!images.length) return;

    const viewer = document.createElement('dialog');
    viewer.className = 'viewer';
    viewer.innerHTML =
        '<button type="button" class="viewer-close" aria-label="Close">×</button>' +
        '<button type="button" class="viewer-prev" aria-label="Previous photo">‹</button>' +
        '<figure><img alt=""><figcaption></figcaption><a>Open entry</a></figure>' +
        '<button type="button" class="viewer-next" aria-label="Next photo">›</button>';
    document.body.appendChild(viewer);

    const big = viewer.querySelector('img');
    const caption = viewer.querySelector('figcaption');
    const link = viewer.querySelector('a');
    let current = 0;

    function show(index) {
        current = (index + images.length) % images.length;
        const img = images[current];
        const id = img.dataset.entryId;
        big.src = img.src;
        big.alt = img.alt;
        caption.textContent = img.alt;
        link.hidden = !id;
        if (id) link.href = '/Home/Details/' + id;
    }

    images.forEach((img, i) => {
        img.classList.add('viewer-thumb');
        img.tabIndex = 0;
        const open = e => { e.preventDefault(); show(i); viewer.showModal(); };
        img.addEventListener('click', open);
        img.addEventListener('keydown', e => { if (e.key === 'Enter') open(e); });
    });

    viewer.querySelector('.viewer-close').onclick = () => viewer.close();
    viewer.querySelector('.viewer-prev').onclick = () => show(current - 1);
    viewer.querySelector('.viewer-next').onclick = () => show(current + 1);
    viewer.addEventListener('click', e => { if (e.target === viewer) viewer.close(); });
    viewer.addEventListener('keydown', e => {
        if (e.key === 'ArrowLeft') show(current - 1);
        if (e.key === 'ArrowRight') show(current + 1);
    });
}

const path = location.pathname.toLowerCase().replace(/\/$/, '');
if (['', '/home', '/home/index'].includes(path)) typewriter();
if (path === '/games/gallery') galleryViewer();
