
var table = $('#categoryTable').DataTable({
    ajax: {
        url: '/Manager/GetAllCategories',
        dataSrc: 'result'
    },
    columns: [
        {
            data: null,
            render: function (data, type, row) {
                var categoryID = row.categoryID;
                var categoryName = row.categoryName;

                var dropdownMenu = '<div class="dropdown">' +
                    '<button class="btn btn-secondary dropdown-toggle" type="button" id="dropdownMenuButton' + categoryID + '" data-toggle="dropdown" aria-haspopup="true" aria-expanded="false">' +
                    'Action' +
                    '</button>' +
                    '<div class="dropdown-menu" aria-labelledby="dropdownMenuButton' + categoryID + '">' +
                    '<a class="dropdown-item" href="#" onclick="openEditModal(' + categoryID + ', \'' + categoryName + '\')">Sửa</a>' +
                    '<a class="dropdown-item" href="#" onclick="openDeleteModal(' + categoryID + ', \'' + categoryName + '\')">Xóa</a>' +
                    '</div>' +
                    '</div>';

                return dropdownMenu;

            }
        },
        { data: 'categoryID' },
        { data: 'categoryName' }
    ]
});
function openDeleteModal(categoryID, categoryName) {
    $('#deleteCategoryID').val(categoryID);
    $('#categoryName').text(categoryName);
    $('#deleteModal').modal('show');
}

$('#deleteCategoryForm').on('submit', function (event) {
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
                console.log(response.success);

                alert('Xóa thể loại thành công');
            } else {
                console.log(response.success);

                alert(response.message);
            }
        },
        error: function (xhr, status, error) {
            alert('Xóa thất bại');
        }
    });
});


$('#editCategoryForm').on('submit', function (event) {
    event.preventDefault();

    var form = $(this);
    var url = form.attr('action');
    console.log(form);
    $.ajax({
        type: 'POST',
        url: url,
        data: form.serialize(),
        success: function (response) {

            $('#editCategoryModal').modal('hide');
            table.ajax.reload();

            alert('Sửa thể loại thành công');
        },
        error: function (xhr, status, error) {
            alert('Thêm thất bại');
        }
    });
});

$('#createCategoryForm').on('submit', function (event) {
    event.preventDefault();

    var form = $(this);
    var url = form.attr('action');
    console.log(form);
    $.ajax({
        type: 'POST',
        url: url,
        data: form.serialize(),
        success: function (response) {
            $('#createCategoryModal').modal('hide');
            table.ajax.reload();
            alert('Thêm thể loại thành công');
        },
        error: function (xhr, status, error) {
            alert('Thêm danh mục thất bại');
        }
    });
});
    

window.openEditModal = function (categoryID, categoryName) {
    $('#editCategoryID').val(categoryID);
    $('#editCategoryName').val(categoryName);

    $('#editCategoryModal').modal('show');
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

    var categoryName = $('#categoryName').val().trim();
    if (categoryName === "") {
        $('#categoryNameError').text('Tên danh mục không được để trống');
        isValid = false;
    }

    toggleSaveButton(isValid);

    return isValid;
}

function clearErrors() {
    $('#categoryNameError').text('');
}

function toggleSaveButton(isValid) {
    var saveButton = $('.btn-save');

    if (isValid) {
        saveButton.prop('disabled', false);
    } else {
        saveButton.prop('disabled', true);
    }
}

$('#categoryName').on('input', function () {
    validateForm();
});

$('.filterCheckbox').change(function () {
    var selectedCategories = [];
    $('.filterCheckbox:checked').each(function () {
        selectedCategories.push($(this).val());
    });
    var searchPattern = selectedCategories.join('|');
    table.column(2).search(searchPattern, true, false).draw();
}); 



