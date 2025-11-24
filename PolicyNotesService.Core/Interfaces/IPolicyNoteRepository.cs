using PolicyNotesService.Core.Entities;

namespace PolicyNotesService.Core.Interfaces;

/// <summary>
/// Repository interface for PolicyNote operations
/// </summary>
public interface IPolicyNoteRepository
{
    /// <summary>
    /// Retrieves all policy notes
    /// </summary>
    Task<IEnumerable<PolicyNote>> GetAllAsync();

    /// <summary>
    /// Retrieves a policy note by its ID
    /// </summary>
    Task<PolicyNote?> GetByIdAsync(int id);

    /// <summary>
    /// Retrieves all notes for a specific policy number
    /// </summary>
    Task<IEnumerable<PolicyNote>> GetByPolicyNumberAsync(string policyNumber);

    /// <summary>
    /// Adds a new policy note
    /// </summary>
    Task<PolicyNote> AddAsync(PolicyNote note);

    /// <summary>
    /// Updates an existing policy note
    /// </summary>
    Task<PolicyNote?> UpdateAsync(PolicyNote note);

    /// <summary>
    /// Deletes a policy note by ID
    /// </summary>
    Task<bool> DeleteAsync(int id);
}
