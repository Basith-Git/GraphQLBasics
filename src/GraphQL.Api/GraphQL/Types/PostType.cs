using GraphQL.Core.Entities;
using GraphQL.Api.GraphQL.DataLoaders;
using GraphQL.Infrastructure.Repositories;

namespace GraphQL.Api.GraphQL.Types;

public class PostType : ObjectType<Post>
{
    protected override void Configure(IObjectTypeDescriptor<Post> descriptor)
    {
        descriptor.Description("Represents a blog post");
        
        descriptor
            .Field(p => p.Id)
            .Description("The unique identifier of the post");
        
        descriptor
            .Field(p => p.Title)
            .Description("The title of the post");
        
        descriptor
            .Field(p => p.Content)
            .Description("The content of the post");
        
        descriptor
            .Field(p => p.IsPublished)
            .Description("Whether the post is published");
        
        descriptor
            .Field(p => p.CreatedAt)
            .Description("The date and time when the post was created");
        
        descriptor
            .Field(p => p.Author)
            .Description("The author of the post")
            .ResolveWith<PostResolvers>(r => r.GetAuthorAsync(default!, default!, default!));
        
        descriptor
            .Field(p => p.Comments)
            .Description("The comments on this post")
            .ResolveWith<PostResolvers>(r => r.GetCommentsAsync(default!, default!, default!));
        
        descriptor
            .Field(p => p.Tags)
            .Description("The tags associated with this post");
    }
}

public class PostResolvers
{
    public async Task<User> GetAuthorAsync(
        [Parent] Post post,
        [Service] UserByIdDataLoader dataLoader,
        CancellationToken cancellationToken)
    {
        return await dataLoader.LoadAsync(post.AuthorId, cancellationToken);
    }

    public async Task<List<Comment>> GetCommentsAsync(
        [Parent] Post post,
        [Service] ICommentRepository commentRepository,
        CancellationToken cancellationToken)
    {
        return await commentRepository.GetByPostIdAsync(post.Id, cancellationToken);
    }
}

