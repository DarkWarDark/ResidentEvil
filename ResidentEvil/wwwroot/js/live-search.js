// @ts-nocheck
// Live suggestions for the sidebar search box (uses /Games/Search?term=...)
(function () {
    const input = document.getElementById('siteSearch');
    const box = document.getElementById('searchSuggestions');
    if (!input || !box) return;

    let timer = null;

    function hide() {
        box.classList.add('d-none');
        box.innerHTML = '';
    }

    function render(items) {
        box.innerHTML = '';
        if (!items.length) {
            hide();
            return;
        }

        items.slice(0, 8).forEach(function (item) {
            const link = document.createElement('a');
            link.href = '/Home/Details/' + item.id;
            link.className = 'list-group-item list-group-item-action bg-dark text-white border-danger ' +
                             'd-flex justify-content-between align-items-center';

            const name = document.createElement('span');
            name.textContent = item.name;

            const category = document.createElement('small');
            category.className = 'text-secondary ms-2';
            category.textContent = item.category;

            link.append(name, category);
            box.appendChild(link);
        });

        box.classList.remove('d-none');
    }

    input.addEventListener('input', function () {
        clearTimeout(timer);
        const term = input.value.trim();

        if (term.length < 2) {
            hide();
            return;
        }

        timer = setTimeout(async function () {
            try {
                const response = await fetch('/Games/Search?term=' + encodeURIComponent(term));
                if (!response.ok) return;
                const items = await response.json();
                // ignore answers that arrive after the text has changed
                if (input.value.trim() === term) render(items);
            } catch (e) {
                // search suggestions are optional; the GO button still works
            }
        }, 200);
    });

    input.addEventListener('keydown', function (e) {
        if (e.key === 'Escape') hide();
    });

    document.addEventListener('click', function (e) {
        if (e.target !== input && !box.contains(e.target)) hide();
    });
})();
