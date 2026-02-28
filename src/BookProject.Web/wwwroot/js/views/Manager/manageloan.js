var table= $('#loanTable').DataTable({
    ajax: {
        url: '/Manager/GetAllLoan',
        dataSrc: 'result'
    },
    columns: [
        {
            data: null,
            render: function (data, type, row) {
                var loanID = row.loanID;
                var bookID = row.bookID;
                var tittle = row.tittle;
                var memberID = row.memberID;
                var memberName = row.memberName;
                var image = row.image;
                var loanDate = row.loanDate;
                var returnDate = row.returnDate;
                var status = row.status;


                var dropdownMenu = '<div class="dropdown">' +
                    '<button class="btn btn-secondary dropdown-toggle" type="button" id="dropdownMenuButton' + loanID + '" data-toggle="dropdown" aria-haspopup="true" aria-expanded="false">' +
                    'Action' +
                    '</button>' +
                    '<div class="dropdown-menu" aria-labelledby="dropdownMenuButton' + loanID + '">' +
                    '<a class="dropdown-item" href="#" onclick="openEditModal(' + loanID + ', \'' + memberID + '\', \'' + bookID + '\', \'' + loanDate + '\', \'' + returnDate + '\', \'' + status + '\')">Sửa</a>' +
                   
                    '</div>' +
                    '</div>';

                

                return dropdownMenu ;
            }
        },
        { data: 'loanID' },     
        { data: 'tittle' },
        {
            data: 'image',
            render: function (data, type, row) {
                return '<img src="/' + data + '" width="50px" height="50px" />';
            }
        },
        { data: 'memberID' },
        { data: 'memberName' },
        { data: 'loanDate' },
        { data: 'returnDate' } ,
        {
            data: 'status',
            render: function (data, type, row) {
                if (data == true) {
                    return 'Đã trả'
                }
                return 'Chưa trả';
            }
        },
        { data: 'bookID' }
        
    ],
    columnDefs: [
        {
            targets: [9],
            visible: false,
            searchable: false
        }
    ]
});

window.openEditModal = function (loanID, memberID, bookID, loanDate, returnDate, status) {
    $('#editLoanID').val(loanID);
    $('#editMemberID').val(memberID);
    $('#editBookID').val(bookID);
    $('#editLoanDate').val(loanDate);
    console.log(loanDate);

    $('#editReturnDate').val(returnDate);
    $('#editStatus').val(status);

    $('#editLoanModal').modal('show');
}


$('#addLoanForm').on('submit', function (event) {
    event.preventDefault();

    var form = $(this);
    var url = form.attr('action');
    console.log(form);
    $.ajax({
        type: 'POST',
        url: url,
        data: form.serialize(),
        success: function (response) {
            $('#addLoanModal').modal('hide');
            table.ajax.reload();
            alert('Thêm phiếu mượn thành công');
        },
        error: function (xhr, status, error) {
            alert('Thêm phiếu thất bại');
        }
    });
});

$('#editLoanForm').on('submit', function (event) {
    event.preventDefault();

    var form = $(this);
    var url = form.attr('action');
    console.log(form);
    $.ajax({
        type: 'POST',
        url: url,
        data: form.serialize(),
        success: function (response) {
            $('#editLoanModal').modal('hide');
            table.ajax.reload();
            alert('Sửa phiếu mượn thành công');
        },
        error: function (xhr, status, error) {
            alert('Sửa phiếu thất bại');
        }
    });
});





$(document).ready(function () {
    var message = $('#Message').val();
    if (message) {

        alert(message);
    }
});

function validateLoanForm() {
    var isValid = true;

    clearLoanErrors();

    var memberID = $('#MemberID').val().trim();
    if (memberID === "") {
        $('#MemberIDError').text('Mã người dùng không được để trống');
        isValid = false;
    }

    var bookID = $('#BookID').val();
    if (bookID === "") {
        $('#BookIDError').text('Vui lòng chọn sách');
        isValid = false;
    }

    var loanDate = $('#LoanDate').val();
    if (loanDate === "") {
        $('#LoanDateError').text('Ngày mượn không được để trống');
        isValid = false;
    }

    var returnDate = $('#ReturnDate').val();
    if (returnDate === "") {
        $('#ReturnDateError').text('Ngày trả không được để trống');
        isValid = false;
    }

    toggleLoanSaveButton(isValid);

    return isValid;
}

function clearLoanErrors() {
    $('#MemberIDError').text('');
    $('#BookIDError').text('');
    $('#LoanDateError').text('');
    $('#ReturnDateError').text('');
}

function toggleLoanSaveButton(isValid) {
    var saveButton = $('#addLoanForm .btn-primary');

    if (isValid) {
        saveButton.prop('disabled', false);
    } else {
        saveButton.prop('disabled', true);
    }
}
$('#MemberID, #BookID, #LoanDate, #ReturnDate').on('input change', function () {
    validateLoanForm();
});

