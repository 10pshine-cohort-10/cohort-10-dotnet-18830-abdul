namespace TaskManagement.Core.Common;

/// <summary>Bana hua JWT token aur uski expiry ka waqt.</summary>
public sealed record AuthToken(string Token, DateTime ExpiresAt);
