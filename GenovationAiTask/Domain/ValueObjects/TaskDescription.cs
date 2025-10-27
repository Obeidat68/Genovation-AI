namespace GenovationAiTask.Domain.ValueObjects;

public class TaskDescription
{
    public string Value { get; private set; }

    public TaskDescription(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Task description cannot be null or empty", nameof(value));

        if (value.Length > 1000)
            throw new ArgumentException("Task description cannot exceed 1000 characters", nameof(value));

        Value = value;
    }

    public override bool Equals(object? obj)
    {
        return obj is TaskDescription description && Value == description.Value;
    }

    public override int GetHashCode()
    {
        return Value?.GetHashCode() ?? 0;
    }

    public static implicit operator string(TaskDescription description) => description.Value;
}

