using Microsoft.EntityFrameworkCore;
using GraphQL.Infrastructure.Data;
using GraphQL.Core.Entities;

namespace GraphQL.Tests.Helpers;

public static class TestHelper
{
    public static ApplicationDbContext CreateInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        return new ApplicationDbContext(options);
    }

    public static User CreateTestUser(int id = 1, string email = "test@example.com")
    {
        return new User
        {
            Id = id,
            FirstName = "Test",
            LastName = "User",
            Email = email,
            CreatedAt = DateTime.UtcNow
        };
    }

    public static Post CreateTestPost(int id = 1, int authorId = 1)
    {
        return new Post
        {
            Id = id,
            Title = "Test Post",
            Content = "This is a test post content",
            AuthorId = authorId,
            IsPublished = true,
            CreatedAt = DateTime.UtcNow
        };
    }

    public static Comment CreateTestComment(int id = 1, int postId = 1, int authorId = 1)
    {
        return new Comment
        {
            Id = id,
            Content = "Test comment",
            PostId = postId,
            AuthorId = authorId,
            CreatedAt = DateTime.UtcNow
        };
    }
}

