$(function () {
    let timer;
    function searchBooks() {
        $.get('/Books/Search', {
            term: $('#bookSearch').val(),
            categoryId: $('#categoryFilter').val()
        }).done(function (html) {
            $('#bookResults').html(html);
        });
    }

    $('#bookSearch').on('input', function () {
        clearTimeout(timer);
        timer = setTimeout(searchBooks, 250);
    });

    $('#categoryFilter').on('change', searchBooks);
    $('#clearSearch').on('click', function () {
        $('#bookSearch').val('');
        $('#categoryFilter').val('');
        searchBooks();
    });
});
