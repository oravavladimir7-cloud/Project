namespace RepairDesk.Domain.Common;

public static class Guard
{
    public static string NotEmpty(string? value, string fieldName)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new DomainException($"{fieldName} ei tohi olla tühi.");
        return value.Trim();
    }

    public static void Against(bool condition, string message)
    {
        if (condition) throw new DomainException(message);
    }
}
