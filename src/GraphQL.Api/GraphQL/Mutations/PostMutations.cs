using Microsoft.EntityFrameworkCore;
using GraphQL.Core.Entities;
using GraphQL.Infrastructure.Repositories;
using GraphQL.Infrastructure.Data;
using HotChocolate;

namespace GraphQL.Api.GraphQL.Mutations;

[ExtendObjectType(typeof(Mutation))]
public class PostMutations
{
    /// <summary>
    /// Create a new post
    /// Example: mutation { createPost(input: { title: "My Post", content: "Content here", authorId: 1, tagIds: [1, 2] }) { id title } }
    /// </summary>
    public async Task<Post> CreatePostAsync(
        CreatePostInput input,
        [Service] IPostRepository postRepository,
        [Service] ApplicationDbContext context,
        CancellationToken cancellationToken)
    {
        var post = new Post
        {
            Title = input.Title,
            Content = input.Content,
            AuthorId = input.AuthorId,
            IsPublished = input.IsPublished
        };

        // Add tags if provided
        if (input.TagIds != null && input.TagIds.Any())
        {
            var tags = await context.Tags
                .Where(t => input.TagIds.Contains(t.Id))
                .ToListAsync(cancellationToken);
            
            post.Tags = tags;
        }

        return await postRepository.CreateAsync(post, cancellationToken);
    }

    /// <summary>
    /// Update an existing post
    /// Example: mutation { updatePost(id: 1, input: { title: "Updated Title" }) { id title } }
    /// </summary>
    public async Task<Post?> UpdatePostAsync(
        int id,
        UpdatePostInput input,
        [Service] IPostRepository postRepository,
        [Service] ApplicationDbContext context,
        CancellationToken cancellationToken)
    {
        var post = await postRepository.GetByIdAsync(id, cancellationToken);
        if (post == null)
            return null;

        if (!string.IsNullOrWhiteSpace(input.Title))
            post.Title = input.Title;
        
        if (!string.IsNullOrWhiteSpace(input.Content))
            post.Content = input.Content;
        
        if (input.IsPublished.HasValue)
            post.IsPublished = input.IsPublished.Value;

        // Update tags if provided
        if (input.TagIds != null)
        {
            var tags = await context.Tags
                .Where(t => input.TagIds.Contains(t.Id))
                .ToListAsync(cancellationToken);
            
            post.Tags = tags;
        }

        return await postRepository.UpdateAsync(post, cancellationToken);
    }

    /// <summary>
    /// Delete a post
    /// Example: mutation { deletePost(id: 1) }
    /// </summary>
    public async Task<bool> DeletePostAsync(
        int id,
        [Service] IPostRepository postRepository,
        CancellationToken cancellationToken)
    {
        return await postRepository.DeleteAsync(id, cancellationToken);
    }

    /// <summary>
    /// Publish a post
    /// Example: mutation { publishPost(id: 1) { id title isPublished } }
    /// </summary>
    public async Task<Post?> PublishPostAsync(
        int id,
        [Service] IPostRepository postRepository,
        CancellationToken cancellationToken)
    {
        var post = await postRepository.GetByIdAsync(id, cancellationToken);
        if (post == null)
            return null;

        post.IsPublished = true;
        return await postRepository.UpdateAsync(post, cancellationToken);
    }
}

public record CreatePostInput(
    string Title,
    string Content,
    int AuthorId,
    bool IsPublished = false,
    List<int>? TagIds = null);

public record UpdatePostInput(
    string? Title,
    string? Content,
    bool? IsPublished,
    List<int>? TagIds = null);

