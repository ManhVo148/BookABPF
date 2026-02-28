$(document).ready(function () {
    var $loanDateInput = $('#loanDate');
    var $returnDateInput = $('#returnDate');

    function setMinReturnDate() {
        $returnDateInput.attr('min', $loanDateInput.val());
        if ($returnDateInput.val() < $loanDateInput.val()) {
            $returnDateInput.val($loanDateInput.val());
        }
    }
    setMinReturnDate();
    $loanDateInput.on('change', setMinReturnDate);
});


$(document).ready(function () {
    var message = $('#Message').val();
    if (message) {

        alert(message);
    }
});

 