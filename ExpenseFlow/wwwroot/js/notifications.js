// Live notifications with SignalR, for every logged-in page (loaded in _Layout.cshtml)

$(function () {

    // The address must match app.MapHub in Program.cs
    const connection = new signalR.HubConnectionBuilder()
        .withUrl("/notificationHub")
        .withAutomaticReconnect() // try again if the connection is lost
        .build();

    // Runs every time the server sends "ReceiveNotification" (see ClaimNotifier.cs)
    // notification = { type: "approved", title: "Claim approved", message: "...", url: "..." }
    connection.on("ReceiveNotification", function (notification) {
        showNotification(notification);
        refreshDashboard();
    });

    connection.start().catch(function (error) {
        // The page still works without live notifications
        console.error("Notifications are not available:", error);
    });

    // Copies the hidden template in the layout, fills it in and shows it as a Bootstrap toast
    function showNotification(notification) {
        const icons = {
            pending: "bi-receipt",
            approved: "bi-check-lg",
            rejected: "bi-x-lg"
        };

        const template = document.getElementById("notificationTemplate");
        const toast = $(template.content.firstElementChild.cloneNode(true));

        // .text() and not .html(): a claim title can never run as code in this page
        toast.find(".notification-title").text(notification.title);
        toast.find(".notification-message").text(notification.message);
        toast.find(".notification-link").attr("href", notification.url);
        toast.find(".notification-icon").addClass("status-" + notification.type);
        toast.find(".notification-icon i").addClass(icons[notification.type]);

        // Remove it from the page after it closes
        toast.on("hidden.bs.toast", function () {
            toast.remove();
        });

        $("#notificationArea").append(toast);
        new bootstrap.Toast(toast[0], { delay: 10000 }).show(); // 10 seconds
    }

    // If a dashboard is open, reload its cards and table so they match the notification.
    // An open pop-up form is outside this div, so nothing typed there is lost.
    function refreshDashboard() {
        if ($("#dashboardContent").length > 0) {
            $("#dashboardContent").load(location.pathname + " #dashboardContent > *");
        }
    }
});
