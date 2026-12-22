// Ajax for the admin's Categories page (Views/Admin/Categories.cshtml)

// Run this code once the page has loaded
$(function () {

    // Opens the form for a new category (id 0) or for renaming one
    function openCategoryForm(heading, id, name) {
        $("#categoryModalHeading").text(heading);
        $("#categoryId").val(id);
        $("#categoryName").val(name);
        $("#categoryFormError, #categoriesMessage").text("");
        bootstrap.Modal.getOrCreateInstance("#categoryModal").show();
    }

    // Sends a form to the server. Used by both forms on this page.
    function sendForm(form, button, modalId, errorId) {
        $(errorId).text("");
        button.prop("disabled", true); // no double clicks

        $.post(form.attr("action"), form.serialize())
            .done(function (result) {
                bootstrap.Modal.getOrCreateInstance(modalId).hide();

                // Load the table again, then show the message from the server
                $("#categoriesContent").load("/Admin/Categories #categoriesContent > *", function () {
                    $("#categoriesMessage").text(result.message);
                });
            })
            .fail(function (xhr) {
                const message = xhr.responseJSON?.message
                    ?? "Could not save the change. Please try again.";
                $(errorId).text(message);
            })
            .always(function () {
                button.prop("disabled", false);
            });
    }

    $("#addCategoryButton").on("click", function () {
        openCategoryForm("Add Category", 0, "");
    });

    // The table is replaced after every change, so we listen on the div around it
    $("#categoriesContent").on("click", ".rename-button", function () {
        openCategoryForm("Rename Category", $(this).data("id"), $(this).data("name"));
    });

    $("#categoriesContent").on("click", ".delete-button", function () {
        $("#deleteId").val($(this).data("id"));
        $("#deleteName").text($(this).data("name"));
        $("#deleteFormError, #categoriesMessage").text("");
        bootstrap.Modal.getOrCreateInstance("#deleteModal").show();
    });

    $("#categoryForm").on("submit", function (event) {
        event.preventDefault(); // stop the normal submit, which would reload the page
        sendForm($(this), $("#saveCategoryButton"), "#categoryModal", "#categoryFormError");
    });

    $("#deleteForm").on("submit", function (event) {
        event.preventDefault();
        sendForm($(this), $("#confirmDeleteButton"), "#deleteModal", "#deleteFormError");
    });
});
