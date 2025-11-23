using Xunit;
using FluentAssertions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using GraphQL.Infrastructure.Data;
using GraphQL.Tests.Helpers;
using System.Net.Http.Json;
using System.Text.Json;

namespace GraphQL.Tests.Integration;

public class GraphQLQueriesTests : IClassFixture<WebApplicationFactory<Program>>, IDisposable
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private readonly ApplicationDbContext _context;

    public GraphQLQueriesTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureServices(services =>
            {
                var descriptor = services.SingleOrDefault(
                    d => d.ServiceType == typeof(DbContextOptions<ApplicationDbContext>));

                if (descriptor != null)
                {
                    services.Remove(descriptor);
                }

                services.AddDbContext<ApplicationDbContext>(options =>
                {
                    options.UseInMemoryDatabase("TestDb");
                });
            });
        });

        _client = _factory.CreateClient();
        _context = _factory.Services.CreateScope().ServiceProvider.GetRequiredService<ApplicationDbContext>();
        SeedTestData();
    }

    private void SeedTestData()
    {
        var user = TestHelper.CreateTestUser(id:1000);
        _context.Users.Add(user);
        _context.SaveChanges();

        var post = TestHelper.CreateTestPost(id:user.Id+1,authorId: user.Id);
        _context.Posts.Add(post);
        _context.SaveChanges();
    }

    [Fact]
    public async Task Query_GetUser_ShouldReturnUser()
    {
        // Arrange
        var query = new
        {
            query = @"
                query {
                    user(id: 1) {
                        id
                        firstName
                        lastName
                        email
                    }
                }"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/graphql", query);
        var content = await response.Content.ReadAsStringAsync();
        var json = JsonDocument.Parse(content);

        // Assert
        response.EnsureSuccessStatusCode();
        json.RootElement.GetProperty("data").GetProperty("user").GetProperty("id").GetInt32().Should().Be(1);
    }

    [Fact]
    public async Task Query_GetUsers_ShouldReturnPagedResults()
    {
        // Arrange
        var query = new
        {
            query = @"
                query {
                    users(pageNumber: 1, pageSize: 10) {
                        items {
                            id
                            firstName
                        }
                        totalCount
                        pageNumber
                        pageSize
                    }
                }"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/graphql", query);
        var content = await response.Content.ReadAsStringAsync();
        var json = JsonDocument.Parse(content);

        // Assert
        response.EnsureSuccessStatusCode();
        var data = json.RootElement.GetProperty("data").GetProperty("users");
        data.GetProperty("totalCount").GetInt32().Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task Mutation_CreateUser_ShouldCreateUser()
    {
        // Arrange
        var mutation = new
        {
            query = @"
                mutation {
                    createUser(input: {
                        firstName: ""New""
                        lastName: ""User""
                        email: ""newuser@example.com""
                    }) {
                        id
                        firstName
                        lastName
                        email
                    }
                }"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/graphql", mutation);
        var content = await response.Content.ReadAsStringAsync();
        var json = JsonDocument.Parse(content);

        // Assert
        response.EnsureSuccessStatusCode();
        var user = json.RootElement.GetProperty("data").GetProperty("createUser");
        user.GetProperty("firstName").GetString().Should().Be("New");
        user.GetProperty("email").GetString().Should().Be("newuser@example.com");
    }

    public void Dispose()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
        _client.Dispose();
    }
}

// Required for WebApplicationFactory - Program class is in GraphQL.Api project

