using System.Net.Http.Json;
using FluentAssertions;
using Xunit;

public class StudentsTests : IClassFixture<CustomWebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public StudentsTests(CustomWebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GET_Students_Should_Return_Data()
    {
        var response = await _client.GetAsync("/api/students");

        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<object>();

        result.Should().NotBeNull();
    }
}