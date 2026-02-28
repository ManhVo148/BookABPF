
var table =$('#authorTable').DataTable({
    ajax: {
        url: '/Manager/GetAllAuthors',
        dataSrc: 'result'
    },
    columns: [
        {
            data: null,
            render: function (data, type, row) {
                var authorID = row.authorId;
                var authorName = row.authorName;

                var dropdownMenu = '<div class="dropdown">' +
                    '<button class="btn btn-secondary dropdown-toggle" type="button" id="dropdownMenuButton' + authorID + '" data-toggle="dropdown" aria-haspopup="true" aria-expanded="false">' +
                    'Action' +
                    '</button>' +
                    '<div class="dropdown-menu" aria-labelledby="dropdownMenuButton' + authorID + '">' +
                    '<a class="dropdown-item" href="#" onclick="openEditModal(' + authorID + ', \'' + authorName + '\')">Sửa</a>' +
                    '<a class="dropdown-item" href="#" onclick="openDeleteModal(' + authorID + ', \'' + authorName + '\')">Xóa</a>' +
                    '</div>' +
                    '</div>';

              
                return dropdownMenu;
            }
        },
        { data: 'authorId' },
        { data: 'authorName' }
    ]
});

function openDeleteModal(authorID, authorName) {
    $('#deleteAuthorID').val(authorID);
    $('#deleAuthorName').text(authorName);
    $('#deleteModal').modal('show');
}


$('#deleteAuthorForm').on('submit', function (event) {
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
                alert('Xóa thể loại thành công');
            } else {
                alert(response.message);
            }
        },
        error: function (xhr, status, error) {
            alert('Xóa thất bại');
        }
    });
});


$('#editAuthorForm').on('submit', function (event) {
    event.preventDefault();

    var form = $(this);
    var url = form.attr('action');
    console.log(form);
    $.ajax({
        type: 'POST',
        url: url,
        data: form.serialize(),
        success: function (response) {

            $('#editAuthorModal').modal('hide');
            table.ajax.reload();

            alert('Sửa tác giả thành công');
        },
        error: function (xhr, status, error) {
            alert('Thêm thất bại');
        }
    });
});


$('#createAuthorForm').on('submit', function (event) {
    event.preventDefault();

    var form = $(this);
    var url = form.attr('action');
    console.log(form);
    $.ajax({
        type: 'POST',
        url: url,
        data: form.serialize(),
        success: function (response) {
            $('#createAuthorModal').modal('hide');
            table.ajax.reload();
            alert('Tác giả đã được thêm thành công');
        },
        error: function (xhr, status, error) {
            alert('Thêm tác giả thất bại');
        }
    });
});

window.openEditModal = function (authorID, authorName) {
    $('#editAuthorID').val(authorID);
    $('#editAuthorName').val(authorName);

    $('#editAuthorModal').modal('show');
}



$(document).ready(function () {
    var message = $('#Message').val();
    if (message) {

        alert(message);
    }
});


function validateForm() {
    var isValid = true;

    clearErrors();

    var authorName = $('#authorName').val().trim();
    if (authorName === "") {
        $('#authorNameError').text('Tên tác giả không được để trống');
        isValid = false;
    }

    toggleSaveButton(isValid);

    return isValid;
}
function validateForm1() {
    var isValid = true;

    clearErrors();

    var authorName = $('#editAuthorName').val().trim();
    if (authorName === "") {
        $('#authorNameError').text('Tên tác giả không được để trống');
        isValid = false;
    }

    toggleSaveButton(isValid);

    return isValid;
}

function clearErrors() {
    $('#authorNameError').text('');
}

function toggleSaveButton(isValid) {
    var saveButton = $('.btn-save');

    if (isValid) {
        saveButton.prop('disabled', false);
    } else {
        saveButton.prop('disabled', true);
    }
}

$('#authorName').on('input', function () {
    validateForm();
});

$('#editAuthorName').on('input', function () {
    validateForm1();
});