namespace GenovationAiTask.Domain.ValueObjects;

public class Username
{
    public string Value { get; private set; }

    public Username(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Username cannot be null or empty", nameof(value));

        if (value.Length < 3)
            throw new ArgumentException("Username must be at least 3 characters", nameof(value));

        if (value.Length > 50)
            throw new ArgumentException("Username cannot exceed 50 characters", nameof(value));

        Value = value;
    }

    public override bool Equals(object? obj)
    {
        return obj is Username username && Value == username.Value;
    }

    public override int GetHashCode()
    {
        return Value?.GetHashCode() ?? 0;
    }

    public static implicit operator string(Username username) => username.Value;
}

