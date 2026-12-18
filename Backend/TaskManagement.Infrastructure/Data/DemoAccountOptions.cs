namespace TaskManagement.Infrastructure.Data;

/// <summary>
/// Development demo accounts ke passwords. Ye kabhi source code ya appsettings.json mein nahi hote:
/// har developer apne passwords khud user-secrets mein set karta hai, jaise:
///   dotnet user-secrets set "DemoData:AdminPassword" "&lt;your password&gt;" --project TaskManagement.API
/// Password set na ho to us ka demo account banta hi nahi.
/// </summary>
public sealed class DemoAccountOptions
{
    public const string SectionName = "DemoData";

    public string? AdminPassword { get; set; }
    public string? UserPassword { get; set; }
}
