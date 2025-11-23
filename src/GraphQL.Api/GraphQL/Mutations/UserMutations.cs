using GraphQL.Core.Entities;
using GraphQL.Infrastructure.Repositories;
using HotChocolate;

namespace GraphQL.Api.GraphQL.Mutations;

[ExtendObjectType(typeof(Mutation))]
public class UserMutations
{
    /// <summary>
    /// Create a new user
    /// Example: mutation { createUser(input: { firstName: "John", lastName: "Doe", email: "john@example.com" }) { id firstName lastName } }
    /// </summary>
    public async Task<User> CreateUserAsync(
        CreateUserInput input,
        [Service] IUserRepository userRepository,
        CancellationToken cancellationToken)
    {
        var user = new User
        {
            FirstName = input.FirstName,
            LastName = input.LastName,
            Email = input.Email
        };

        return await userRepository.CreateAsync(user, cancellationToken);
    }

    /// <summary>
    /// Update an existing user
    /// Example: mutation { updateUser(id: 1, input: { firstName: "Jane" }) { id firstName lastName } }
    /// </summary>
    public async Task<User?> UpdateUserAsync(
        int id,
        UpdateUserInput input,
        [Service] IUserRepository userRepository,
        CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByIdAsync(id, cancellationToken);
        if (user == null)
            return null;

        if (!string.IsNullOrWhiteSpace(input.FirstName))
            user.FirstName = input.FirstName;
        
        if (!string.IsNullOrWhiteSpace(input.LastName))
            user.LastName = input.LastName;
        
        if (!string.IsNullOrWhiteSpace(input.Email))
            user.Email = input.Email;

        return await userRepository.UpdateAsync(user, cancellationToken);
    }

    /// <summary>
    /// Delete a user
    /// Example: mutation { deleteUser(id: 1) }
    /// </summary>
    public async Task<bool> DeleteUserAsync(
        int id,
        [Service] IUserRepository userRepository,
        CancellationToken cancellationToken)
    {
        return await userRepository.DeleteAsync(id, cancellationToken);
    }
}

public record CreateUserInput(
    string FirstName,
    string LastName,
    string Email);

public record UpdateUserInput(
    string? FirstName,
    string? LastName,
    string? Email);

