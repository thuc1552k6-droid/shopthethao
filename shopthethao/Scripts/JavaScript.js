(function () {
    const input = document.getElementById("search-input");
    const box = document.getElementById("search-suggestions");

    function debounce(fn, delay) {
        let t;
        return (...args) => {
            clearTimeout(t);
            t = setTimeout(() => fn(...args), delay);
        };
    }

    async function suggest(q) {
        if (!q || q.length < 2) {
            box.style.display = 'none';
            return;
        }

        const res = await fetch('/Products/SearchSuggestions?q=' + encodeURIComponent(q));
        const data = await res.json();

        if (data.length === 0) {
            box.style.display = 'none';
            return;
        }

        box.innerHTML = data.map(p => `
            <a href="/Products/Details/${p.Id}" class="list-group-item list-group-item-action">
                <strong>${p.Name}</strong><br>
                <small class="text-muted">${p.CategoryName}</small>
            </a>
        `).join('');

        box.style.display = 'block';
    }

    input.addEventListener('input', debounce(e => suggest(e.target.value), 200));

    document.addEventListener('click', e => {
        if (!box.contains(e.target) && e.target !== input) {
            box.style.display = 'none';
        }
    });
})();
