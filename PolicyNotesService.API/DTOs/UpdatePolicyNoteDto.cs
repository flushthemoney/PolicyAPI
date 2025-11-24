namespace PolicyNotesService.API.DTOs;

/// <summary>
/// DTO for updating an existing policy note
/// </summary>
public class UpdatePolicyNoteDto
{
    /// <summary>
    /// The updated content of the note
    /// </summary>
    public string Note { get; set; } = string.Empty;
}
