using Xunit;
using FluentAssertions;
using GraphQL.Infrastructure.Repositories;
using GraphQL.Infrastructure.Data;
using GraphQL.Core.Common;
using GraphQL.Tests.Helpers;
using GraphQL.Core.Entities;

namespace GraphQL.Tests.Unit.Repositories;

public class PostRepositoryTests
{
    [Fact]
    public async Task GetByIdAsync_ShouldReturnPost_WhenPostExists()
    {
        // Arrange
        using var context = TestHelper.CreateInMemoryDbContext();
        var repository = new PostRepository(context);
        var user = TestHelper.CreateTestUser();
        context.Users.Add(user);
        await context.SaveChangesAsync();

        var post = TestHelper.CreateTestPost(authorId: user.Id);
        context.Posts.Add(post);
        await context.SaveChangesAsync();

        // Act
        var result = await repository.GetByIdAsync(post.Id);

        // Assert
        result.Should().NotBeNull();
        result!.Id.Should().Be(post.Id);
        result.Title.Should().Be(post.Title);
    }

    [Fact]
    public async Task GetPagedAsync_ShouldFilterBySearchTerm()
    {
        // Arrange
        using var context = TestHelper.CreateInMemoryDbContext();
        var repository = new PostRepository(context);
        var user = TestHelper.CreateTestUser();
        context.Users.Add(user);
        await context.SaveChangesAsync();

        context.Posts.Add(new Post
        {
            Title = "GraphQL Tutorial",
            Content = "Learn GraphQL",
            AuthorId = user.Id,
            CreatedAt = DateTime.UtcNow
        });
        context.Posts.Add(new Post
        {
            Title = "REST API Guide",
            Content = "Learn REST",
            AuthorId = user.Id,
            CreatedAt = DateTime.UtcNow
        });
        await context.SaveChangesAsync();

        var paging = new PagingParameters { PageNumber = 1, PageSize = 10 };
        var filtering = new FilteringParameters { SearchTerm = "GraphQL" };

        // Act
        var result = await repository.GetPagedAsync(paging, null, filtering);

        // Assert
        result.Items.Should().HaveCount(1);
        result.Items.First().Title.Should().Contain("GraphQL");
    }

    [Fact]
    public async Task GetPagedAsync_ShouldFilterByIsPublished()
    {
        // Arrange
        using var context = TestHelper.CreateInMemoryDbContext();
        var repository = new PostRepository(context);
        var user = TestHelper.CreateTestUser();
        context.Users.Add(user);
        await context.SaveChangesAsync();

        context.Posts.Add(new Post
        {
            Title = "Published Post",
            Content = "Content",
            AuthorId = user.Id,
            IsPublished = true,
            CreatedAt = DateTime.UtcNow
        });
        context.Posts.Add(new Post
        {
            Title = "Draft Post",
            Content = "Content",
            AuthorId = user.Id,
            IsPublished = false,
            CreatedAt = DateTime.UtcNow
        });
        await context.SaveChangesAsync();

        var paging = new PagingParameters { PageNumber = 1, PageSize = 10 };
        var filtering = new FilteringParameters { IsPublished = true };

        // Act
        var result = await repository.GetPagedAsync(paging, null, filtering);

        // Assert
        result.Items.Should().HaveCount(1);
        result.Items.First().IsPublished.Should().BeTrue();
    }
}

