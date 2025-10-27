namespace GenovationAiTask.Domain.ValueObjects;

public class TaskTitle
{
    public string Value { get; private set; }

    public TaskTitle(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Task title cannot be null or empty", nameof(value));

        if (value.Length > 200)
            throw new ArgumentException("Task title cannot exceed 200 characters", nameof(value));

        Value = value;
    }

    public override bool Equals(object? obj)
    {
        return obj is TaskTitle title && Value == title.Value;
    }

    public override int GetHashCode()
    {
        return Value?.GetHashCode() ?? 0;
    }

    public static implicit operator string(TaskTitle title) => title.Value;
}

