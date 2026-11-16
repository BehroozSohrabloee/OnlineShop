namespace OnlineShop.Application.Common.Errors;

public sealed record Error(string Code, string Description)
{
    public static readonly Error None = new("", "");

    public static readonly Error NullValue = new("General.NullValue", "A null value was provided.");

    public static Error NotFound(string code, string message) => new(code, message);
    public static Error Conflict(string code, string message) => new(code, message);
}