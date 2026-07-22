function getAntiForgeryToken() {
    return $('input[name="__RequestVerificationToken"]').first().val() || '';
}

function showToast(message) {
    const toastEl = document.getElementById('appToast');
    if (!toastEl) return;
    toastEl.querySelector('.toast-body').textContent = message;
    bootstrap.Toast.getOrCreateInstance(toastEl).show();
}

$(document).on('click', '.add-to-cart', function () {
    const bookId = $(this).data('book-id');
    $.ajax({
        url: '/Cart/Add',
        method: 'POST',
        data: { bookId: bookId, quantity: 1, __RequestVerificationToken: getAntiForgeryToken() },
        success: function (response) {
            if (response.success) {
                $('#cartCount').text(response.count);
            }
            showToast(response.message || 'Cart updated.');
        },
        error: function (xhr) {
            if (xhr.status === 401) window.location.href = '/Account/Login';
            else showToast('Unable to update cart.');
        }
    });
});

$(document).on('change', '.quantity-input', function () {
    $.ajax({
        url: '/Cart/Update',
        method: 'POST',
        data: {
            cartItemId: $(this).data('cart-item-id'),
            quantity: $(this).val(),
            __RequestVerificationToken: getAntiForgeryToken()
        },
        success: function (response) {
            showToast(response.message || 'Cart updated.');
            location.reload();
        }
    });
});

$(document).on('click', '.remove-cart-item', function () {
    $.ajax({
        url: '/Cart/Remove',
        method: 'POST',
        data: { cartItemId: $(this).data('cart-item-id'), __RequestVerificationToken: getAntiForgeryToken() },
        success: function (response) {
            showToast(response.message || 'Item removed.');
            location.reload();
        }
    });
});
