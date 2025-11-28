document.addEventListener('DOMContentLoaded', function () {
    var input = document.getElementById('search-input');
    var sug = document.getElementById('search-suggestions');
    var form = document.getElementById('search-form');

    function hideSug() {
        sug.style.display = 'none';
        sug.innerHTML = '';
    }

    function showSug(html) {
        sug.innerHTML = html;
        sug.style.display = 'block';
    }

    input.addEventListener('input', function () {
        var v = this.value.trim();
        if (v.length >= 2) {
            // TODO: replace with AJAX call to your search suggestions endpoint
            var demo = '<a href="#" class="list-group-item list-group-item-action">Tìm: ' + v + '</a>';
            showSug(demo);
        } else {
            hideSug();
        }
    });

    // click outside to close
    document.addEventListener('click', function (e) {
        if (!form.contains(e.target)) hideSug();
    });

    // allow click on suggestion to fill input (example)
    sug.addEventListener('click', function (e) {
        var a = e.target.closest('a');
        if (!a) return;
        e.preventDefault();
        input.value = a.textContent.replace('Tìm: ', '');
        hideSug();
        form.submit();
    });
});
