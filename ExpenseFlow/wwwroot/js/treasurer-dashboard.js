// Ajax for the Treasurer dashboard (Views/Treasurer/Index.cshtml)

// Run this code once the page has loaded
$(function () {

    // "Review" buttons: show the clicked claim in the form.
    // The table is replaced after every review, so we listen on the div around it.
    // That way the Review buttons in the new table work too.
    $("#dashboardContent").on("click", ".review-button", function () {
        const button = $(this);

        $("#reviewId").val(button.data("id"));
        $("#reviewHeading").text("Review Claim " + button.data("claim-id"));
        $("#reviewClaimTitle").text(button.data("title"));
        $("#reviewClaimDetails").text(button.data("member") + ", PKR " + button.data("amount"));

        // Clear what was left from the previous claim
        $("#reviewNote").val("");
        $("#reviewFormError").text("");
        $("#reviewMessage").text("");

        bootstrap.Modal.getOrCreateInstance("#reviewModal").show();
    });

    // "Approve" and "Reject" buttons: send the decision to the server
    $(".decision-button").on("click", function () {
        const form = $("#reviewForm");
        const approve = $(this).data("approve"); // true or false

        $("#reviewFormError").text("");
        $(".decision-button").prop("disabled", true); // no double clicks

        // $.ajax is the full version: $.get and $.post are shortcuts for it
        $.ajax({
            url: form.attr("action"), // "/Treasurer/Review"
            type: "POST",
            data: form.serialize() + "&approve=" + approve,

            // The server saved the decision
            success: function (result) {
                bootstrap.Modal.getOrCreateInstance("#reviewModal").hide();

                // Refresh the cards, the progress bar and the table, then show the message
                $("#dashboardContent").load("/Treasurer #dashboardContent > *", function () {
                    $("#reviewMessage").text(result.message);
                });
            },

            // The server refused it, or could not be reached
            error: function (xhr) {
                const message = xhr.responseJSON?.message
                    ?? "Could not save the decision. Please try again.";
                $("#reviewFormError").text(message);
            },

            // Runs at the end in both cases
            complete: function () {
                $(".decision-button").prop("disabled", false);
            }
        });
    });

    // Budget editing is the next feature
    $("#manageBudgetButton").on("click", function () {
        $("#budgetMessage").text("Budget editing is not available yet.");
    });
});
