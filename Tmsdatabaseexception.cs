// ============================================================
//  Exercise 6 – Custom Exception for ProblemDetails Testing
//  File: TmsDatabaseException.cs
// ============================================================
//
//  This exception simulates a domain-layer database failure.
//  It is thrown by the /api/error test route so you can verify
//  that UseExceptionHandler() + AddProblemDetails() converts
//  unhandled exceptions into RFC 9457 ProblemDetails JSON
//  instead of leaking an HTML stack trace.
//
//  Expected response shape when /api/error is called:
//  {
//    "type":   "https://tools.ietf.org/html/rfc9110#section-15.6.1",
//    "title":  "An error occurred while processing your request.",
//    "status": 500,
//    "detail": "Simulated database failure for ProblemDetails testing"
//  }
// ============================================================

public class TmsDatabaseException(string message) : Exception(message);