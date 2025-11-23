using GraphQL.Core.Entities;
using GraphQL.Infrastructure.Repositories;

namespace GraphQL.Api.GraphQL.Types;

public class UserType : ObjectType<User>
{
    protected override void Configure(IObjectTypeDescriptor<User> descriptor)
    {
        descriptor.Description("Represents a user in the system");
        
        descriptor
            .Field(u => u.Id)
            .Description("The unique identifier of the user");
        
        descriptor
            .Field(u => u.FirstName)
            .Description("The first name of the user");
        
        descriptor
            .Field(u => u.LastName)
            .Description("The last name of the user");
        
        descriptor
            .Field(u => u.Email)
            .Description("The email address of the user");
        
        descriptor
            .Field(u => u.CreatedAt)
            .Description("The date and time when the user was created");
        
        descriptor
            .Field(u => u.Posts)
            .Description("The posts created by this user")
            .ResolveWith<UserResolvers>(r => r.GetPostsAsync(default!, default!, default!));
        
        descriptor
            .Field(u => u.Comments)
            .Description("The comments made by this user")
            .ResolveWith<UserResolvers>(r => r.GetCommentsAsync(default!, default!, default!));
    }
}

public class UserResolvers
{
    public async Task<List<Post>> GetPostsAsync(
        [Parent] User user,
        [Service] IPostRepository postRepository,
        CancellationToken cancellationToken)
    {
        return await postRepository.GetByAuthorIdAsync(user.Id, cancellationToken);
    }

    public async Task<List<Comment>> GetCommentsAsync(
        [Parent] User user,
        [Service] ICommentRepository commentRepository,
        CancellationToken cancellationToken)
    {
        return await commentRepository.GetByAuthorIdAsync(user.Id, cancellationToken);
    }
}

