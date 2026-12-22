// Ajax for the admin's Users page (Views/Admin/Index.cshtml)

// Run this code once the page has loaded
$(function () {

    // Load the table again, then show the message from the server
    function refreshUsers(message) {
        $("#usersContent").load("/Admin #usersContent > *", function () {
            $("#usersMessage").text(message);
        });
    }

    // Only treasurers have permissions, so hide the boxes for the other roles
    function showPermissionBoxes() {
        $("#permissionBoxes").toggle($("#accessRole").val() === "Treasurer");
    }

    // "Change Access" buttons: fill the form with the clicked user's values.
    // The table is replaced after every change, so we listen on the div around it.
    $("#usersContent").on("click", ".access-button", function () {
        const button = $(this);

        $("#accessUserId").val(button.data("id"));
        $("#accessUserName").text(button.data("name"));
        $("#accessRole").val(button.data("role"));
        $("#canReview").prop("checked", button.data("review") === "yes");
        $("#canBudget").prop("checked", button.data("budget") === "yes");
        showPermissionBoxes();

        $("#accessFormError, #usersMessage, #usersError").text("");
        bootstrap.Modal.getOrCreateInstance("#accessModal").show();
    });

    $("#accessRole").on("change", showPermissionBoxes);

    // "Save Access" button: send the new role and permissions to the server
    $("#accessForm").on("submit", function (event) {
        event.preventDefault(); // stop the normal submit, which would reload the page

        const form = $(this);
        const button = $("#saveAccessButton");

        $("#accessFormError").text("");
        button.prop("disabled", true); // no double clicks

        $.post(form.attr("action"), form.serialize())
            .done(function (result) {
                bootstrap.Modal.getOrCreateInstance("#accessModal").hide();
                refreshUsers(result.message);
            })
            .fail(function (xhr) {
                const message = xhr.responseJSON?.message
                    ?? "Could not save the access. Please try again.";
                $("#accessFormError").text(message);
            })
            .always(function () {
                button.prop("disabled", false);
            });
    });

    // "Lock" and "Unlock" buttons
    $("#usersContent").on("click", ".lock-button", function () {
        const button = $(this);
        const form = $("#lockForm");

        $("#lockUserId").val(button.data("id"));
        $("#lockValue").val(button.data("locked")); // true = lock, false = unlock

        $("#usersMessage, #usersError").text("");
        button.prop("disabled", true); // no double clicks

        $.post(form.attr("action"), form.serialize())
            .done(function (result) {
                refreshUsers(result.message);
            })
            .fail(function (xhr) {
                const message = xhr.responseJSON?.message
                    ?? "Could not change the lock. Please try again.";
                $("#usersError").text(message);
                button.prop("disabled", false);
            });
    });
});
