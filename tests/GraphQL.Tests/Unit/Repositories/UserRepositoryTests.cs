using Xunit;
using FluentAssertions;
using GraphQL.Infrastructure.Repositories;
using GraphQL.Infrastructure.Data;
using GraphQL.Core.Common;
using GraphQL.Tests.Helpers;

namespace GraphQL.Tests.Unit.Repositories;

public class UserRepositoryTests
{
    [Fact]
    public async Task GetByIdAsync_ShouldReturnUser_WhenUserExists()
    {
        // Arrange
        using var context = TestHelper.CreateInMemoryDbContext();
        var repository = new UserRepository(context);
        var user = TestHelper.CreateTestUser();
        context.Users.Add(user);
        await context.SaveChangesAsync();

        // Act
        var result = await repository.GetByIdAsync(user.Id);

        // Assert
        result.Should().NotBeNull();
        result!.Id.Should().Be(user.Id);
        result.Email.Should().Be(user.Email);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnNull_WhenUserDoesNotExist()
    {
        // Arrange
        using var context = TestHelper.CreateInMemoryDbContext();
        var repository = new UserRepository(context);

        // Act
        var result = await repository.GetByIdAsync(999);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task CreateAsync_ShouldCreateUser()
    {
        // Arrange
        using var context = TestHelper.CreateInMemoryDbContext();
        var repository = new UserRepository(context);
        var user = TestHelper.CreateTestUser();
        user.Id = 0; // Let EF assign the ID

        // Act
        var result = await repository.CreateAsync(user);

        // Assert
        result.Id.Should().BeGreaterThan(0);
        result.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        
        var savedUser = await context.Users.FindAsync(result.Id);
        savedUser.Should().NotBeNull();
    }

    [Fact]
    public async Task GetPagedAsync_ShouldReturnPagedResults()
    {
        // Arrange
        using var context = TestHelper.CreateInMemoryDbContext();
        var repository = new UserRepository(context);
        
        for (int i = 1; i <= 15; i++)
        {
            context.Users.Add(TestHelper.CreateTestUser(i, $"user{i}@example.com"));
        }
        await context.SaveChangesAsync();

        var paging = new PagingParameters { PageNumber = 2, PageSize = 5 };

        // Act
        var result = await repository.GetPagedAsync(paging);

        // Assert
        result.Items.Should().HaveCount(5);
        result.TotalCount.Should().Be(15);
        result.PageNumber.Should().Be(2);
        result.PageSize.Should().Be(5);
        result.TotalPages.Should().Be(3);
        result.HasNextPage.Should().BeTrue();
        result.HasPreviousPage.Should().BeTrue();
    }
}

