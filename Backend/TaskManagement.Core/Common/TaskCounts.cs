namespace TaskManagement.Core.Common;

/// <summary>
/// Dashboard ke saare counts, jo database se EK hi query mein aate hain
/// (taake sab numbers ek hi waqt ke data ke hon).
/// </summary>
public sealed record TaskCounts(int Total, int Pending, int InProgress, int Completed, int Overdue)
{
    public static readonly TaskCounts Empty = new(0, 0, 0, 0, 0);
}
