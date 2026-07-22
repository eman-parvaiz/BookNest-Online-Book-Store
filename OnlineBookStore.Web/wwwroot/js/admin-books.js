$(function () {
    let timer;
    $('#isbnInput').on('input', function () {
        clearTimeout(timer);
        const isbn = $(this).val();
        if (!isbn) {
            $('#isbnMessage').text('');
            return;
        }
        timer = setTimeout(function () {
            $.get('/Books/IsbnAvailable', { isbn: isbn, bookId: window.currentBookId || null })
                .done(function (response) {
                    $('#isbnMessage')
                        .text(response.message)
                        .toggleClass('text-success', response.available)
                        .toggleClass('text-danger', !response.available);
                });
        }, 300);
    });
});
