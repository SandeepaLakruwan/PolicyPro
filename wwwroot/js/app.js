// wwwroot/js/app.js
// Global jQuery utilities for PolicyPro

$(document).ready(function () {

    // Auto-dismiss alerts after 5 seconds
    setTimeout(function () {
        $('.alert-dismissible').fadeOut('slow');
    }, 5000);

    // Format number inputs with commas on blur
    $('input[type="number"]').on('blur', function () {
        const val = parseFloat($(this).val());
        if (!isNaN(val)) {
            // Show formatted display next to the input
            const formatted = val.toLocaleString('en-LK');
            $(this).attr('title', 'Rs. ' + formatted);
        }
    });

    // Confirm before submitting claims
    $('form[action="/Claim/Submit"]').on('submit', function (e) {
        const amount = $('input[name="ClaimAmount"]').val();
        if (!confirm(`Submit claim for Rs. ${parseFloat(amount).toLocaleString('en-LK')}?`)) {
            e.preventDefault();
        }
    });

    // Confirm before making payments
    $('form[action="/Payment/Pay"]').on('submit', function (e) {
        const amount = $('input[name="Amount"]').val();
        if (!confirm(`Process payment of Rs. ${parseFloat(amount).toLocaleString('en-LK')}?`)) {
            e.preventDefault();
        }
    });
});