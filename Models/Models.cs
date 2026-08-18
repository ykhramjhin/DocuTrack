namespace DocuTrack.Models;

public enum UserRole { Admin = 0, Manager = 1, Editor = 2, Viewer = 3 }
public enum DocStatus { Draft = 0, InReview = 1, Approved = 2, Rejected = 3, Archived = 4 }

public class User {
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Username { get; set; } = "";
    public string Email { get; set; } = "";
    public UserRole Role { get; set; } = UserRole.Viewer;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}

public class Document {
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Title { get; set; } = "";
    public string FileName { get; set; } = "";
    public string PreviewUrl { get; set; } = "https://images.unsplash.com/photo-1568667256549-094345857637?auto=format&fit=crop&w=800&q=80";
    public string UploadedBy { get; set; } = "";
    public DocStatus Status { get; set; } = DocStatus.Draft;
    public List<string> Tags { get; set; } = new();
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public List<DocHistory> History { get; set; } = new();
}

public class DocHistory {
    public DateTime At { get; set; } = DateTime.Now;
    public string ByUser { get; set; } = "";
    public string Action { get; set; } = "";
    public DocStatus FromStatus { get; set; }
    public DocStatus ToStatus { get; set; }
}

public class SeedDataWrapper {
    public List<User> Users { get; set; } = new();
    public List<Document> Documents { get; set; } = new();
}
