using GraphQL.Core.Entities;
using GraphQL.Api.GraphQL.DataLoaders;

namespace GraphQL.Api.GraphQL.Types;

public class CommentType : ObjectType<Comment>
{
    protected override void Configure(IObjectTypeDescriptor<Comment> descriptor)
    {
        descriptor.Description("Represents a comment on a post");
        
        descriptor
            .Field(c => c.Id)
            .Description("The unique identifier of the comment");
        
        descriptor
            .Field(c => c.Content)
            .Description("The content of the comment");
        
        descriptor
            .Field(c => c.CreatedAt)
            .Description("The date and time when the comment was created");
        
        descriptor
            .Field(c => c.Author)
            .Description("The author of the comment")
            .ResolveWith<CommentResolvers>(r => r.GetAuthorAsync(default!, default!, default!));
        
        descriptor
            .Field(c => c.Post)
            .Description("The post this comment belongs to")
            .ResolveWith<CommentResolvers>(r => r.GetPostAsync(default!, default!, default!));
    }
}

public class CommentResolvers
{
    public async Task<User> GetAuthorAsync(
        [Parent] Comment comment,
        [Service] UserByIdDataLoader dataLoader,
        CancellationToken cancellationToken)
    {
        return await dataLoader.LoadAsync(comment.AuthorId, cancellationToken);
    }

    public async Task<Post> GetPostAsync(
        [Parent] Comment comment,
        [Service] PostByIdDataLoader dataLoader,
        CancellationToken cancellationToken)
    {
        return await dataLoader.LoadAsync(comment.PostId, cancellationToken);
    }
}

