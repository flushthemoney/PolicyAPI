using Microsoft.EntityFrameworkCore;
using PolicyNotesService.API.DTOs;
using PolicyNotesService.Core.Interfaces;
using PolicyNotesService.Core.Services;
using PolicyNotesService.Infrastructure.Data;
using PolicyNotesService.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddOpenApi();

// Configure EF Core with InMemory Database
builder.Services.AddDbContext<PolicyNotesDbContext>(options =>
    options.UseInMemoryDatabase("PolicyNotesDb"));

// Register repository and service
builder.Services.AddScoped<IPolicyNoteRepository, PolicyNoteRepository>();
builder.Services.AddScoped<IPolicyNoteService, PolicyNoteService>();

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// API Endpoints

// GET /notes - Get all notes
app.MapGet("/notes", async (IPolicyNoteService service) =>
{
    var notes = await service.GetAllNotesAsync();
    var noteDtos = notes.Select(n => new PolicyNoteDto
    {
        Id = n.Id,
        PolicyNumber = n.PolicyNumber,
        Note = n.Note,
        CreatedAt = n.CreatedAt,
        UpdatedAt = n.UpdatedAt
    });
    return Results.Ok(noteDtos);
})
.WithName("GetAllNotes")
.WithTags("Policy Notes")
.Produces<IEnumerable<PolicyNoteDto>>(StatusCodes.Status200OK);

// GET /notes/{id} - Get note by ID
app.MapGet("/notes/{id:int}", async (int id, IPolicyNoteService service) =>
{
    var note = await service.GetNoteByIdAsync(id);
    if (note == null)
    {
        return Results.NotFound(new { message = $"Note with ID {id} not found" });
    }

    var noteDto = new PolicyNoteDto
    {
        Id = note.Id,
        PolicyNumber = note.PolicyNumber,
        Note = note.Note,
        CreatedAt = note.CreatedAt,
        UpdatedAt = note.UpdatedAt
    };
    return Results.Ok(noteDto);
})
.WithName("GetNoteById")
.WithTags("Policy Notes")
.Produces<PolicyNoteDto>(StatusCodes.Status200OK)
.Produces(StatusCodes.Status404NotFound);

// GET /notes/policy/{policyNumber} - Get notes by policy number
app.MapGet("/notes/policy/{policyNumber}", async (string policyNumber, IPolicyNoteService service) =>
{
    var notes = await service.GetNotesByPolicyNumberAsync(policyNumber);
    var noteDtos = notes.Select(n => new PolicyNoteDto
    {
        Id = n.Id,
        PolicyNumber = n.PolicyNumber,
        Note = n.Note,
        CreatedAt = n.CreatedAt,
        UpdatedAt = n.UpdatedAt
    });
    return Results.Ok(noteDtos);
})
.WithName("GetNotesByPolicyNumber")
.WithTags("Policy Notes")
.Produces<IEnumerable<PolicyNoteDto>>(StatusCodes.Status200OK);

// POST /notes - Create a new note
app.MapPost("/notes", async (CreatePolicyNoteDto dto, IPolicyNoteService service) =>
{
    try
    {
        var note = await service.CreateNoteAsync(dto.PolicyNumber, dto.Note);
        var noteDto = new PolicyNoteDto
        {
            Id = note.Id,
            PolicyNumber = note.PolicyNumber,
            Note = note.Note,
            CreatedAt = note.CreatedAt,
            UpdatedAt = note.UpdatedAt
        };
        return Results.Created($"/notes/{note.Id}", noteDto);
    }
    catch (ArgumentException ex)
    {
        return Results.BadRequest(new { message = ex.Message });
    }
})
.WithName("CreateNote")
.WithTags("Policy Notes")
.Produces<PolicyNoteDto>(StatusCodes.Status201Created)
.Produces(StatusCodes.Status400BadRequest);

// PUT /notes/{id} - Update an existing note
app.MapPut("/notes/{id:int}", async (int id, UpdatePolicyNoteDto dto, IPolicyNoteService service) =>
{
    try
    {
        var note = await service.UpdateNoteAsync(id, dto.Note);
        if (note == null)
        {
            return Results.NotFound(new { message = $"Note with ID {id} not found" });
        }

        var noteDto = new PolicyNoteDto
        {
            Id = note.Id,
            PolicyNumber = note.PolicyNumber,
            Note = note.Note,
            CreatedAt = note.CreatedAt,
            UpdatedAt = note.UpdatedAt
        };
        return Results.Ok(noteDto);
    }
    catch (ArgumentException ex)
    {
        return Results.BadRequest(new { message = ex.Message });
    }
})
.WithName("UpdateNote")
.WithTags("Policy Notes")
.Produces<PolicyNoteDto>(StatusCodes.Status200OK)
.Produces(StatusCodes.Status404NotFound)
.Produces(StatusCodes.Status400BadRequest);

// DELETE /notes/{id} - Delete a note
app.MapDelete("/notes/{id:int}", async (int id, IPolicyNoteService service) =>
{
    var result = await service.DeleteNoteAsync(id);
    if (!result)
    {
        return Results.NotFound(new { message = $"Note with ID {id} not found" });
    }
    return Results.NoContent();
})
.WithName("DeleteNote")
.WithTags("Policy Notes")
.Produces(StatusCodes.Status204NoContent)
.Produces(StatusCodes.Status404NotFound);

app.Run();

// Make Program class accessible for integration tests
public partial class Program { }
