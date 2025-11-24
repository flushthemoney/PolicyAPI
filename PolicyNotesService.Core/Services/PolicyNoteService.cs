using PolicyNotesService.Core.Entities;
using PolicyNotesService.Core.Interfaces;

namespace PolicyNotesService.Core.Services;

/// <summary>
/// Service implementation for business logic related to policy notes
/// </summary>
public class PolicyNoteService : IPolicyNoteService
{
    private readonly IPolicyNoteRepository _repository;

    public PolicyNoteService(IPolicyNoteRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<PolicyNote>> GetAllNotesAsync()
    {
        return await _repository.GetAllAsync();
    }

    public async Task<PolicyNote?> GetNoteByIdAsync(int id)
    {
        return await _repository.GetByIdAsync(id);
    }

    public async Task<IEnumerable<PolicyNote>> GetNotesByPolicyNumberAsync(string policyNumber)
    {
        if (string.IsNullOrWhiteSpace(policyNumber))
        {
            throw new ArgumentException("Policy number cannot be empty", nameof(policyNumber));
        }

        return await _repository.GetByPolicyNumberAsync(policyNumber);
    }

    public async Task<PolicyNote> CreateNoteAsync(string policyNumber, string note)
    {
        if (string.IsNullOrWhiteSpace(policyNumber))
        {
            throw new ArgumentException("Policy number cannot be empty", nameof(policyNumber));
        }

        if (string.IsNullOrWhiteSpace(note))
        {
            throw new ArgumentException("Note cannot be empty", nameof(note));
        }

        var policyNote = new PolicyNote
        {
            PolicyNumber = policyNumber,
            Note = note
        };

        return await _repository.AddAsync(policyNote);
    }

    public async Task<PolicyNote?> UpdateNoteAsync(int id, string note)
    {
        if (string.IsNullOrWhiteSpace(note))
        {
            throw new ArgumentException("Note cannot be empty", nameof(note));
        }

        var existingNote = await _repository.GetByIdAsync(id);
        if (existingNote == null)
        {
            return null;
        }

        existingNote.Note = note;
        return await _repository.UpdateAsync(existingNote);
    }

    public async Task<bool> DeleteNoteAsync(int id)
    {
        return await _repository.DeleteAsync(id);
    }
}
