// @ts-nocheck
function applyFilters() {
    const categorySelect = document.getElementById('categoryFilter');
    const searchBox = document.getElementById('nameSearch');
    const category = categorySelect ? categorySelect.value : 'all';
    const term = searchBox ? searchBox.value.trim().toLowerCase() : '';

    let visible = 0;
    document.querySelectorAll('.entry-row').forEach(row => {
        const rowCat = row.getAttribute('data-category');
        const name = row.querySelector('.entry-name').textContent.toLowerCase();
        const show = (category === 'all' || rowCat === category) && name.includes(term);
        row.style.display = show ? '' : 'none';
        if (show) visible++;
    });

    const noResults = document.getElementById('noResults');
    if (noResults) noResults.classList.toggle('d-none', visible > 0);
}

document.addEventListener('DOMContentLoaded', function () {
    const categorySelect = document.getElementById('categoryFilter');
    const searchBox = document.getElementById('nameSearch');

    if (categorySelect) {
        // Deep link support: /Home/Entries?category=Character
        const wanted = new URLSearchParams(window.location.search).get('category');
        if (wanted && [...categorySelect.options].some(o => o.value === wanted)) {
            categorySelect.value = wanted;
        }
        categorySelect.addEventListener('change', applyFilters);
    }
    if (searchBox) searchBox.addEventListener('input', applyFilters);

    applyFilters();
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