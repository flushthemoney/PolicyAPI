using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using PolicyNotesService.API.DTOs;
using PolicyNotesService.Infrastructure.Data;

namespace PolicyNotesService.IntegrationTests;

/// <summary>
/// Integration tests for Policy Notes API endpoints
/// </summary>
public class PolicyNotesApiTests
{
    private WebApplicationFactory<Program> CreateFactory(string dbName)
    {
        return new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services =>
                {
                    // Remove the existing DbContext registration
                    var descriptor = services.SingleOrDefault(
                        d => d.ServiceType == typeof(DbContextOptions<PolicyNotesDbContext>));
                    
                    if (descriptor != null)
                    {
                        services.Remove(descriptor);
                    }
                    
                    // Add a new DbContext with a consistent in-memory database for this test
                    services.AddDbContext<PolicyNotesDbContext>(options =>
                    {
                        options.UseInMemoryDatabase(dbName);
                    });
                });
            });
    }

    [Fact]
    public async Task GetNotes_ShouldReturn200OK()
    {
        // Arrange
        using var factory = CreateFactory($"TestDb_{Guid.NewGuid()}");
        using var client = factory.CreateClient();

        // Act
        var response = await client.GetAsync("/notes");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var notes = await response.Content.ReadFromJsonAsync<List<PolicyNoteDto>>();
        Assert.NotNull(notes);
    }

    [Fact]
    public async Task PostNotes_ShouldReturn201Created()
    {
        // Arrange
        var dbName = $"TestDb_{Guid.NewGuid()}";
        using var factory = CreateFactory(dbName);
        using var client = factory.CreateClient();
        
        var createDto = new CreatePolicyNoteDto
        {
            PolicyNumber = "POL12345",
            Note = "This is a test note"
        };

        // Act
        var response = await client.PostAsJsonAsync("/notes", createDto);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var createdNote = await response.Content.ReadFromJsonAsync<PolicyNoteDto>();
        Assert.NotNull(createdNote);
        Assert.Equal("POL12345", createdNote.PolicyNumber);
        Assert.Equal("This is a test note", createdNote.Note);
        Assert.True(createdNote.Id > 0);
        
        // Verify Location header
        Assert.NotNull(response.Headers.Location);
        Assert.Contains($"/notes/{createdNote.Id}", response.Headers.Location.ToString());
    }

    [Fact]
    public async Task GetNotesById_WhenExists_ShouldReturn200OK()
    {
        // Arrange
        var dbName = $"TestDb_{Guid.NewGuid()}";
        using var factory = CreateFactory(dbName);
        using var client = factory.CreateClient();
        
        var createDto = new CreatePolicyNoteDto
        {
            PolicyNumber = "POL99999",
            Note = "Note for retrieval test"
        };
        var createResponse = await client.PostAsJsonAsync("/notes", createDto);
        var createdNote = await createResponse.Content.ReadFromJsonAsync<PolicyNoteDto>();
        Assert.NotNull(createdNote);

        // Act
        var response = await client.GetAsync($"/notes/{createdNote.Id}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var retrievedNote = await response.Content.ReadFromJsonAsync<PolicyNoteDto>();
        Assert.NotNull(retrievedNote);
        Assert.Equal(createdNote.Id, retrievedNote.Id);
        Assert.Equal("POL99999", retrievedNote.PolicyNumber);
        Assert.Equal("Note for retrieval test", retrievedNote.Note);
    }

    [Fact]
    public async Task GetNotesById_WhenNotExists_ShouldReturn404NotFound()
    {
        // Arrange
        var dbName = $"TestDb_{Guid.NewGuid()}";
        using var factory = CreateFactory(dbName);
        using var client = factory.CreateClient();
        
        // Act
        var response = await client.GetAsync("/notes/99999");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task PostNotes_WithEmptyPolicyNumber_ShouldReturn400BadRequest()
    {
        // Arrange
        var dbName = $"TestDb_{Guid.NewGuid()}";
        using var factory = CreateFactory(dbName);
        using var client = factory.CreateClient();
        
        var createDto = new CreatePolicyNoteDto
        {
            PolicyNumber = "",
            Note = "This is a test note"
        };

        // Act
        var response = await client.PostAsJsonAsync("/notes", createDto);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task PostNotes_WithEmptyNote_ShouldReturn400BadRequest()
    {
        // Arrange
        var dbName = $"TestDb_{Guid.NewGuid()}";
        using var factory = CreateFactory(dbName);
        using var client = factory.CreateClient();
        
        var createDto = new CreatePolicyNoteDto
        {
            PolicyNumber = "POL12345",
            Note = ""
        };

        // Act
        var response = await client.PostAsJsonAsync("/notes", createDto);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task PutNotes_WhenExists_ShouldReturn200OK()
    {
        // Arrange
        var dbName = $"TestDb_{Guid.NewGuid()}";
        using var factory = CreateFactory(dbName);
        using var client = factory.CreateClient();
        
        var createDto = new CreatePolicyNoteDto
        {
            PolicyNumber = "POL55555",
            Note = "Original note"
        };
        var createResponse = await client.PostAsJsonAsync("/notes", createDto);
        var createdNote = await createResponse.Content.ReadFromJsonAsync<PolicyNoteDto>();
        Assert.NotNull(createdNote);

        var updateDto = new UpdatePolicyNoteDto
        {
            Note = "Updated note"
        };

        // Act
        var response = await client.PutAsJsonAsync($"/notes/{createdNote.Id}", updateDto);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var updatedNote = await response.Content.ReadFromJsonAsync<PolicyNoteDto>();
        Assert.NotNull(updatedNote);
        Assert.Equal("Updated note", updatedNote.Note);
        Assert.NotNull(updatedNote.UpdatedAt);
    }

    [Fact]
    public async Task PutNotes_WhenNotExists_ShouldReturn404NotFound()
    {
        // Arrange
        var dbName = $"TestDb_{Guid.NewGuid()}";
        using var factory = CreateFactory(dbName);
        using var client = factory.CreateClient();
        
        var updateDto = new UpdatePolicyNoteDto
        {
            Note = "Updated note"
        };

        // Act
        var response = await client.PutAsJsonAsync("/notes/99999", updateDto);

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task DeleteNotes_WhenExists_ShouldReturn204NoContent()
    {
        // Arrange
        var dbName = $"TestDb_{Guid.NewGuid()}";
        using var factory = CreateFactory(dbName);
        using var client = factory.CreateClient();
        
        var createDto = new CreatePolicyNoteDto
        {
            PolicyNumber = "POL77777",
            Note = "Note to be deleted"
        };
        var createResponse = await client.PostAsJsonAsync("/notes", createDto);
        var createdNote = await createResponse.Content.ReadFromJsonAsync<PolicyNoteDto>();
        Assert.NotNull(createdNote);

        // Act
        var response = await client.DeleteAsync($"/notes/{createdNote.Id}");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        // Verify the note is actually deleted
        var getResponse = await client.GetAsync($"/notes/{createdNote.Id}");
        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
    }

    [Fact]
    public async Task DeleteNotes_WhenNotExists_ShouldReturn404NotFound()
    {
        // Arrange
        var dbName = $"TestDb_{Guid.NewGuid()}";
        using var factory = CreateFactory(dbName);
        using var client = factory.CreateClient();
        
        // Act
        var response = await client.DeleteAsync("/notes/99999");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task GetNotesByPolicyNumber_ShouldReturnNotesForPolicy()
    {
        // Arrange
        var dbName = $"TestDb_{Guid.NewGuid()}";
        using var factory = CreateFactory(dbName);
        using var client = factory.CreateClient();
        
        var policyNumber = "POL88888";
        var createDto1 = new CreatePolicyNoteDto
        {
            PolicyNumber = policyNumber,
            Note = "First note"
        };
        var createDto2 = new CreatePolicyNoteDto
        {
            PolicyNumber = policyNumber,
            Note = "Second note"
        };

        await client.PostAsJsonAsync("/notes", createDto1);
        await client.PostAsJsonAsync("/notes", createDto2);

        // Act
        var response = await client.GetAsync($"/notes/policy/{policyNumber}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var notes = await response.Content.ReadFromJsonAsync<List<PolicyNoteDto>>();
        Assert.NotNull(notes);
        Assert.True(notes.Count >= 2);
        Assert.All(notes, n => Assert.Equal(policyNumber, n.PolicyNumber));
    }

    [Fact]
    public async Task EndToEndScenario_CreateReadUpdateDelete()
    {
        // Arrange
        var dbName = $"TestDb_{Guid.NewGuid()}";
        using var factory = CreateFactory(dbName);
        using var client = factory.CreateClient();
        
        // 1. Create a note
        var createDto = new CreatePolicyNoteDto
        {
            PolicyNumber = "POL11111",
            Note = "Initial note"
        };
        var createResponse = await client.PostAsJsonAsync("/notes", createDto);
        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
        var createdNote = await createResponse.Content.ReadFromJsonAsync<PolicyNoteDto>();
        Assert.NotNull(createdNote);

        // 2. Read the note
        var getResponse = await client.GetAsync($"/notes/{createdNote.Id}");
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
        var retrievedNote = await getResponse.Content.ReadFromJsonAsync<PolicyNoteDto>();
        Assert.NotNull(retrievedNote);
        Assert.Equal("Initial note", retrievedNote.Note);

        // 3. Update the note
        var updateDto = new UpdatePolicyNoteDto { Note = "Modified note" };
        var updateResponse = await client.PutAsJsonAsync($"/notes/{createdNote.Id}", updateDto);
        Assert.Equal(HttpStatusCode.OK, updateResponse.StatusCode);
        var updatedNote = await updateResponse.Content.ReadFromJsonAsync<PolicyNoteDto>();
        Assert.NotNull(updatedNote);
        Assert.Equal("Modified note", updatedNote.Note);

        // 4. Delete the note
        var deleteResponse = await client.DeleteAsync($"/notes/{createdNote.Id}");
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

        // 5. Verify deletion
        var verifyResponse = await client.GetAsync($"/notes/{createdNote.Id}");
        Assert.Equal(HttpStatusCode.NotFound, verifyResponse.StatusCode);
    }
}
