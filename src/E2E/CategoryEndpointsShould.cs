using FluentAssertions;
namespace E2E;

public class CategoryEndpointsShould:IClassFixture<CategoryApiApplicationFactory>
{
    private readonly CategoryApiApplicationFactory _factory;

    public CategoryEndpointsShould(CategoryApiApplicationFactory factory)
    {
        _factory = factory; 
    }
    
    [Fact]
    public async Task ReturnListOfCategory()
    {
        using var httpClient = _factory.CreateClient();
        using var response = await httpClient.GetAsync("categories");
        response.Invoking(r => r.EnsureSuccessStatusCode()).Should().NotThrow();
        var result = await response.Content.ReadAsStringAsync();
        result.Should().Be("[]");
    }
}