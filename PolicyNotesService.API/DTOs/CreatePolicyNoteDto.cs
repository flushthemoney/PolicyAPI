namespace PolicyNotesService.API.DTOs;

/// <summary>
/// DTO for creating a new policy note
/// </summary>
public class CreatePolicyNoteDto
{
    /// <summary>
    /// The policy number associated with this note
    /// </summary>
    public string PolicyNumber { get; set; } = string.Empty;

    /// <summary>
    /// The content of the note
    /// </summary>
    public string Note { get; set; } = string.Empty;
}
