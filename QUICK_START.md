# Quick Start Guide

Get up and running with the GraphQL API in 5 minutes!

## Prerequisites

- .NET 8.0 SDK installed
- Your favorite IDE (Visual Studio, VS Code, or Rider)

## Step 1: Clone and Restore

```bash
# Navigate to project directory
cd GraphQL

# Restore NuGet packages
dotnet restore
```

## Step 2: Build

```bash
# Build the solution
dotnet build
```

## Step 3: Run

```bash
# Navigate to API project
cd src/GraphQL.Api

# Run the application
dotnet run
```

## Step 4: Access GraphQL Playground

Open your browser and navigate to:
```
http://localhost:5000/graphql
```

## Step 5: Try Your First Query

In GraphQL Playground, try this query:

```graphql
query {
  users(pageNumber: 1, pageSize: 5) {
    items {
      id
      firstName
      lastName
      email
    }
    totalCount
  }
}
```

Click the "Play" button to execute!

## Step 6: Try Your First Mutation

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

## Step 7: Explore More

Check out the example files:
- `examples/queries.graphql` - Query examples
- `examples/mutations.graphql` - Mutation examples
- `examples/subscriptions.graphql` - Subscription examples

## Next Steps

1. Read `README.md` for comprehensive documentation
2. Check `docs/LEARNING_GUIDE.md` for learning path
3. Review `docs/TESTING_GUIDE.md` for testing strategies
4. Explore the codebase to understand the structure

## Troubleshooting

### Port Already in Use
If port 5000 is in use, modify `Properties/launchSettings.json` to use a different port.

### Database Issues
The database is automatically created on first run. If you encounter issues:
1. Delete `graphql.db` file
2. Restart the application

### Build Errors
Make sure you have .NET 8.0 SDK:
```bash
dotnet --version
```

Should show: `8.0.x` or higher

## Running Tests

```bash
# Run all tests
dotnet test

# Run with detailed output
dotnet test --verbosity detailed
```

## Need Help?

- Check the documentation in `docs/` folder
- Review example queries in `examples/` folder
- Examine the code structure in `src/` folder

Happy coding! 🚀

