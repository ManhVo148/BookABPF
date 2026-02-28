var table = $('#bookTable').DataTable({
    ajax: {
        url: '/Manager/getAllBook',
        dataSrc: 'result'
    },
    columns: [
        {
            data: null,
            render: function (data, type, row) {
                var bookID = row.bookID;
                var title = row.title;
                var description = row.description;
                var image = row.image;
                var isbn = row.isbn;
                var quantity = row.quantity;
                var yearPublished = row.yearPublished;
                var categoryID = row.categoryID;
                var authorID = row.authorID;
                var publisherID = row.publisherID;

                var dropdownMenu = '<div class="dropdown">' +
                    '<button class="btn btn-secondary dropdown-toggle" type="button" id="dropdownMenuButton' + bookID + '" data-toggle="dropdown" aria-haspopup="true" aria-expanded="false">' +
                    'Action' +
                    '</button>' +
                    '<div class="dropdown-menu" aria-labelledby="dropdownMenuButton' + bookID + '">' +
                    '<a class="dropdown-item" href="#" onclick="openEditModal(' + bookID + ', \'' + title + '\',\'' + description + '\', \'' + categoryID + '\', \'' + authorID + '\', \'' + publisherID + '\', \'' + image + '\', \'' + isbn + '\', ' + quantity + ', ' + yearPublished + ')">Sửa</a>' +
                    '<a class="dropdown-item" href="#" onclick="openDeleteModal(' + bookID + ', \'' + title + '\')">Xóa</a>' +
                    '</div>' +
                    '</div>';
                    
                    
                return dropdownMenu;
            }
        },
        { data: 'bookID' },
        { data: 'title' },
        { data: 'description' },
        { data: 'categoryName' },
        { data: 'authorName' },
        { data: 'publisherName' },
        { data: 'isbn' },
        { data: 'yearPublished' },
        {
            data: 'image',
            render: function (data, type, row) {
                return '<img src="/' + data + '" width="50px" height="50px" />';
            }
        },
        { data: 'quantity' },
        { data: 'categoryID' },
        { data: 'authorID' },
        { data: 'publisherID' }
    ],
    columnDefs: [
        {
            targets: [11, 12, 13],
            visible: false,
            searchable: false
        }
    ]

});

$('#closeeditbook').on('click', function (event) {
    $('#editBookModal').modal('hide');
});

$('#closedelebook').on('click', function (event) {
    $('#deleteModal').modal('hide');
});


$('#deleteBookForm').on('submit', function (event) {
    event.preventDefault();

    var form = $(this);
    var url = form.attr('action');
    var formData = form.serialize();

    $.ajax({
        type: 'POST',
        url: url,
        data: formData,
        success: function (response) {     
            if (response.success) {
                $('#deleteModal').modal('hide');
                table.ajax.reload();
                alert('Xóa sách thành công');
            } else {
                alert('Không thể xóa sách này');
            }     
        },
        error: function (xhr, status, error) {
            alert('Xóa thất bại');
        }
    });
});

function openDeleteModal(bookID, title) {
    $('#deleteBookID').val(bookID);
    $('#deleteBookName').text(title);
    $('#deleteModal').modal('show');
}
$('#addBookForm').on('submit', function (event) {
    event.preventDefault();

    var form = $(this);
    var url = form.attr('action');
    var formData = new FormData(this);

    $.ajax({
        type: 'POST',
        url: url,
        data: formData,
        processData: false,
        contentType: false,
        success: function (response) {
            if (response.success) {
                $('#addBookModal').modal('hide');
                table.ajax.reload();
                alert('Thêm sách thành công');
            } else {
                alert('Thêm sách thất bại: ' + response.message);
            }
        },
        error: function (xhr, status, error) {
            var errorMessage = xhr.responseJSON ? xhr.responseJSON.message : 'Thêm sách thất bại';
            alert(errorMessage);
        }
    });
});

$('#editBookForm').on('submit', function (event) {
    event.preventDefault();

    var form = $(this);
    var url = form.attr('action');
    var formData = new FormData(this);
    
    $.ajax({
        type: 'POST',
        url: url,
        data: formData,
        processData: false,
        contentType: false,
        success: function (response) {
            if (response.success) {
                $('#editBookModal').modal('hide');
                table.ajax.reload();
                alert('Sửa sách thành công');
            } else {
                alert('Sửa sách thất bại: ' + response.message);
            }
        },
        error: function (xhr, status, error) {
            var errorMessage = xhr.responseJSON ? xhr.responseJSON.message : 'Sửa sách thất bại';
            alert(errorMessage);
        }
    });
});

window.openEditModal = function (bookID, title, description, categoryID, authorID, publisherID, image, isbn, quantity, yearPublished) {
    $('#editBookID').val(bookID);
    $('#editBookTitle').val(title);
    $('#editDescription').val(description);
    $('#editCategoryID').val(categoryID);
    $('#editAuthorID').val(authorID);
    $('#editPublisherID').val(publisherID); 
    $('#editISBN').val(isbn);
    $('#editQuantity').val(quantity);
    $('#editYearPublished').val(yearPublished);
    $('#editBookModal').modal('show');
}
$(document).ready(function () {
    var message = $('#Message').val();
    if (message) {
        
        alert(message);
    }
});

$(document).ready(function () {
        function filterByYear() {
            var startYear = parseInt($('#startYear').val(), 10);
            var endYear = parseInt($('#endYear').val(), 10);  
            DataTable.ext.search.push(                                
                function(settings, data, dataIndex) {
                    var yearColumnIndex = 8;
                    var year = parseInt(data[yearColumnIndex], 10);
                    if ((isNaN(startYear) || year >= startYear) &&
                        (isNaN(endYear) || year <= endYear)) {
                        return true;
                    }
                    return false;
                }
            );
                                                                                                                                                                                                                                       
            table.draw();
            DataTable.ext.search.pop();
        }
        $('#startYear, #endYear').keyup(function() {
            filterByYear();
        });
});



   



