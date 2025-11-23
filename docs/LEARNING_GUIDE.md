# GraphQL Learning Guide

## From Beginner to Expert

This guide will take you through all the GraphQL concepts implemented in this project.

## Table of Contents

1. [Introduction to GraphQL](#introduction-to-graphql)
2. [Basic Queries](#basic-queries)
3. [Mutations](#mutations)
4. [Subscriptions](#subscriptions)
5. [Advanced Patterns](#advanced-patterns)
6. [Testing Strategies](#testing-strategies)
7. [Best Practices](#best-practices)

## Introduction to GraphQL

### What is GraphQL?

GraphQL is a query language for APIs and a runtime for executing those queries. Unlike REST, GraphQL allows clients to request exactly the data they need.

### Key Concepts

- **Schema**: Defines the structure of your API
- **Types**: Define the shape of data
- **Queries**: Read operations
- **Mutations**: Write operations
- **Subscriptions**: Real-time updates

## Basic Queries

### Simple Query

```graphql
query {
  user(id: 1) {
    id
    firstName
    lastName
  }
}
```

**What happens:**
1. Client sends query to `/graphql` endpoint
2. GraphQL server parses the query
3. Resolver (`GetUserAsync`) is called
4. Repository fetches data from database
5. Data is returned in requested shape

**Key Learning:**
- Client specifies exact fields needed
- No over-fetching or under-fetching
- Single endpoint for all queries

### Nested Queries

```graphql
query {
  post(id: 1) {
    id
    title
    author {
      firstName
      lastName
    }
    comments {
      content
      author {
        firstName
      }
    }
  }
}
```

**What happens:**
1. Post is fetched
2. Author is fetched (using DataLoader - see advanced section)
3. Comments are fetched
4. Each comment's author is fetched (batched by DataLoader)

**Key Learning:**
- GraphQL allows nested queries
- DataLoader prevents N+1 query problem
- You can query as deep as needed

## Mutations

### Create Mutation

```graphql
mutation {
  createUser(input: {
    firstName: "John"
    lastName: "Doe"
    email: "john@example.com"
  }) {
    id
    firstName
    lastName
  }
}
```

**What happens:**
1. Input is validated (FluentValidation)
2. User entity is created
3. Saved to database
4. Created user is returned

**Key Learning:**
- Mutations modify data
- Input types provide structure
- Validation ensures data quality

### Update Mutation

```graphql
mutation {
  updateUser(
    id: 1
    input: {
      firstName: "Jane"
    }
  ) {
    id
    firstName
    lastName
  }
}
```

**Key Learning:**
- Partial updates are possible
- Only provided fields are updated
- Returns updated entity

## Subscriptions

### Real-time Updates

```graphql
subscription {
  onPostCreated {
    id
    title
    author {
      firstName
    }
  }
}
```

**What happens:**
1. Client establishes WebSocket connection
2. Server listens for post creation events
3. When post is created, event is published
4. All subscribed clients receive update

**Key Learning:**
- Subscriptions use WebSockets
- Real-time updates without polling
- Event-driven architecture

## Advanced Patterns

### DataLoader Pattern

**Problem (N+1 Query Problem):**
```graphql
query {
  posts {
    id
    title
    author {  # This causes N+1 queries!
      firstName
    }
  }
}
```

Without DataLoader: 1 query for posts + N queries for authors = N+1 queries

**Solution (DataLoader):**
```csharp
public class UserByIdDataLoader : BatchDataLoader<int, User>
{
    // Batches multiple user ID requests into single query
}
```

With DataLoader: 1 query for posts + 1 batched query for all authors = 2 queries

**Key Learning:**
- DataLoader batches requests
- Reduces database round trips
- Automatic in HotChocolate

### Pagination

```graphql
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
    hasNextPage
    hasPreviousPage
  }
}
```

**Key Learning:**
- Offset-based pagination
- Metadata for navigation
- Efficient for small datasets

### Filtering

```graphql
query {
  posts(
    searchTerm: "GraphQL"
    isPublished: true
    createdAfter: "2024-01-01"
  ) {
    items {
      id
      title
    }
  }
}
```

**Key Learning:**
- Multiple filter criteria
- Server-side filtering
- Efficient database queries

### Sorting

```graphql
query {
  posts(
    sortBy: "createdAt"
    sortDirection: DESC
  ) {
    items {
      id
      title
      createdAt
    }
  }
}
```

**Key Learning:**
- Dynamic sorting
- Multiple sort fields possible
- Server-side sorting

## Testing Strategies

### Unit Testing

**Repository Tests:**
```csharp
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
```

**Key Learning:**
- Test individual components
- Use in-memory database
- Isolated tests

### Integration Testing

**GraphQL Query Tests:**
```csharp
[Fact]
public async Task Query_GetUser_ShouldReturnUser()
{
    var query = new { query = "query { user(id: 1) { id firstName } }" };
    var response = await _client.PostAsJsonAsync("/graphql", query);
    // Assertions...
}
```

**Key Learning:**
- Test full request/response cycle
- Test actual GraphQL queries
- End-to-end validation

## Best Practices

### 1. Use Type Extensions

```csharp
[ExtendObjectType(typeof(Query))]
public class UserQueries
{
    // Keeps schema modular
}
```

### 2. Input Validation

```csharp
public class CreateUserInputValidator : AbstractValidator<CreateUserInput>
{
    // Validate before processing
}
```

### 3. Error Handling

```csharp
public class GraphQLErrorFilter : IErrorFilter
{
    // Customize error messages
}
```

### 4. Repository Pattern

```csharp
public interface IUserRepository
{
    // Separates data access from business logic
}
```

### 5. DataLoader for Relationships

```csharp
// Always use DataLoader for nested queries
public async Task<User> GetAuthorAsync(
    [Parent] Post post,
    [Service] UserByIdDataLoader dataLoader,
    CancellationToken cancellationToken)
{
    return await dataLoader.LoadAsync(post.AuthorId, cancellationToken);
}
```

## Common Patterns

### Pattern 1: Query with Pagination

```graphql
query {
  posts(pageNumber: 1, pageSize: 10) {
    items { id title }
    totalCount
  }
}
```

### Pattern 2: Mutation with Validation

```graphql
mutation {
  createUser(input: { ... }) {
    id
  }
}
```

### Pattern 3: Subscription for Real-time

```graphql
subscription {
  onPostCreated { id title }
}
```

### Pattern 4: Nested Query with DataLoader

```graphql
query {
  posts {
    id
    author { firstName }  # Uses DataLoader
  }
}
```

## Debugging Tips

1. **Use GraphQL Playground**: Visual query builder
2. **Check Resolver Logs**: See which resolvers are called
3. **Monitor Database Queries**: Use EF Core logging
4. **Test Incrementally**: Start simple, add complexity

## Performance Optimization

1. **Use DataLoader**: Prevents N+1 queries
2. **Implement Pagination**: Don't fetch all data
3. **Add Filtering**: Reduce data transfer
4. **Use Projections**: Only select needed fields
5. **Cache When Appropriate**: Cache frequently accessed data

## Security Considerations

1. **Input Validation**: Always validate inputs
2. **Authorization**: Check permissions
3. **Rate Limiting**: Prevent abuse
4. **Query Depth Limiting**: Prevent deep queries
5. **Query Complexity Analysis**: Limit complex queries

---

**Continue practicing with the examples in the project!**

