// ============================================================
// PaymentOptions.cs
// Exercise 3: The Silent Crash — Options Pattern
//
// Strongly-typed configuration class that PREVENTS the app from
// starting when required settings are missing.
// ============================================================

/*using System.ComponentModel.DataAnnotations;

// TODO 1: Create a class called PaymentOptions with two validated properties.
public class PaymentOptions
{
    // [Required] causes OptionsValidationException at startup if GatewayUrl is absent.
    [Required]
    public required string GatewayUrl { get; init; }

    // [Range] enforces business rules on deposit amounts (in Ethiopian Birr).
    [Range(100, 100_000)]
    public decimal MaxDepositBirr { get; init; }
}*/
// ============================================================
//  Exercise 3 – Fix: Silent Crash  →  Options Pattern with Startup Validation
// ============================================================
//
//  THE BUG (previous pattern):
//
//      var url = _config["GatewayUrl"];   // ← WRONG
//      // If the key is missing, url is null.  The app starts fine.
//      // The crash only happens when the FIRST student tries to pay
//      // – a NullReferenceException at 2 AM with a real customer waiting.
//
//  THE FIX: a strongly-typed options class with [Required] / [Range]
//  attributes and ValidateOnStart().  If the configuration section is
//  missing or invalid the process refuses to start and prints a clear
//  OptionsValidationException – caught at deploy time, not at user-facing
//  failure time.
// ============================================================

using System.ComponentModel.DataAnnotations;

// TODO 1 – Strongly-typed options class.
//   [Required]       → GatewayUrl must exist and must not be empty.
//   [Range(...)]     → MaxDepositBirr must be between 100 and 100 000 Birr.
public class PaymentOptions
{
    // The JSON section name used in BindConfiguration (see Program.cs)
    public const string SectionName = "Payments";

    // Required: app cannot run without a payment gateway URL
    [Required(ErrorMessage = "The GatewayUrl field is required.")]
    public required string GatewayUrl { get; init; }

    // Range: guard against nonsensical deposit limits
    [Range(100, 100_000,
           ErrorMessage = "MaxDepositBirr must be between 100 and 100 000.")]
    public decimal MaxDepositBirr { get; init; }
}