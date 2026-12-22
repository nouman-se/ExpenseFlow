// Ajax for the Member dashboard (Views/Member/Index.cshtml)

// Run this code once the page has loaded
$(function () {

    // "+ New Claim" button: get the categories, fill the dropdown, open the form
    $("#newClaimButton").on("click", function () {
        $("#claimMessage").text("");
        $("#claimFormError").text("");

        $.get("/Member/Categories")
            .done(function (categories) {
                // Runs when the server answers.
                // categories = [{ id: 1, name: "Travel" }, { id: 2, name: "Materials" }, ...]
                const dropdown = $("#claimCategory");
                dropdown.empty();
                dropdown.append($("<option>").val("").text("Choose a category"));

                categories.forEach(function (category) {
                    dropdown.append($("<option>").val(category.name).text(category.name));
                });

                // Fill in the unfinished claim (if there is one), then open the form
                loadDraft().always(function () {
                    bootstrap.Modal.getOrCreateInstance("#newClaimModal").show();
                });
            })
            .fail(function () {
                // Runs when something goes wrong
                $("#claimMessage").text("Could not load the categories. Please try again.");
            });
    });

    // Asks the server for the draft in the session and puts it into the form
    function loadDraft() {
        return $.get("/Member/Draft").done(function (draft) {
            // draft = { title: "Bus fare", category: "Travel", amount: "500", ... } or null
            $("#draftNote").toggleClass("d-none", !draft);

            if (draft) {
                $("#claimTitle").val(draft.title);
                $("#claimCategory").val(draft.category ?? "");
                $("#claimAmount").val(draft.amount);
                $("#claimDate").val(draft.expenseDate);
                $("#claimDescription").val(draft.description);
            }
        });
    }

    // Sends the form as it is now to the session. An empty form deletes the draft.
    function saveDraft() {
        $.post("/Member/SaveDraft", $("#newClaimForm").serialize());
    }

    // Save the draft when the member leaves a field, and when the form closes
    $("#newClaimForm").on("change", saveDraft);
    $("#newClaimModal").on("hide.bs.modal", saveDraft);

    // "Start over" empties the form (type="reset"), so hide the note too
    $("#newClaimForm").on("reset", function () {
        $("#draftNote").addClass("d-none");
    });

    // "Submit Claim" button: send the form to the server without reloading the page
    $("#newClaimForm").on("submit", function (event) {
        event.preventDefault(); // stop the normal submit, which would reload the page

        const form = $(this);
        const button = $("#submitClaimButton");

        $("#claimFormError").text("");
        button.prop("disabled", true); // so a double click cannot save the claim twice

        // form.attr("action") is "/Member/Create"
        // form.serialize() is "Title=Bus+fare&Category=Travel&Amount=500..."
        $.post(form.attr("action"), form.serialize())
            .done(function (result) {
                form.trigger("reset");
                bootstrap.Modal.getOrCreateInstance("#newClaimModal").hide();
                $("#claimMessage").text(result.message);

                // Get the dashboard again and replace only the cards and the table
                $("#dashboardContent").load("/Member #dashboardContent > *");
            })
            .fail(function (xhr) {
                // The server sends a message when a field is not valid
                const message = xhr.responseJSON?.message
                    ?? "Could not submit the claim. Please try again.";
                $("#claimFormError").text(message);
            })
            .always(function () {
                button.prop("disabled", false);
            });
    });
});
