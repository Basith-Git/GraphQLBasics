# GraphQL API - Complete Learning Project

A comprehensive GraphQL API built with .NET 8 and HotChocolate, designed to teach GraphQL concepts from beginner to expert level. This project covers development, testing, and automation perspectives.

## 📚 Table of Contents

- [Overview](#overview)
- [Architecture](#architecture)
- [Features](#features)
- [Getting Started](#getting-started)
- [GraphQL Concepts Covered](#graphql-concepts-covered)
- [Testing](#testing)
- [Automation](#automation)
- [API Examples](#api-examples)
- [Project Structure](#project-structure)

## 🎯 Overview

This project demonstrates industry-standard GraphQL implementation patterns including:

- **Queries**: Basic queries, filtering, pagination, sorting
- **Mutations**: Create, update, delete operations
- **Subscriptions**: Real-time updates
- **DataLoader**: Solving N+1 query problems
- **Validation**: Input validation with FluentValidation
- **Error Handling**: Custom error filters
- **Testing**: Unit tests, integration tests
- **CI/CD**: Automated testing and deployment

## 🏗️ Architecture

The project follows Clean Architecture principles:

```
GraphQL.Api/          # API layer (GraphQL endpoints, controllers)
GraphQL.Core/         # Domain entities and common types
GraphQL.Infrastructure/ # Data access, repositories, EF Core
GraphQL.Tests/        # Test projects
```

## ✨ Features

### GraphQL Operations

1. **Queries**
   - Get single entity by ID
   - Get paginated lists
   - Filter by multiple criteria
   - Sort by various fields
   - Nested queries (posts with author, comments, tags)

2. **Mutations**
   - Create operations
   - Update operations
   - Delete operations
   - Complex mutations with relationships

3. **Subscriptions**
   - Real-time post creation notifications
   - Real-time post update notifications
   - Comment notifications per post

4. **Advanced Features**
   - DataLoader for batch loading (N+1 problem solution)
   - Input validation
   - Custom error handling
   - Type extensions for modular schema

## 🚀 Getting Started

### Prerequisites

- .NET 8.0 SDK
- Visual Studio 2022, VS Code, or Rider
- SQLite (included with EF Core)

### Installation

1. Clone the repository:
```bash
git clone <repository-url>
cd GraphQL
```

2. Restore dependencies:
```bash
dotnet restore
```

3. Build the solution:
```bash
dotnet build
```

4. Run the application:
```bash
cd src/GraphQL.Api
dotnet run
```

5. Access GraphQL Playground:
   - Navigate to `http://localhost:5000/graphql`
   - Or use Banana Cake Pop (HotChocolate's IDE)

### Database

The application uses SQLite with Entity Framework Core. The database is automatically created on first run with seed data.

## 📖 GraphQL Concepts Covered

### Beginner Level

1. **Basic Queries**
   ```graphql
   query {
     user(id: 1) {
       id
       firstName
       lastName
       email
     }
   }
   ```

2. **Simple Mutations**
   ```graphql
   mutation {
     createUser(input: {
       firstName: "John"
       lastName: "Doe"
       email: "john@example.com"
     }) {
       id
       firstName
     }
   }
   ```

3. **Nested Queries**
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

### Intermediate Level

1. **Pagination**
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
     }
   }
   ```

2. **Filtering**
   ```graphql
   query {
     posts(
       pageNumber: 1
       pageSize: 10
       searchTerm: "GraphQL"
       isPublished: true
     ) {
       items {
         id
         title
       }
     }
   }
   ```

3. **Sorting**
   ```graphql
   query {
     posts(
       pageNumber: 1
       pageSize: 10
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

### Advanced Level

1. **Subscriptions**
   ```graphql
   subscription {
     onPostCreated {
       id
       title
       content
       author {
         firstName
       }
     }
   }
   ```

2. **Complex Mutations with Relationships**
   ```graphql
   mutation {
     createPost(input: {
       title: "New Post"
       content: "Post content"
       authorId: 1
       tagIds: [1, 2, 3]
     }) {
       id
       title
       tags {
         name
       }
     }
   }
   ```

3. **DataLoader Pattern** (Automatic - prevents N+1 queries)
   - When querying multiple posts with authors, DataLoader batches the author queries
   - No additional code needed in queries - it's automatic!

## 🧪 Testing

### Running Tests

```bash
# Run all tests
dotnet test

# Run with coverage
dotnet test --collect:"XPlat Code Coverage"

# Run specific test project
dotnet test tests/GraphQL.Tests
```

### Test Types

1. **Unit Tests** (`tests/GraphQL.Tests/Unit/`)
   - Repository tests
   - Business logic tests
   - Validation tests

2. **Integration Tests** (`tests/GraphQL.Tests/Integration/`)
   - GraphQL query tests
   - Mutation tests
   - End-to-end API tests

### Example Test

```csharp
[Fact]
public async Task Query_GetUser_ShouldReturnUser()
{
    var query = new { query = "query { user(id: 1) { id firstName } }" };
    var response = await _client.PostAsJsonAsync("/graphql", query);
    // Assertions...
}
```

## 🤖 Automation

### CI/CD Pipeline

The project includes a GitHub Actions workflow (`.github/workflows/ci.yml`) that:

1. **Builds** the solution
2. **Runs tests** with code coverage
3. **Checks code formatting**
4. **Uploads coverage reports**

### Local Automation

```bash
# Format code
dotnet format

# Check formatting without changes
dotnet format --verify-no-changes

# Run all quality checks
dotnet build
dotnet test
dotnet format --verify-no-changes
```

## 📝 API Examples

### Complete Query Examples

#### Get User with Posts
```graphql
query {
  user(id: 1) {
    id
    firstName
    lastName
    email
    posts {
      id
      title
      isPublished
      tags {
        name
      }
    }
  }
}
```

#### Get Posts with Filtering and Pagination
```graphql
query {
  posts(
    pageNumber: 1
    pageSize: 5
    searchTerm: "GraphQL"
    isPublished: true
    sortBy: "createdAt"
    sortDirection: DESC
  ) {
    items {
      id
      title
      content
      createdAt
      author {
        firstName
        lastName
      }
      tags {
        name
      }
      comments {
        content
        author {
          firstName
        }
      }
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

### Complete Mutation Examples

#### Create Post with Tags
```graphql
mutation {
  createPost(input: {
    title: "Advanced GraphQL Patterns"
    content: "This post covers advanced GraphQL patterns..."
    authorId: 1
    isPublished: true
    tagIds: [1, 2]
  }) {
    id
    title
    author {
      firstName
    }
    tags {
      name
    }
  }
}
```

#### Update Post
```graphql
mutation {
  updatePost(
    id: 1
    input: {
      title: "Updated Title"
      isPublished: true
    }
  ) {
    id
    title
    isPublished
  }
}
```

### Subscription Examples

#### Subscribe to New Posts
```graphql
subscription {
  onPostCreated {
    id
    title
    content
    author {
      firstName
      lastName
    }
    createdAt
  }
}
```

#### Subscribe to Comments on Specific Post
```graphql
subscription {
  onCommentAdded(postId: 1) {
    id
    content
    author {
      firstName
    }
    createdAt
  }
}
```

## 📁 Project Structure

```
GraphQL/
├── src/
│   ├── GraphQL.Api/              # API Layer
│   │   ├── GraphQL/
│   │   │   ├── Queries/          # Query definitions
│   │   │   ├── Mutations/        # Mutation definitions
│   │   │   ├── Subscriptions/    # Subscription definitions
│   │   │   ├── Types/            # GraphQL type definitions
│   │   │   ├── DataLoaders/       # DataLoader implementations
│   │   │   ├── Validators/        # Input validators
│   │   │   └── Errors/           # Error handling
│   │   └── Program.cs
│   ├── GraphQL.Core/              # Domain Layer
│   │   ├── Entities/             # Domain entities
│   │   └── Common/               # Common types
│   └── GraphQL.Infrastructure/    # Infrastructure Layer
│       ├── Data/                  # EF Core DbContext
│       └── Repositories/          # Repository implementations
├── tests/
│   └── GraphQL.Tests/
│       ├── Unit/                  # Unit tests
│       ├── Integration/           # Integration tests
│       └── Helpers/               # Test helpers
├── .github/
│   └── workflows/
│       └── ci.yml                 # CI/CD pipeline
└── README.md
```

## 🎓 Learning Path

### Week 1: Basics
1. Understand GraphQL vs REST
2. Learn basic queries
3. Learn basic mutations
4. Explore GraphQL Playground

### Week 2: Intermediate
1. Pagination and filtering
2. Sorting
3. Nested queries
4. Input types

### Week 3: Advanced
1. Subscriptions
2. DataLoader pattern
3. Error handling
4. Validation

### Week 4: Testing & Automation
1. Unit testing GraphQL
2. Integration testing
3. CI/CD setup
4. Code quality

## 🔧 Configuration

### Environment Variables

- `ASPNETCORE_ENVIRONMENT`: Set to `Development` or `Production`
- Database connection can be configured in `appsettings.json`

### GraphQL Endpoint

- Default: `http://localhost:5000/graphql`
- Playground: `http://localhost:5000/graphql` (in development)

## 📚 Additional Resources

- [HotChocolate Documentation](https://chillicream.com/docs/hotchocolate)
- [GraphQL Specification](https://graphql.org/learn/)
- [Entity Framework Core](https://learn.microsoft.com/en-us/ef/core/)

## 🤝 Contributing

This is a learning project. Feel free to:
- Add more examples
- Improve documentation
- Add more test cases
- Enhance features

## 📄 License

This project is for educational purposes.

## 🎯 Next Steps

1. Add authentication and authorization
2. Add rate limiting
3. Add GraphQL federation
4. Add performance monitoring
5. Add more complex business logic

---

**Happy Learning! 🚀**

