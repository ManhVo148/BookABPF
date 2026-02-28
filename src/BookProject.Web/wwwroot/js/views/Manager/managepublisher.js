var table =$('#publisherTable').DataTable({
    ajax: {
        url: '/Manager/GetAllPublisher',
        dataSrc: 'result'
    },
    columns: [
        {
            data: null,
            render: function (data, type, row) {
                var publisherId = row.publisherId;
                var publisherName = row.publisherName;
                var publisherAddress = row.publisherAddress;
                var publisherPhone = row.publisherPhone;

                var dropdownMenu = '<div class="dropdown">' +
                    '<button class="btn btn-secondary dropdown-toggle" type="button" id="dropdownMenuButton' + publisherId + '" data-toggle="dropdown" aria-haspopup="true" aria-expanded="false">' +
                    'Action' +
                    '</button>' +
                    '<div class="dropdown-menu" aria-labelledby="dropdownMenuButton' + publisherId + '">' +
                    '<a class="dropdown-item" href="#" onclick="openEditModal(' + publisherId + ', \'' + publisherName + '\',\'' + publisherAddress + '\',\'' + publisherPhone + '\')">Sửa</a>' +
                    '<a class="dropdown-item" href="#" onclick="openDeleteModal(' + publisherId + ', \'' + publisherName + '\')">Xóa</a>' +
                    '</div>' +
                    '</div>';

                

                return dropdownMenu;
            }
        },
        { data: 'publisherId' },
        { data: 'publisherName' },
        { data: 'publisherAddress' },
        { data: 'publisherPhone' }
    ]
});


function openDeleteModal(publisherId, publisherName) {
    $('#deletePublisherID').val(publisherId);
    $('#delePublisherName').text(publisherName);
    console.log(publisherName);
    $('#deleteModal').modal('show');
}

$('#deletePublisherForm').on('submit', function (event) {
    event.preventDefault();

    var form = $(this);
    var url = form.attr('action');
    var formData = form.serialize();
    console.log(url);
    console.log(formData);
    $.ajax({
        type: 'POST',
        url: url,
        data: formData,
        success: function (response) {
            if (response.success) {
                $('#deleteModal').modal('hide');
                table.ajax.reload();
                alert('Xóa nhà xuất bản thành công');
            } else {
                alert(response.message);
            }
        },
        error: function (xhr, status, error) {
            alert('Xóa thất bại');
        }
    });
});

$('#createPublisherForm').on('submit', function (event) {
    event.preventDefault();

    var form = $(this);
    var url = form.attr('action');
    console.log(form);
    $.ajax({
        type: 'POST',
        url: url,
        data: form.serialize(),
        success: function (response) {
            $('#createPublisherModal').modal('hide');
            table.ajax.reload();
            alert('Thêm nhà xuất bản thành công');
        },
        error: function (xhr, status, error) {
            alert('Thất bại');
        }
    });
});

$('#editPublisherForm').on('submit', function (event) {
    event.preventDefault();

    var form = $(this);
    var url = form.attr('action');
    console.log(form);
    $.ajax({
        type: 'POST',
        url: url,
        data: form.serialize(),
        success: function (response) {

            $('#editPublisherModal').modal('hide');
            table.ajax.reload();

            alert('Sửa nhà xuất bản thành công');
        },
        error: function (xhr, status, error) {
            alert('Thất bại');
        }
    });
});

window.openEditModal = function (publisherId, publisherName, publisherAddress, publisherPhone) {
    $('#editPublisherID').val(publisherId);
    $('#editPublisherName').val(publisherName);
    $('#editPublisherAddress').val(publisherAddress);
    $('#editPublisherPhone').val(publisherPhone);

    $('#editPublisherModal').modal('show');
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

    var publisherName = $('#publisherName').val().trim();
    if (publisherName === "") {
        $('#publisherNameError').text('Tên nhà xuất bản không được để trống');
        isValid = false;
    }

    var publisherAddress = $('#publisherAddress').val().trim();
    if (publisherAddress === "") {
        $('#publisherAddressError').text('Địa chỉ nhà xuất bản không được để trống');
        isValid = false;
    }

    var publisherPhone = $('#publisherPhone').val().trim();
    if (publisherPhone === "") {
        $('#publisherPhoneError').text('Số điện thoại nhà xuất bản không được để trống');
        isValid = false;
    }

    toggleSaveButton(isValid);

    return isValid;
}



function clearErrors() {
    $('#publisherNameError').text('');
    $('#publisherAddressError').text('');
    $('#publisherPhoneError').text('');
}

function toggleSaveButton(isValid) {
    var saveButton = $('.btn-save');

    if (isValid) {
        saveButton.prop('disabled', false);
    } else {
        saveButton.prop('disabled', true);
    }
}
$('#publisherName, #publisherAddress, #publisherPhone').on('input', function () {
    validateForm();
});