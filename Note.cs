
namespace Notes;

public class Note {

    public Guid Id { get; set; } = Guid.NewGuid();
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;

    public DateTime Created { get; init; } = DateTime.Now;
    public DateTime LastModified { get; set; } = DateTime.Now;
}
