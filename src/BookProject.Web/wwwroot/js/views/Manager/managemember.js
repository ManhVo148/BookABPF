var table= $('#memberTable').DataTable({
    ajax: {
        url: '/Manager/GetAllMember',
        dataSrc: 'result'
    },
    columns: [
        {
            data: null,
            render: function (data, type, row) {
                var memberID = row.memberID;
                var firstName = row.firstName;
                var lastName = row.lastName;
                var address = row.address;
                var phone = row.phone;
                var email = row.email;
                var password = row.password;
                var memberRoleID = row.memberRoleID;

 
                var dropdownMenu = '<div class="dropdown">' +
                    '<button class="btn btn-secondary dropdown-toggle" type="button" id="dropdownMenuButton' + memberID + '" data-toggle="dropdown" aria-haspopup="true" aria-expanded="false">' +
                    'Action' +
                    '</button>' +
                    '<div class="dropdown-menu" aria-labelledby="dropdownMenuButton' + memberID + '">' +
                    '<a class="dropdown-item" href="#" onclick="openEditModal(' + memberID + ', \'' + firstName + '\',\'' + lastName + '\',\'' + address + '\',\'' + phone + '\',\'' + email + '\',\'' + password + '\',\'' + memberRoleID + '\')">Sửa</a>' +
                    '<a class="dropdown-item" href="#" onclick="openDeleteModal(' + memberID + ',\'' + email + '\')">Xóa</a>' +
                    '</div>' +
                    '</div>';

               

                return dropdownMenu;
            }
        },
        { data: 'memberID' },
        { data: 'firstName' },
        { data: 'lastName' },
        { data: 'email' },
        { data: 'phone' },
        { data: 'address' },
        { data: 'password' },
        { data: 'memberRoleID' },
        { data: 'memberRoleName' },
        { data: 'quantityLoan' }
    ],
    columnDefs: [
        {
            targets: [8],
            visible: false,
            searchable: false
        }
    ]
});


$('#createMemberForm').on('submit', function (event) {
    event.preventDefault();

    var form = $(this);
    var url = form.attr('action');
    console.log(form);
    $.ajax({
        type: 'POST',
        url: url,
        data: form.serialize(),
        success: function (response) {
            $('#createMemberModal').modal('hide');
            table.ajax.reload();
            alert('Thêm người dùng thành công');
        },
        error: function (xhr, status, error) {
            alert('Thêm người dùng thất bại');
        }
    });
});


function openDeleteModal(memberID, email) {
    $('#deleteMemberID').val(memberID);
    $('#deleteEmail').text(email);
    $('#deleteModal').modal('show');
}

$('#deleteMemberForm').on('submit', function (event) {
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
                console.log(response.message);
                alert('Xóa người dùng thành công');
            } else {
                alert(response.message);
            }
        },
        error: function (xhr, status, error) {
            alert('Xóa thất bại');
        }
    });
});


window.openEditModal = function (memberID, firstName, lastName, address, phone, email, password, memberRoleID) {
    $('#editMemberID').val(memberID);
    $('#editFirstName').val(firstName);
    $('#editLastName').val(lastName);
    $('#editAddress').val(address);
    $('#editEmail').val(email);
    $('#editPhone').val(phone);
    $('#editPassword').val(password);
    $('#editMemberRoleID').val(memberRoleID);
    $('#editMemberModal').modal('show');
}

$('#editMemberForm').on('submit', function (event) {
    event.preventDefault();

    var form = $(this);
    var url = form.attr('action');
    console.log(form);
    $.ajax({
        type: 'POST',
        url: url,
        data: form.serialize(),
        success: function (response) {

            $('#editMemberModal').modal('hide');
            table.ajax.reload();

            alert('Sửa người dùng thành công');
        },
        error: function (xhr, status, error) {
            alert('Sửa thất bại');
        }
    });
});


$(document).ready(function () {
    var message = $('#Message').val();
    if (message) {

        alert(message);
    }
});

    $('#firstName, #lastName, #address, #phone, #email, #password, select[name="MemberRoleID"]').on('input change', function () {
        validateForm();
    });



    function validateForm() {
        var isValid = true;

        clearErrors();

        var firstName = $('#firstName').val().trim();
        if (firstName === "") {
            $('#firstNameError').text('Tên không được để trống');
            isValid = false;
        }

        var lastName = $('#lastName').val().trim();
        if (lastName === "") {
            $('#lastNameError').text('Họ không được để trống');
            isValid = false;
        }

        var address = $('#address').val().trim();
        if (address === "") {
            $('#addressError').text('Địa chỉ không được để trống');
            isValid = false;
        }

        var phone = $('#phone').val().trim();
        if (phone === "") {
            $('#phoneError').text('Số điện thoại không được để trống');
            isValid = false;
        } else if (!/^\d{10}$/.test(phone)) {
            $('#phoneError').text('Số điện thoại không hợp lệ');
            isValid = false;
        }

        var email = $('#email').val().trim();
        if (email === "") {
            $('#emailError').text('Email không được để trống');
            isValid = false;
        } else if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(email)) {
            $('#emailError').text('Email không hợp lệ.');
            isValid = false;
        }

        var password = $('#password').val().trim();
        if (password === "") {
            $('#passwordError').text('Mật khẩu không được để trống');
            isValid = false;
        }

        var memberRoleID = $('select[name="MemberRoleID"]').val();
        if (memberRoleID === "") {
            isValid = false;
        }

        toggleSaveButton(isValid);

        return isValid;
    }

    function clearErrors() {
        $('#firstNameError').text('');
        $('#lastNameError').text('');
        $('#addressError').text('');
        $('#phoneError').text('');
        $('#emailError').text('');
        $('#passwordError').text('');
    }

    function toggleSaveButton(isValid) {
        var saveButton = $('.btn-save');

        if (isValid) {
            saveButton.prop('disabled', false);
        } else {
            saveButton.prop('disabled', true);
        }
    }
