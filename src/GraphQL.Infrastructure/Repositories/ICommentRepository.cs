using GraphQL.Core.Entities;

namespace GraphQL.Infrastructure.Repositories;

public interface ICommentRepository
{
    Task<Comment?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<List<Comment>> GetByPostIdAsync(int postId, CancellationToken cancellationToken = default);
    Task<List<Comment>> GetByAuthorIdAsync(int authorId, CancellationToken cancellationToken = default);
    Task<Comment> CreateAsync(Comment comment, CancellationToken cancellationToken = default);
    Task<Comment> UpdateAsync(Comment comment, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}

