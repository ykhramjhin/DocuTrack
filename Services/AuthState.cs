using DocuTrack.Models;

namespace DocuTrack.Services;

public class AuthState {
    public User CurrentUser { get; private set; } = new User {
        Username = "admin",
        Email = "admin@docutrack.io",
        Role = UserRole.Admin
    };

    public event Action? OnChange;

    public void LoginAs(User user) {
        CurrentUser = user;
        OnChange?.Invoke();
    }

    public bool CanUpload => CurrentUser.Role != UserRole.Viewer;
    public bool CanEdit => CurrentUser.Role == UserRole.Admin || CurrentUser.Role == UserRole.Manager || CurrentUser.Role == UserRole.Editor;
    public bool CanApprove => CurrentUser.Role == UserRole.Admin || CurrentUser.Role == UserRole.Manager;
    public bool IsAdmin => CurrentUser.Role == UserRole.Admin;
}
