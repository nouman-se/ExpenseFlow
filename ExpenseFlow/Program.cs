using ExpenseFlow.Data;
using ExpenseFlow.Hubs;
using ExpenseFlow.Middleware;
using ExpenseFlow.Models;
using ExpenseFlow.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ---------- Services ----------

// Database: SQL Server LocalDB, connection string from appsettings.json
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

// Identity: our ApplicationUser, no email confirmation, and roles (Member / Treasurer / Admin).
builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;

    // Lockout: after 5 wrong passwords in a row, the account is locked for 5 minutes
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
})
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>();

// The login cookie remembers the user's role and permissions. Compare it with the database
// every minute (the default is 30), so changes made by the admin take effect quickly.
builder.Services.Configure<SecurityStampValidatorOptions>(options =>
{
    options.ValidationInterval = TimeSpan.FromMinutes(1);
});

// Policies: named rules, used as [Authorize(Policy = "...")] in TreasurerController.
// Each rule checks for one Identity claim: a fact stored about the logged-in user.
// (Not an ExpenseClaim, which is a request for money.)
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy(Policies.CanReviewExpenses, policy =>
        policy.RequireClaim(Permissions.ClaimType, Permissions.ReviewExpenses));

    options.AddPolicy(Policies.CanManageBudget, policy =>
        policy.RequireClaim(Permissions.ClaimType, Permissions.ManageBudget));
});

// Repositories (Dapper): when a class asks for the interface, give it this class.
// Scoped = one object per web request.
builder.Services.AddScoped<IExpenseClaimRepository, ExpenseClaimRepository>();
builder.Services.AddScoped<IBudgetRepository, BudgetRepository>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();

// In-memory cache: keeps data in the server's RAM so we do not ask the database every time.
// Used by CategoryRepository.
builder.Services.AddMemoryCache();

// Session: private, temporary data for one visitor (used for the unfinished New Claim form).
// The data stays in the server's memory; the browser only gets a cookie with the session's ID.
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.Cookie.Name = "ExpenseFlow.Session";
    options.Cookie.HttpOnly = true;                 // JavaScript cannot read the cookie
    options.Cookie.IsEssential = true;              // the feature does not work without it
    options.IdleTimeout = TimeSpan.FromMinutes(20); // forgotten after 20 minutes without a request
});

// SignalR: lets the server send messages to open pages (live notifications).
builder.Services.AddSignalR();
builder.Services.AddScoped<ClaimNotifier>();

builder.Services.AddControllersWithViews();

var app = builder.Build();

// ---------- Seed roles, demo accounts and D1 sample data ----------
using (var scope = app.Services.CreateScope())
{
    await DbSeeder.SeedAsync(scope.ServiceProvider);
}

// ---------- HTTP request pipeline ----------
// Our own middleware. It is first, so it sees every request before the others
// and every response after them, and it can measure the full time.
app.UseMiddleware<RequestLoggingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

// Makes HttpContext.Session available. It must come before the controllers run.
app.UseSession();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapRazorPages()
   .WithStaticAssets();

// The address the browsers connect to (see wwwroot/js/notifications.js)
app.MapHub<NotificationHub>("/notificationHub");

app.Run();
