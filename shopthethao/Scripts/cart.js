document.addEventListener('DOMContentLoaded', function () {
    // Increment / decrement buttons inside each update form
    document.querySelectorAll('.update-form').forEach(function (form) {
        var btnIncr = form.querySelector('.btn-incr');
        var btnDecr = form.querySelector('.btn-decr');
        var input = form.querySelector('.qty-field');

        if (btnIncr) btnIncr.addEventListener('click', function () {
            input.value = Math.max(0, parseInt(input.value || 0) + 1);
        });
        if (btnDecr) btnDecr.addEventListener('click', function () {
            input.value = Math.max(0, parseInt(input.value || 0) - 1);
        });

        // Intercept submit to ensure integer & non-negative
        form.addEventListener('submit', function (e) {
            var v = parseInt(input.value || 0);
            if (isNaN(v) || v < 0) { e.preventDefault(); alert('Số lượng không hợp lệ'); return false; }
            // otherwise submit normally (post form)
        });
    });

    // Remove form submit - confirm optional
    document.querySelectorAll('.remove-form').forEach(function (f) {
        f.addEventListener('submit', function (e) {
            if (!confirm('Bạn có chắc muốn xóa mục này khỏi giỏ hàng?')) { e.preventDefault(); }
        });
    });
});
