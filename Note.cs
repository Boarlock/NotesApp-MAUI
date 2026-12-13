
namespace Notes;

public class Note {

    public Guid Id { get; init; } = Guid.NewGuid();

    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string LastModifiedStringClean => LastModified.ToLocalTime().ToString("MMM dd, yyyy '●' hh:mm tt");

    public DateTime Created { get; init; } = DateTime.UtcNow;
    public DateTime LastModified { get; set; } = DateTime.UtcNow;
}
