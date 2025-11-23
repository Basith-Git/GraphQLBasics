# Testing Guide for GraphQL APIs

## Overview

This guide covers comprehensive testing strategies for GraphQL APIs, from unit tests to integration tests and automation.

## Table of Contents

1. [Testing Philosophy](#testing-philosophy)
2. [Unit Testing](#unit-testing)
3. [Integration Testing](#integration-testing)
4. [GraphQL-Specific Testing](#graphql-specific-testing)
5. [Test Automation](#test-automation)
6. [Best Practices](#best-practices)

## Testing Philosophy

### Test Pyramid

```
        /\
       /  \      E2E Tests (Few)
      /____\
     /      \    Integration Tests (Some)
    /________\
   /          \  Unit Tests (Many)
  /____________\
```

### Testing Layers

1. **Unit Tests**: Test individual components in isolation
2. **Integration Tests**: Test components working together
3. **E2E Tests**: Test complete user scenarios

## Unit Testing

### Repository Tests

**Purpose**: Test data access layer

```csharp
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
    }
}
```

**Key Points:**
- Use in-memory database
- Test each method independently
- Verify expected behavior

### Resolver Tests

**Purpose**: Test GraphQL resolvers

```csharp
[Fact]
public async Task GetUser_ShouldReturnUser()
{
    // Arrange
    var mockRepository = new Mock<IUserRepository>();
    var user = TestHelper.CreateTestUser();
    mockRepository.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
        .ReturnsAsync(user);

    var resolver = new UserQueries();

    // Act
    var result = await resolver.GetUserAsync(1, mockRepository.Object, CancellationToken.None);

    // Assert
    result.Should().NotBeNull();
    result!.Id.Should().Be(1);
}
```

**Key Points:**
- Mock dependencies
- Test resolver logic
- Verify data transformation

### Validation Tests

**Purpose**: Test input validation

```csharp
[Fact]
public void CreateUserInput_ShouldFail_WhenEmailIsInvalid()
{
    // Arrange
    var validator = new CreateUserInputValidator();
    var input = new CreateUserInput("John", "Doe", "invalid-email");

    // Act
    var result = validator.Validate(input);

    // Assert
    result.IsValid.Should().BeFalse();
    result.Errors.Should().Contain(e => e.PropertyName == "Email");
}
```

## Integration Testing

### GraphQL Query Tests

**Purpose**: Test complete GraphQL queries

```csharp
public class GraphQLQueriesTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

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
        json.RootElement.GetProperty("data")
            .GetProperty("user")
            .GetProperty("id")
            .GetInt32()
            .Should().Be(1);
    }
}
```

**Key Points:**
- Use WebApplicationFactory
- Test actual HTTP requests
- Verify JSON responses

### Mutation Tests

**Purpose**: Test GraphQL mutations

```csharp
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
```

### Error Handling Tests

**Purpose**: Test error scenarios

```csharp
[Fact]
public async Task Query_GetUser_ShouldReturnError_WhenUserNotFound()
{
    // Arrange
    var query = new
    {
        query = @"
            query {
                user(id: 999) {
                    id
                }
            }"
    };

    // Act
    var response = await _client.PostAsJsonAsync("/graphql", query);
    var content = await response.Content.ReadAsStringAsync();
    var json = JsonDocument.Parse(content);

    // Assert
    json.RootElement.TryGetProperty("errors", out var errors).Should().BeTrue();
}
```

## GraphQL-Specific Testing

### Testing Nested Queries

```csharp
[Fact]
public async Task Query_GetPostWithAuthor_ShouldReturnNestedData()
{
    var query = new
    {
        query = @"
            query {
                post(id: 1) {
                    id
                    title
                    author {
                        id
                        firstName
                        lastName
                    }
                }
            }"
    };

    var response = await _client.PostAsJsonAsync("/graphql", query);
    var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());

    var post = json.RootElement.GetProperty("data").GetProperty("post");
    post.GetProperty("author").GetProperty("firstName").GetString().Should().NotBeNull();
}
```

### Testing Pagination

```csharp
[Fact]
public async Task Query_GetPosts_ShouldReturnPagedResults()
{
    var query = new
    {
        query = @"
            query {
                posts(pageNumber: 1, pageSize: 10) {
                    items {
                        id
                        title
                    }
                    totalCount
                    pageNumber
                    pageSize
                    totalPages
                }
            }"
    };

    var response = await _client.PostAsJsonAsync("/graphql", query);
    var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());

    var posts = json.RootElement.GetProperty("data").GetProperty("posts");
    posts.GetProperty("totalCount").GetInt32().Should().BeGreaterThan(0);
    posts.GetProperty("items").GetArrayLength().Should().BeLessOrEqualTo(10);
}
```

### Testing Filtering

```csharp
[Fact]
public async Task Query_GetPosts_ShouldFilterBySearchTerm()
{
    var query = new
    {
        query = @"
            query {
                posts(
                    pageNumber: 1
                    pageSize: 10
                    searchTerm: ""GraphQL""
                ) {
                    items {
                        id
                        title
                    }
                }
            }"
    };

    var response = await _client.PostAsJsonAsync("/graphql", query);
    var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());

    var items = json.RootElement
        .GetProperty("data")
        .GetProperty("posts")
        .GetProperty("items")
        .EnumerateArray();

    items.All(item => 
        item.GetProperty("title").GetString()!.Contains("GraphQL", StringComparison.OrdinalIgnoreCase)
    ).Should().BeTrue();
}
```

## Test Automation

### CI/CD Pipeline

**GitHub Actions Example:**

```yaml
name: CI/CD Pipeline

on:
  push:
    branches: [ main, develop ]
  pull_request:
    branches: [ main, develop ]

jobs:
  test:
    runs-on: ubuntu-latest
    steps:
    - uses: actions/checkout@v3
    - name: Setup .NET
      uses: actions/setup-dotnet@v3
      with:
        dotnet-version: '8.0.x'
    - name: Restore dependencies
      run: dotnet restore
    - name: Build
      run: dotnet build --no-restore
    - name: Run tests
      run: dotnet test --no-build --verbosity normal
```

### Test Coverage

**Generate Coverage Report:**

```bash
dotnet test --collect:"XPlat Code Coverage"
```

**View Coverage:**
- Use tools like Codecov
- Aim for >80% coverage
- Focus on critical paths

### Test Categories

```csharp
[Trait("Category", "Unit")]
public class UserRepositoryTests { }

[Trait("Category", "Integration")]
public class GraphQLQueriesTests { }

// Run specific category
dotnet test --filter "Category=Unit"
```

## Best Practices

### 1. Test Naming Convention

```csharp
[Fact]
public async Task MethodName_Scenario_ExpectedBehavior()
{
    // Example: GetByIdAsync_WhenUserExists_ShouldReturnUser
}
```

### 2. Arrange-Act-Assert Pattern

```csharp
[Fact]
public async Task TestExample()
{
    // Arrange - Set up test data
    var user = TestHelper.CreateTestUser();
    
    // Act - Execute the code
    var result = await repository.GetByIdAsync(user.Id);
    
    // Assert - Verify results
    result.Should().NotBeNull();
}
```

### 3. Use Test Helpers

```csharp
public static class TestHelper
{
    public static User CreateTestUser(int id = 1)
    {
        return new User
        {
            Id = id,
            FirstName = "Test",
            LastName = "User",
            Email = "test@example.com"
        };
    }
}
```

### 4. Clean Up Resources

```csharp
public class TestClass : IDisposable
{
    private readonly ApplicationDbContext _context;

    public void Dispose()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }
}
```

### 5. Test Data Isolation

- Use in-memory database
- Create fresh context per test
- Clean up after each test

### 6. Test Error Scenarios

```csharp
[Fact]
public async Task GetByIdAsync_ShouldReturnNull_WhenUserDoesNotExist()
{
    // Test error cases too!
}
```

### 7. Performance Testing

```csharp
[Fact]
public async Task GetPosts_ShouldCompleteWithinTimeLimit()
{
    var stopwatch = Stopwatch.StartNew();
    await repository.GetPagedAsync(new PagingParameters());
    stopwatch.Stop();
    
    stopwatch.ElapsedMilliseconds.Should().BeLessThan(1000);
}
```

## Testing Checklist

- [ ] Unit tests for repositories
- [ ] Unit tests for resolvers
- [ ] Integration tests for queries
- [ ] Integration tests for mutations
- [ ] Error scenario tests
- [ ] Validation tests
- [ ] Performance tests
- [ ] CI/CD pipeline configured
- [ ] Code coverage >80%
- [ ] Tests run automatically on PR

## Common Testing Patterns

### Pattern 1: Repository Test

```csharp
[Fact]
public async Task Method_Scenario_ExpectedResult()
{
    // Arrange
    using var context = TestHelper.CreateInMemoryDbContext();
    var repository = new Repository(context);
    
    // Act
    var result = await repository.Method();
    
    // Assert
    result.Should().NotBeNull();
}
```

### Pattern 2: GraphQL Query Test

```csharp
[Fact]
public async Task Query_Operation_ShouldReturnData()
{
    var query = new { query = "query { ... }" };
    var response = await _client.PostAsJsonAsync("/graphql", query);
    // Assert
}
```

### Pattern 3: Mutation Test

```csharp
[Fact]
public async Task Mutation_Operation_ShouldModifyData()
{
    var mutation = new { query = "mutation { ... }" };
    var response = await _client.PostAsJsonAsync("/graphql", mutation);
    // Assert
}
```

---

**Remember: Good tests are fast, isolated, repeatable, and maintainable!**

