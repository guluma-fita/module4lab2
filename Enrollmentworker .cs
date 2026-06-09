

/*public class EnrollmentWorker(IServiceScopeFactory scopeFactory)
{
    public void ProcessBatch()
    {
        using var scope = scopeFactory.CreateScope();
        var svc = scope.ServiceProvider.GetRequiredService<IEnrollmentService>();

        // TODO 4: Use the service — the 'using' block above disposes it automatically.
        // Example: simulate recalculating scholarships for any enrolled students.
        var enrollments = svc.GetAllAsync().GetAwaiter().GetResult();

        // (Real logic would go here — for now we just resolve cleanly.)
        _ = enrollments; // suppress unused-variable warning
    }
}*/

public class EnrollmentWorker(IServiceScopeFactory scopeFactory)
{
    public void ProcessBatch()
    {
        // TODO 2 – Create a short-lived scope.
        // 'using' guarantees the scope (and everything it owns, including the
        // scoped IEnrollmentService) is disposed when the block exits.
        using var scope = scopeFactory.CreateScope();

        // TODO 3 – Resolve IEnrollmentService from the NEW scope's provider,
        // NOT from the root app.Services – that would re-introduce the bug.
        var svc = scope.ServiceProvider
                       .GetRequiredService<IEnrollmentService>();

        // TODO 4 – Use the service.  When the 'using' block ends, the scope
        // disposes svc automatically.  Nothing leaks to the next call.
        var enrollments = svc.GetAllAsync().GetAwaiter().GetResult();

        Console.WriteLine(
            $"[EnrollmentWorker] ProcessBatch completed – {enrollments.Count} record(s) in store.");
    }
}