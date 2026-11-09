namespace OnlineShop.Application.Common.Errors;
public sealed record Error(string Code, string Description)
{
    public static readonly Error None = new("", "");

    public static readonly Error NullValue = new("General.NullValue", "A null value was provided.");
}