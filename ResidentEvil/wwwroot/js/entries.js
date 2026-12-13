// @ts-nocheck
const PAGE_SIZE = 15;
let currentPage = 1;

function applyFilters(resetPage) {
    if (resetPage) currentPage = 1;

    const categorySelect = document.getElementById('categoryFilter');
    const searchBox = document.getElementById('nameSearch');
    const category = categorySelect ? categorySelect.value : 'all';
    const term = searchBox ? searchBox.value.trim().toLowerCase() : '';

    const matches = [];
    document.querySelectorAll('.entry-row').forEach(row => {
        const rowCat = row.getAttribute('data-category');
        const name = row.querySelector('.entry-name').textContent.toLowerCase();
        const ok = (category === 'all' || rowCat === category) && name.includes(term);
        row.style.display = 'none';
        if (ok) matches.push(row);
    });

    const totalPages = Math.max(1, Math.ceil(matches.length / PAGE_SIZE));
    if (currentPage > totalPages) currentPage = totalPages;

    const start = (currentPage - 1) * PAGE_SIZE;
    matches.slice(start, start + PAGE_SIZE).forEach(row => row.style.display = '');

    const noResults = document.getElementById('noResults');
    if (noResults) noResults.classList.toggle('d-none', matches.length > 0);

    renderPager(totalPages);
}

function renderPager(totalPages) {
    const pager = document.getElementById('pager');
    if (!pager) return;
    pager.innerHTML = '';
    if (totalPages <= 1) return;

    const ul = document.createElement('ul');
    ul.className = 'pagination pagination-sm justify-content-center flex-wrap';

    const addItem = (label, page, disabled, active) => {
        const li = document.createElement('li');
        li.className = 'page-item' + (disabled ? ' disabled' : '') + (active ? ' active' : '');
        const btn = document.createElement('button');
        btn.type = 'button';
        btn.className = 'page-link text-white border-danger ' + (active ? 'bg-danger' : 'bg-dark');
        btn.textContent = label;
        if (!disabled && !active) {
            btn.addEventListener('click', () => {
                currentPage = page;
                applyFilters(false);
                document.getElementById('categoryFilter')?.scrollIntoView({ behavior: 'smooth', block: 'start' });
            });
        }
        li.appendChild(btn);
        ul.appendChild(li);
    };

    addItem('«', currentPage - 1, currentPage === 1, false);
    for (let p = 1; p <= totalPages; p++) addItem(String(p), p, false, p === currentPage);
    addItem('»', currentPage + 1, currentPage === totalPages, false);

    pager.appendChild(ul);
}

document.addEventListener('DOMContentLoaded', function () {
    const categorySelect = document.getElementById('categoryFilter');
    const searchBox = document.getElementById('nameSearch');

    if (categorySelect) {
        const wanted = new URLSearchParams(window.location.search).get('category');
        if (wanted && [...categorySelect.options].some(o => o.value === wanted)) {
            categorySelect.value = wanted;
        }
        categorySelect.addEventListener('change', () => applyFilters(true));
    }
    if (searchBox) searchBox.addEventListener('input', () => applyFilters(true));

    applyFilters(true);
});

const deleteModal = document.getElementById('deleteModal');
if (deleteModal) {
    deleteModal.addEventListener('show.bs.modal', function (event) {
        const btn = event.relatedTarget;
        document.getElementById('deleteName').textContent = btn.getAttribute('data-name');
        document.getElementById('deleteForm').action =
            deleteModal.dataset.deleteUrl + '/' + btn.getAttribute('data-id');
    });
}