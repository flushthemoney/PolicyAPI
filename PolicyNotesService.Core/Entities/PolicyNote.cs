namespace PolicyNotesService.Core.Entities;

/// <summary>
/// Represents an internal note for a customer insurance policy
/// </summary>
public class PolicyNote
{
    /// <summary>
    /// Unique identifier for the note
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// The policy number associated with this note
    /// </summary>
    public string PolicyNumber { get; set; } = string.Empty;

    /// <summary>
    /// The content of the note
    /// </summary>
    public string Note { get; set; } = string.Empty;

    /// <summary>
    /// Date and time when the note was created
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Date and time when the note was last updated
    /// </summary>
    public DateTime? UpdatedAt { get; set; }
}
