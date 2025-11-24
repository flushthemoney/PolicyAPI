using PolicyNotesService.Core.Entities;

namespace PolicyNotesService.Core.Interfaces;

/// <summary>
/// Service interface for business logic related to policy notes
/// </summary>
public interface IPolicyNoteService
{
    /// <summary>
    /// Retrieves all policy notes
    /// </summary>
    Task<IEnumerable<PolicyNote>> GetAllNotesAsync();

    /// <summary>
    /// Retrieves a policy note by its ID
    /// </summary>
    Task<PolicyNote?> GetNoteByIdAsync(int id);

    /// <summary>
    /// Retrieves all notes for a specific policy number
    /// </summary>
    Task<IEnumerable<PolicyNote>> GetNotesByPolicyNumberAsync(string policyNumber);

    /// <summary>
    /// Creates a new policy note
    /// </summary>
    Task<PolicyNote> CreateNoteAsync(string policyNumber, string note);

    /// <summary>
    /// Updates an existing policy note
    /// </summary>
    Task<PolicyNote?> UpdateNoteAsync(int id, string note);

    /// <summary>
    /// Deletes a policy note
    /// </summary>
    Task<bool> DeleteNoteAsync(int id);
}
