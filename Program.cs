
/*using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

// ── Exercise 2: DI Lifetime Validation ──────────────────────────────────
// Detect illegal lifetime wiring (captive dependencies) at startup,
// NOT at 3 AM under production load.
builder.Host.UseDefaultServiceProvider(options =>
{
    options.ValidateScopes  = true;   // catches Scoped-inside-Singleton
    options.ValidateOnBuild = true;   // runs at startup, not on first resolve
});
builder.Services.AddSingleton<EnrollmentWorker>();
builder.Services.AddScoped<IEnrollmentService, EnrollmentService>();
builder.Services.AddOptions<PaymentOptions>()
    .BindConfiguration("Payments")       // reads appsettings.json "Payments": { … }
    .ValidateDataAnnotations()           // honours [Required], [Range], etc.
    .ValidateOnStart();                  // throws OptionsValidationException at boot
var app = builder.Build();

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/api/enrollments/worker-smoke", (EnrollmentWorker worker) =>
{
    worker.ProcessBatch();
    return Results.Ok("processed");
});
app.MapPost("/api/enrollments/test", async (
    string studentId,
    string courseCode,
    IEnrollmentService svc) =>
{
    var record = await svc.EnrollAsync(studentId, courseCode);
    return Results.Ok(record);
});

app.MapGet("/api/enrollments/{id}", async (
    string id,
    IEnrollmentService svc) =>
{
    var record = await svc.GetByIdAsync(id);
    return record is not null ? Results.Ok(record) : Results.NotFound();
});

app.MapDelete("/api/enrollments/{id}", async (
    string id,
    IEnrollmentService svc) =>
{
    var deleted = await svc.DeleteAsync(id);
    return deleted ? Results.NoContent() : Results.NotFound();
});

// ── Session 1 required endpoint ──────────────────────────────────────────
app.MapGet("/api/assessments/results", (HttpContext ctx) =>
{
    // Returns 401 for anonymous calls (Session 1 prerequisite)
    if (!ctx.User.Identity?.IsAuthenticated ?? true)
        return Results.Unauthorized();

    return Results.Ok(new { message = "Assessment results placeholder" });
});

app.Run();*/
// ============================================================
//  Program.cs  –  TMS API  (Module 4, Sessions 2 + 3)
//  Session 2:  Exercise 2 (DI lifetimes), 3 (Options), 4 (Logging)
//  Session 3:  Exercise 5 (Controllers), 6 (ProblemDetails),
//              7 (Dev/Prod environment toggle)
// ============================================================

using Microsoft.AspNetCore.OpenApi;
using Scalar.AspNetCore;   // Exercise 7 – needed for MapScalarApiReference()

var builder = WebApplication.CreateBuilder(args);

// ─────────────────────────────────────────────────────────────
//  Exercise 2 – Captive Dependency: detect bad lifetime graphs
//  at startup (ValidateOnBuild) not on the first user request.
// ─────────────────────────────────────────────────────────────
builder.Host.UseDefaultServiceProvider(options =>
{
    options.ValidateScopes  = true;
    options.ValidateOnBuild = true;
});

// --- STEP A (BUGGY – uncomment to see the detector fire) ---
// builder.Services.AddSingleton<EnrollmentWorker>();
// builder.Services.AddScoped<IEnrollmentService, EnrollmentService>();
// → Startup throws: "Cannot consume scoped service 'IEnrollmentService'
//   from singleton 'EnrollmentWorker'."  That IS the expected failure.
//   Re-comment and use the fixed registrations below.

// --- FIXED REGISTRATIONS (Session 2 Exercise 2) ---
builder.Services.AddSingleton<EnrollmentWorker>();                    // uses IServiceScopeFactory
builder.Services.AddScoped<IEnrollmentService, EnrollmentService>();  // Scoped – safe

// ─────────────────────────────────────────────────────────────
//  Exercise 3 – Options Pattern: crash at startup on bad config,
//  never at the first user-facing request.
// ─────────────────────────────────────────────────────────────
builder.Services
    .AddOptions<PaymentOptions>()
    .BindConfiguration(PaymentOptions.SectionName)   // "Payments" section in appsettings.json
    .ValidateDataAnnotations()                        // [Required], [Range] enforced
    .ValidateOnStart();                               // fail NOW, not at first checkout

