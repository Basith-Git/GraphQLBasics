using GraphQL.Core.Entities;

namespace GraphQL.Infrastructure.Data;

public static class SeedData
{
    public static void Initialize(ApplicationDbContext context)
    {
        if (context.Users.Any())
            return;

        // Create Users
        var users = new List<User>
        {
            new User { FirstName = "John", LastName = "Doe", Email = "john.doe@example.com", CreatedAt = DateTime.UtcNow },
            new User { FirstName = "Jane", LastName = "Smith", Email = "jane.smith@example.com", CreatedAt = DateTime.UtcNow },
            new User { FirstName = "Bob", LastName = "Johnson", Email = "bob.johnson@example.com", CreatedAt = DateTime.UtcNow }
        };

        context.Users.AddRange(users);
        context.SaveChanges();

        // Create Tags
        var tags = new List<Tag>
        {
            new Tag { Name = "GraphQL", Description = "GraphQL related content", CreatedAt = DateTime.UtcNow },
            new Tag { Name = ".NET", Description = ".NET related content", CreatedAt = DateTime.UtcNow },
            new Tag { Name = "C#", Description = "C# programming language", CreatedAt = DateTime.UtcNow },
            new Tag { Name = "Web Development", Description = "Web development topics", CreatedAt = DateTime.UtcNow }
        };

        context.Tags.AddRange(tags);
        context.SaveChanges();

        // Create Posts
        var posts = new List<Post>
        {
            new Post
            {
                Title = "Introduction to GraphQL",
                Content = "GraphQL is a query language for APIs and a runtime for executing those queries.",
                AuthorId = users[0].Id,
                IsPublished = true,
                CreatedAt = DateTime.UtcNow,
                Tags = new List<Tag> { tags[0], tags[3] }
            },
            new Post
            {
                Title = "Building GraphQL APIs with .NET",
                Content = "Learn how to build powerful GraphQL APIs using HotChocolate and .NET.",
                AuthorId = users[1].Id,
                IsPublished = true,
                CreatedAt = DateTime.UtcNow.AddDays(-1),
                Tags = new List<Tag> { tags[0], tags[1], tags[2] }
            },
            new Post
            {
                Title = "Advanced GraphQL Patterns",
                Content = "Explore advanced patterns like DataLoader, Subscriptions, and more.",
                AuthorId = users[0].Id,
                IsPublished = false,
                CreatedAt = DateTime.UtcNow.AddDays(-2),
                Tags = new List<Tag> { tags[0] }
            }
        };

        context.Posts.AddRange(posts);
        context.SaveChanges();

        // Create Comments
        var comments = new List<Comment>
        {
            new Comment
            {
                Content = "Great introduction! Very helpful.",
                PostId = posts[0].Id,
                AuthorId = users[1].Id,
                CreatedAt = DateTime.UtcNow
            },
            new Comment
            {
                Content = "Looking forward to more content on this topic.",
                PostId = posts[0].Id,
                AuthorId = users[2].Id,
                CreatedAt = DateTime.UtcNow.AddHours(-2)
            },
            new Comment
            {
                Content = "Excellent tutorial!",
                PostId = posts[1].Id,
                AuthorId = users[0].Id,
                CreatedAt = DateTime.UtcNow.AddHours(-5)
            }
        };

        context.Comments.AddRange(comments);
        context.SaveChanges();
    }
}

