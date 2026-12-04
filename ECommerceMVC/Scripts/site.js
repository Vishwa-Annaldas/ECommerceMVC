// ShopSphere - site-wide JavaScript
$(function () {
    "use strict";

    // Auto-dismiss success alerts after a few seconds
    setTimeout(function () {
        $(".alert-success").fadeOut(400);
    }, 3500);

    // Confirm before submitting any "Delete" forms as an extra safety net
    $("form").on("submit", function (e) {
        var $form = $(this);
        if ($form.find('button[type="submit"].btn-danger').length && !$form.data("confirmed")) {
            var confirmed = window.confirm("Are you sure you want to delete this item?");
            if (!confirmed) {
                e.preventDefault();
            }
        }
    });

    // Prevent quantity inputs from going below zero
    $(document).on("change", ".qty-input", function () {
        var val = parseInt($(this).val(), 10);
        if (isNaN(val) || val < 0) {
            $(this).val(0);
        }
    });

    // Disable Add to Cart button briefly to avoid duplicate submits
    $(".add-to-cart-form").on("submit", function () {
        $(this).find("button[type=submit]").prop("disabled", true).text("Adding...");
    });
});
