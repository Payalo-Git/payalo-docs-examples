namespace Payalo.Sample.Console.Integration.Models;

// RFC 7807 Problem Details body. The gateway returns this as `application/problem+json`
// for most error responses (validation, business-logic, server errors). A 401, a 503 from
// the API key check, and a 404 or 405 from an address that matches no route have no body.
//
// `ErrorCode` is the machine-readable identifier you should branch on in code; `Detail`
// is the human-readable message you can show to the user (or log).
public sealed class ProblemDetailsDto
{
    public string? Type { get; set; }
    public string? Title { get; set; }
    public int Status { get; set; }
    public string? Detail { get; set; }
    public string? ErrorCode { get; set; }
}
