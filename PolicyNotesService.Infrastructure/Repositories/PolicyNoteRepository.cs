using Microsoft.EntityFrameworkCore;
using PolicyNotesService.Core.Entities;
using PolicyNotesService.Core.Interfaces;
using PolicyNotesService.Infrastructure.Data;

namespace PolicyNotesService.Infrastructure.Repositories;

/// <summary>
/// Repository implementation for PolicyNote operations
/// </summary>
public class PolicyNoteRepository : IPolicyNoteRepository
{
    private readonly PolicyNotesDbContext _context;

    public PolicyNoteRepository(PolicyNotesDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<PolicyNote>> GetAllAsync()
    {
        return await _context.PolicyNotes
            .OrderByDescending(n => n.CreatedAt)
            .ToListAsync();
    }

    public async Task<PolicyNote?> GetByIdAsync(int id)
    {
        return await _context.PolicyNotes.FindAsync(id);
    }

    public async Task<IEnumerable<PolicyNote>> GetByPolicyNumberAsync(string policyNumber)
    {
        return await _context.PolicyNotes
            .Where(n => n.PolicyNumber == policyNumber)
            .OrderByDescending(n => n.CreatedAt)
            .ToListAsync();
    }

    public async Task<PolicyNote> AddAsync(PolicyNote note)
    {
        note.CreatedAt = DateTime.UtcNow;
        _context.PolicyNotes.Add(note);
        await _context.SaveChangesAsync();
        return note;
    }

    public async Task<PolicyNote?> UpdateAsync(PolicyNote note)
    {
        var existingNote = await _context.PolicyNotes.FindAsync(note.Id);
        if (existingNote == null)
        {
            return null;
        }

        existingNote.Note = note.Note;
        existingNote.PolicyNumber = note.PolicyNumber;
        existingNote.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return existingNote;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var note = await _context.PolicyNotes.FindAsync(id);
        if (note == null)
        {
            return false;
        }

        _context.PolicyNotes.Remove(note);
        await _context.SaveChangesAsync();
        return true;
    }
}
