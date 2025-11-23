using GraphQL.Core.Entities;
using GraphQL.Core.Common;
using GraphQL.Infrastructure.Repositories;
using HotChocolate;

namespace GraphQL.Api.GraphQL.Queries;

[ExtendObjectType(typeof(Query))]
public class UserQueries
{
    /// <summary>
    /// Get a user by ID
    /// Example: { user(id: 1) { id firstName lastName email } }
    /// </summary>
    public async Task<User?> GetUserAsync(
        int id,
        [Service] IUserRepository userRepository,
        CancellationToken cancellationToken)
    {
        return await userRepository.GetByIdAsync(id, cancellationToken);
    }

    /// <summary>
    /// Get all users with pagination
    /// Example: { users(pageNumber: 1, pageSize: 10) { items { id firstName } totalCount } }
    /// </summary>
    public async Task<PagedResult<User>> GetUsersAsync(
        [Service] IUserRepository userRepository,
        CancellationToken cancellationToken,
        int pageNumber = 1,
        int pageSize = 10)
    {
        var paging = new PagingParameters
        {
            PageNumber = pageNumber,
            PageSize = pageSize
        };

        return await userRepository.GetPagedAsync(paging, cancellationToken);
    }

    /// <summary>
    /// Get all users (simple list)
    /// Example: { allUsers { id firstName lastName email } }
    /// </summary>
    public async Task<List<User>> GetAllUsersAsync(
        [Service] IUserRepository userRepository,
        CancellationToken cancellationToken)
    {
        return await userRepository.GetAllAsync(cancellationToken);
    }

    /// <summary>
    /// Search users by email
    /// Example: { userByEmail(email: "john@example.com") { id firstName lastName } }
    /// </summary>
    public async Task<User?> GetUserByEmailAsync(
        string email,
        [Service] IUserRepository userRepository,
        CancellationToken cancellationToken)
    {
        return await userRepository.GetByEmailAsync(email, cancellationToken);
    }
}

