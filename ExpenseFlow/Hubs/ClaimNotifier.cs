using System.Security.Claims;
using ExpenseFlow.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.SignalR;

namespace ExpenseFlow.Hubs
{
    // Sends the live notifications about expense claims. The controllers use this class.
    public class ClaimNotifier
    {
        // IHubContext lets normal classes send messages through the hub
        private readonly IHubContext<NotificationHub> _hub;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<ClaimNotifier> _logger;

        // ASP.NET Core passes these in automatically (dependency injection)
        public ClaimNotifier(
            IHubContext<NotificationHub> hub,
            UserManager<ApplicationUser> userManager,
            ILogger<ClaimNotifier> logger)
        {
            _hub = hub;
            _userManager = userManager;
            _logger = logger;
        }

        // A member submitted a claim: tell everyone who is allowed to review it
        public async Task NewClaimAsync(ExpenseClaim claim, string memberName)
        {
            try
            {
                // Everyone with the ReviewExpenses permission, except locked accounts
                var permission = new Claim(Permissions.ClaimType, Permissions.ReviewExpenses);
                var reviewers = await _userManager.GetUsersForClaimAsync(permission);
                var reviewerIds = reviewers
                    .Where(u => u.LockoutEnd == null || u.LockoutEnd < DateTimeOffset.UtcNow)
                    .Select(u => u.Id);

                await _hub.Clients.Users(reviewerIds).SendAsync("ReceiveNotification", new
                {
                    type = "pending",
                    title = "New claim to review",
                    message = $"{memberName} submitted {claim.DisplayId}: {claim.Title}, PKR {claim.Amount:N0}.",
                    url = "/Treasurer#pending-claims"
                });
            }
            catch (Exception ex)
            {
                // The claim is already saved, so a failed notification must not
                // show the member an error. We only write it to the log.
                _logger.LogError(ex, "The notification for claim {ClaimId} was not sent", claim.Id);
            }
        }

        // A claim was approved or rejected: tell only the member who submitted it
        public async Task ClaimReviewedAsync(ExpenseClaim claim, ClaimStatus status, string reviewNote)
        {
            try
            {
                string decision = status.ToString().ToLower(); // "approved" or "rejected"

                await _hub.Clients.User(claim.UserId).SendAsync("ReceiveNotification", new
                {
                    type = decision,
                    title = $"Claim {decision}",
                    message = $"{claim.DisplayId}: {claim.Title}, PKR {claim.Amount:N0}. Note: {reviewNote}",
                    url = "/Member#my-claims"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "The notification for claim {ClaimId} was not sent", claim.Id);
            }
        }
    }
}
