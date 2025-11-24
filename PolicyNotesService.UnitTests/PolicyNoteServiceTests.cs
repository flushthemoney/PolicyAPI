using Moq;
using PolicyNotesService.Core.Entities;
using PolicyNotesService.Core.Interfaces;
using PolicyNotesService.Core.Services;

namespace PolicyNotesService.UnitTests;

/// <summary>
/// Unit tests for PolicyNoteService
/// </summary>
public class PolicyNoteServiceTests
{
    private readonly Mock<IPolicyNoteRepository> _mockRepository;
    private readonly PolicyNoteService _service;

    public PolicyNoteServiceTests()
    {
        _mockRepository = new Mock<IPolicyNoteRepository>();
        _service = new PolicyNoteService(_mockRepository.Object);
    }

    [Fact]
    public async Task GetAllNotesAsync_ShouldReturnAllNotes()
    {
        // Arrange
        var expectedNotes = new List<PolicyNote>
        {
            new PolicyNote { Id = 1, PolicyNumber = "POL001", Note = "Test note 1" },
            new PolicyNote { Id = 2, PolicyNumber = "POL002", Note = "Test note 2" }
        };
        _mockRepository.Setup(r => r.GetAllAsync()).ReturnsAsync(expectedNotes);

        // Act
        var result = await _service.GetAllNotesAsync();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Count());
        _mockRepository.Verify(r => r.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task GetNoteByIdAsync_WithValidId_ShouldReturnNote()
    {
        // Arrange
        var expectedNote = new PolicyNote { Id = 1, PolicyNumber = "POL001", Note = "Test note" };
        _mockRepository.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(expectedNote);

        // Act
        var result = await _service.GetNoteByIdAsync(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(1, result.Id);
        Assert.Equal("POL001", result.PolicyNumber);
        Assert.Equal("Test note", result.Note);
        _mockRepository.Verify(r => r.GetByIdAsync(1), Times.Once);
    }

    [Fact]
    public async Task GetNoteByIdAsync_WithInvalidId_ShouldReturnNull()
    {
        // Arrange
        _mockRepository.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((PolicyNote?)null);

        // Act
        var result = await _service.GetNoteByIdAsync(999);

        // Assert
        Assert.Null(result);
        _mockRepository.Verify(r => r.GetByIdAsync(999), Times.Once);
    }

    [Fact]
    public async Task CreateNoteAsync_WithValidData_ShouldCreateNote()
    {
        // Arrange
        var policyNumber = "POL001";
        var noteText = "Test note";
        var createdNote = new PolicyNote 
        { 
            Id = 1, 
            PolicyNumber = policyNumber, 
            Note = noteText,
            CreatedAt = DateTime.UtcNow
        };
        
        _mockRepository.Setup(r => r.AddAsync(It.IsAny<PolicyNote>()))
            .ReturnsAsync(createdNote);

        // Act
        var result = await _service.CreateNoteAsync(policyNumber, noteText);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(policyNumber, result.PolicyNumber);
        Assert.Equal(noteText, result.Note);
        _mockRepository.Verify(r => r.AddAsync(It.IsAny<PolicyNote>()), Times.Once);
    }

    [Fact]
    public async Task CreateNoteAsync_WithEmptyPolicyNumber_ShouldThrowArgumentException()
    {
        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => 
            _service.CreateNoteAsync("", "Test note"));
    }

    [Fact]
    public async Task CreateNoteAsync_WithEmptyNote_ShouldThrowArgumentException()
    {
        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => 
            _service.CreateNoteAsync("POL001", ""));
    }

    [Fact]
    public async Task UpdateNoteAsync_WithValidData_ShouldUpdateNote()
    {
        // Arrange
        var existingNote = new PolicyNote 
        { 
            Id = 1, 
            PolicyNumber = "POL001", 
            Note = "Old note" 
        };
        var updatedNote = new PolicyNote 
        { 
            Id = 1, 
            PolicyNumber = "POL001", 
            Note = "Updated note",
            UpdatedAt = DateTime.UtcNow
        };
        
        _mockRepository.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(existingNote);
        _mockRepository.Setup(r => r.UpdateAsync(It.IsAny<PolicyNote>())).ReturnsAsync(updatedNote);

        // Act
        var result = await _service.UpdateNoteAsync(1, "Updated note");

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Updated note", result.Note);
        _mockRepository.Verify(r => r.GetByIdAsync(1), Times.Once);
        _mockRepository.Verify(r => r.UpdateAsync(It.IsAny<PolicyNote>()), Times.Once);
    }

    [Fact]
    public async Task UpdateNoteAsync_WithInvalidId_ShouldReturnNull()
    {
        // Arrange
        _mockRepository.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((PolicyNote?)null);

        // Act
        var result = await _service.UpdateNoteAsync(999, "Updated note");

        // Assert
        Assert.Null(result);
        _mockRepository.Verify(r => r.GetByIdAsync(999), Times.Once);
        _mockRepository.Verify(r => r.UpdateAsync(It.IsAny<PolicyNote>()), Times.Never);
    }

    [Fact]
    public async Task UpdateNoteAsync_WithEmptyNote_ShouldThrowArgumentException()
    {
        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => 
            _service.UpdateNoteAsync(1, ""));
    }

    [Fact]
    public async Task DeleteNoteAsync_WithValidId_ShouldReturnTrue()
    {
        // Arrange
        _mockRepository.Setup(r => r.DeleteAsync(1)).ReturnsAsync(true);

        // Act
        var result = await _service.DeleteNoteAsync(1);

        // Assert
        Assert.True(result);
        _mockRepository.Verify(r => r.DeleteAsync(1), Times.Once);
    }

    [Fact]
    public async Task DeleteNoteAsync_WithInvalidId_ShouldReturnFalse()
    {
        // Arrange
        _mockRepository.Setup(r => r.DeleteAsync(999)).ReturnsAsync(false);

        // Act
        var result = await _service.DeleteNoteAsync(999);

        // Assert
        Assert.False(result);
        _mockRepository.Verify(r => r.DeleteAsync(999), Times.Once);
    }

    [Fact]
    public async Task GetNotesByPolicyNumberAsync_WithValidPolicyNumber_ShouldReturnNotes()
    {
        // Arrange
        var policyNumber = "POL001";
        var expectedNotes = new List<PolicyNote>
        {
            new PolicyNote { Id = 1, PolicyNumber = policyNumber, Note = "Note 1" },
            new PolicyNote { Id = 2, PolicyNumber = policyNumber, Note = "Note 2" }
        };
        _mockRepository.Setup(r => r.GetByPolicyNumberAsync(policyNumber))
            .ReturnsAsync(expectedNotes);

        // Act
        var result = await _service.GetNotesByPolicyNumberAsync(policyNumber);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Count());
        Assert.All(result, n => Assert.Equal(policyNumber, n.PolicyNumber));
        _mockRepository.Verify(r => r.GetByPolicyNumberAsync(policyNumber), Times.Once);
    }

    [Fact]
    public async Task GetNotesByPolicyNumberAsync_WithEmptyPolicyNumber_ShouldThrowArgumentException()
    {
        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => 
            _service.GetNotesByPolicyNumberAsync(""));
    }
}
