namespace TaskManagement.Core.DTOs.Dashboard;

/// <summary>
/// Dashboard screen ke counts. Assignment: "Get user specific task count with different task status,
/// in case of admin show all task count".
/// </summary>
public class DashboardSummaryDto
{
    /// <summary>"AllTasks" (Admin) ya "MyTasks" (regular user).</summary>
    public string Scope { get; set; } = string.Empty;
    public int TotalTasks { get; set; }
    public int PendingCount { get; set; }
    public int InProgressCount { get; set; }
    public int CompletedCount { get; set; }
    public int OverdueCount { get; set; }
}
