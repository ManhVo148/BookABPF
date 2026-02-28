var table = $('#acceptloanTable').DataTable({
    ajax: {
        url: '/Manager/GetAllAcceptLoan',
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
                    '<a class="dropdown-item" href="#" onclick="openAcceptModal(' + loanID + ')">Duyệt</a>' +
                    '<a class="dropdown-item" href="#" onclick="openEditModal()">Từ chối</a>' +
                    '</div>' +
                    '</div>';



                return dropdownMenu;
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
        { data: 'returnDate' },
        {
            data: 'accept',
            render: function (data, type, row) {
                if (data == true) {
                    return 'Đã duyệt'
                }
                return 'Chờ duyệt';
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

function openAcceptModal(loanID) {
    $('#acceptloanID').val(loanID);
    console.log(loanID);
    $('#acceptModal').modal('show');
}

$('#acceptModalForm').on('submit', function (event) {
    event.preventDefault();

    var form = $(this);
    var url = form.attr('action');
    var formData = form.serialize();
    $.ajax({
        type: 'POST',
        url: url,
        data: formData,
        success: function (response) {

            $('#acceptModal').modal('hide');
            table.ajax.reload();

            alert('Duyệt thành công');
        },
        error: function (xhr, status, error) {
            alert('Thêm thất bại');
        }
    });
});

$(document).ready(function () {
    var message = $('#Message').val();
    if (message) {

        alert(message);
    }
});
 