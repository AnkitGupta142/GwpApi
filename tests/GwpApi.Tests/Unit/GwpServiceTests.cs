using FluentAssertions;
using GwpApi.Models;
using GwpApi.Repositories;
using GwpApi.Services;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Moq;
using NUnit.Framework;

namespace GwpApi.Tests.Unit;

[TestFixture]
public class GwpServiceTests
{
    private Mock<IGwpRepository> _mockRepository;
    private Mock<ILogger<GwpService>> _mockLogger;
    private IMemoryCache _memoryCache;
    private GwpService _service;

    [SetUp]
    public void Setup()
    {
        _mockRepository = new Mock<IGwpRepository>();
        _mockLogger = new Mock<ILogger<GwpService>>();
        _memoryCache = new MemoryCache(new MemoryCacheOptions());
        _service = new GwpService(_mockRepository.Object, _memoryCache, _mockLogger.Object);
    }

    [TearDown]
    public void TearDown()
    {
        _memoryCache?.Dispose();
    }

    [Test]
    public async Task CalculateAverageGwpAsync_WithValidData_ReturnsCorrectAverages()
    {
        // Arrange
        var request = new GwpRequest
        {
            Country = "ae",
            Lob = new List<string> { "property", "transport" }
        };

        var mockRecords = new List<GwpRecord>
        {
            new() { Country = "ae", Lob = "property", Year = 2008, Gwp = 100m },
            new() { Country = "ae", Lob = "property", Year = 2009, Gwp = 200m },
            new() { Country = "ae", Lob = "transport", Year = 2008, Gwp = 300m },
            new() { Country = "ae", Lob = "transport", Year = 2009, Gwp = 400m }
        };

        _mockRepository
            .Setup(r => r.GetGwpRecordsAsync(
                It.IsAny<string>(),
                It.IsAny<IEnumerable<string>>()))
            .ReturnsAsync(mockRecords);

        // Act
        var result = await _service.CalculateAverageGwpAsync(request);

        // Assert
        result.Should().NotBeNull();
        result.Should().HaveCount(2);
        result["property"].Should().Be(150m); 
        result["transport"].Should().Be(350m); 
    }

    [Test]
    public async Task CalculateAverageGwpAsync_WithNoData_ThrowsInvalidOperationException()
    {
        // Arrange
        var request = new GwpRequest
        {
            Country = "xx",
            Lob = new List<string> { "nonexistent" }
        };

        _mockRepository
            .Setup(r => r.GetGwpRecordsAsync(
                It.IsAny<string>(),
                It.IsAny<IEnumerable<string>>()))
            .ReturnsAsync(new List<GwpRecord>());

        // Act & Assert
        var exception = Assert.ThrowsAsync<InvalidOperationException>(
            async () => await _service.CalculateAverageGwpAsync(request));
    }


    [Test]
    public void CalculateAverageGwpAsync_WithNullRequest_ThrowsArgumentNullException()
    {
        // Act & Assert
        Assert.ThrowsAsync<ArgumentNullException>(
            async () => await _service.CalculateAverageGwpAsync(null!));
    }

  
}
