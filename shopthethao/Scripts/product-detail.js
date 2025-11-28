// product-detail.js
// Dùng cho Details.cshtml: cập nhật hidden inputs, bắt chọn size, xử lý Thêm vào giỏ / Mua ngay

(function () {
    function $q(sel, ctx) { return (ctx || document).querySelector(sel); }
    function $qa(sel, ctx) { return Array.prototype.slice.call((ctx || document).querySelectorAll(sel)); }

    var form = document.getElementById('form-add-cart');
    var formId = document.getElementById('form-id');
    var formQuantity = document.getElementById('form-quantity');
    var formColor = document.getElementById('form-color');
    var formSize = document.getElementById('form-size');

    var qtyInput = document.getElementById('qty-input');
    var btnAdd = document.getElementById('btn-add-cart');
    var btnBuy = document.getElementById('btn-buy-now');

    var sizeFeedback = document.getElementById('size-feedback');

    // chọn option (color/size)
    $qa('.btn-option').forEach(function (btn) {
        btn.addEventListener('click', function () {
            var group = btn.getAttribute('data-group');
            var value = btn.getAttribute('data-value') || '';

            var sameGroup = $qa('.btn-option[data-group="' + group + '"]');
            sameGroup.forEach(function (x) {
                x.classList.remove('active');
                x.setAttribute('aria-pressed', 'false');
            });
            btn.classList.add('active');
            btn.setAttribute('aria-pressed', 'true');

            if (group === 'color' && formColor) formColor.value = value;
            if (group === 'size' && formSize) {
                formSize.value = value;
                if (sizeFeedback) sizeFeedback.style.display = 'none';
            }
        });
    });

    // thumbnail click -> main image
    $qa('.thumb').forEach(function (t) {
        t.addEventListener('click', function () {
            var src = t.getAttribute('data-src') || (t.querySelector('img') && t.querySelector('img').src);
            if (!src) return;
            var main = document.getElementById('pd-main-img');
            if (main) main.src = src;
        });
    });

    // qty incr/decr
    var btnIncr = document.getElementById('qty-incr');
    var btnDecr = document.getElementById('qty-decr');
    if (btnIncr) btnIncr.addEventListener('click', function () { qtyInput.value = Math.max(1, parseInt(qtyInput.value || '1') + 1); if (formQuantity) formQuantity.value = qtyInput.value; });
    if (btnDecr) btnDecr.addEventListener('click', function () { qtyInput.value = Math.max(1, parseInt(qtyInput.value || '1') - 1); if (formQuantity) formQuantity.value = qtyInput.value; });
    if (qtyInput) qtyInput.addEventListener('input', function () { var v = parseInt(qtyInput.value || '1'); if (isNaN(v) || v < 1) v = 1; qtyInput.value = v; if (formQuantity) formQuantity.value = v; });

    // validate required selection (size)
    function validateSelection() {
        var sizeOptionsExist = document.querySelector('[data-group="size"]') !== null;
        if (sizeOptionsExist) {
            var v = formSize ? formSize.value : '';
            if (!v || v.trim() === '') {
                if (sizeFeedback) sizeFeedback.style.display = 'block';
                if (sizeFeedback) sizeFeedback.scrollIntoView({ behavior: 'smooth', block: 'center' });
                return false;
            }
        }
        return true;
    }

    // prepare hidden fields
    function prepareFormData() {
        if (!form) return;
        if (formQuantity && qtyInput) formQuantity.value = Math.max(1, parseInt(qtyInput.value || '1'));
        if (formColor && !formColor.value) formColor.value = '';
        if (formSize && !formSize.value) formSize.value = '';
    }

    // add to cart then redirect
    function addToCartAndRedirect(redirectUrl) {
        if (!validateSelection()) return;
        prepareFormData();

        if (form) {
            // submit fallback form (server will process)
            form.submit();
            // client-side redirect fallback
            if (redirectUrl) setTimeout(function () { window.location.href = redirectUrl; }, 400);
            return;
        }

        // fallback AJAX (if no form)
        var payload = {
            id: formId ? formId.value : null,
            quantity: formQuantity ? formQuantity.value : 1,
            color: formColor ? formColor.value : '',
            size: formSize ? formSize.value : ''
        };

        var xhr = new XMLHttpRequest();
        xhr.open('POST', '/Cart/Add', true);
        var tokenEl = $q('input[name="__RequestVerificationToken"]');
        if (tokenEl) xhr.setRequestHeader('RequestVerificationToken', tokenEl.value);
        xhr.setRequestHeader('Content-Type', 'application/x-www-form-urlencoded');
        xhr.onreadystatechange = function () {
            if (xhr.readyState === 4) {
                if (xhr.status >= 200 && xhr.status < 300) {
                    window.location.href = redirectUrl || '/Cart/Index';
                } else {
                    alert('Thêm vào giỏ thất bại. Vui lòng thử lại.');
                    console.error('Cart Add error', xhr.status, xhr.responseText);
                }
            }
        };
        var urlEncoded = Object.keys(payload).map(function (k) { return encodeURIComponent(k) + '=' + encodeURIComponent(payload[k]); }).join('&');
        xhr.send(urlEncoded);
    }

    // Buy now -> add then checkout
    if (btnBuy) {
        btnBuy.addEventListener('click', function (e) {
            e.preventDefault();
            if (!validateSelection()) return;
            prepareFormData();
            if (form) {
                form.submit();
                setTimeout(function () { window.location.href = '/Checkout/Index'; }, 400);
            } else addToCartAndRedirect('/Checkout/Index');
        });
    }

    // Add to cart button
    if (btnAdd) {
        btnAdd.addEventListener('click', function (e) {
            e.preventDefault();
            addToCartAndRedirect('/Cart/Index');
        });
    }

    // sync preselected active to hidden on load
    document.addEventListener('DOMContentLoaded', function () {
        var activeColor = document.querySelector('.btn-option[data-group="color"].active');
        var activeSize = document.querySelector('.btn-option[data-group="size"].active');
        if (activeColor && formColor) formColor.value = activeColor.getAttribute('data-value') || '';
        if (activeSize && formSize) formSize.value = activeSize.getAttribute('data-value') || '';
    });

})();