// ─────────────────────────────────────────────────────────────
//  Exercise 6 – TODO 1: ProblemDetails service
//  Converts unhandled exceptions → RFC 9457 JSON envelope.
//  [ApiController] uses this automatically; UseExceptionHandler()
//  (below) routes non-controller exceptions through it too.
// ─────────────────────────────────────────────────────────────
builder.Services.AddProblemDetails();

// ─────────────────────────────────────────────────────────────
//  Exercise 7 – OpenAPI service (required before MapOpenApi())
//  Install first:  dotnet add package Scalar.AspNetCore
// ─────────────────────────────────────────────────────────────
builder.Services.AddOpenApi();

// ─────────────────────────────────────────────────────────────
//  Standard services
// ─────────────────────────────────────────────────────────────
builder.Services.AddControllers();   // Exercise 5 prerequisite

var app = builder.Build();

// ─────────────────────────────────────────────────────────────
//  Exercise 6 – TODO 2: Exception handler (must come first in
//  the pipeline so it can catch exceptions from every middleware
//  and endpoint registered after it).
//
//  Exercise 7 – TODO 3: In Production this IS the only exception
//  handler – no stack traces, no HTML, just ProblemDetails JSON.
//  In Development it is still registered (belt-and-suspenders)
//  but the richer developer-exception page is absent, so you see
//  the same ProblemDetails shape in both environments.
// ─────────────────────────────────────────────────────────────
app.UseExceptionHandler();           // TODO 2 (Exercise 6) + TODO 3 (Exercise 7)

// ─────────────────────────────────────────────────────────────
//  Exercise 6 – TODO 3 (optional): turn empty-body status codes
//  (bare 404, 405 etc.) into the same consistent ProblemDetails
//  JSON shape, not a silent empty response.
// ─────────────────────────────────────────────────────────────
app.UseStatusCodePages();

// ─────────────────────────────────────────────────────────────
//  Exercise 7 – TODO 1 + TODO 2: Environment-aware API explorer
//
//  Development  → OpenAPI document + Scalar interactive UI
//                 Browse: http://localhost:<port>/scalar/v1
//  Production   → neither is exposed; /scalar/v1 returns 404
//
//  Why hide in Production?
//    An interactive explorer is a free attack-surface map for
//    anyone who can reach the host.  It has no place in prod.
// ─────────────────────────────────────────────────────────────
if (app.Environment.IsDevelopment())   // TODO 1
{
    app.MapOpenApi();                  // TODO 2 – serves /openapi/v1.json
    app.MapScalarApiReference();       // TODO 2 – serves /scalar/v1
}

// ─────────────────────────────────────────────────────────────
//  Canonical middleware pipeline order (Session 1 prerequisite)
// ─────────────────────────────────────────────────────────────
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

// ─────────────────────────────────────────────────────────────
//  Exercise 2 smoke-test route
//  PowerShell: 1..15 | ForEach-Object -Parallel {
//      Invoke-WebRequest -Uri "http://localhost:5000/api/enrollments/worker-smoke"
//                        -UseBasicParsing | Out-Null
//  } -ThrottleLimit 15
//  Expected: no cross-request stale data; all 15 calls return 200.
// ─────────────────────────────────────────────────────────────
app.MapGet("/api/enrollments/worker-smoke", (EnrollmentWorker worker) =>
{
    worker.ProcessBatch();
    return Results.Ok("processed");
});

// ─────────────────────────────────────────────────────────────
//  Exercise 6 – TODO 4: test route that throws intentionally.
//  GET /api/error
//  Expected response (both Dev and Prod):
//  {
//    "type":   "https://tools.ietf.org/html/rfc9110#section-15.6.1",
//    "title":  "An error occurred while processing your request.",
//    "status": 500,
//    "detail": "Simulated database failure for ProblemDetails testing"
//  }
//  NOT an HTML stack trace.
// ─────────────────────────────────────────────────────────────
app.MapGet("/api/error", () =>
{
    throw new TmsDatabaseException("Simulated database failure for ProblemDetails testing");
});

// ─────────────────────────────────────────────────────────────
//  Exercise 5 – MVC controllers (GET, POST, DELETE on
//  /api/enrollments).  The controller class lives in
//  Controllers/EnrollmentsController.cs.
//
//  Minimal-API equivalents from Session 2 are REMOVED here;
//  the controller handles all /api/enrollments routes now.
// ─────────────────────────────────────────────────────────────
app.MapControllers();

app.Run();