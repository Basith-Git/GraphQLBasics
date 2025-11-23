using GraphQL.Core.Entities;
using GraphQL.Core.Common;

namespace GraphQL.Infrastructure.Repositories;

public interface IPostRepository
{
    Task<Post?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<PagedResult<Post>> GetPagedAsync(
        PagingParameters paging, 
        SortingParameters? sorting = null,
        FilteringParameters? filtering = null,
        CancellationToken cancellationToken = default);
    Task<List<Post>> GetByAuthorIdAsync(int authorId, CancellationToken cancellationToken = default);
    Task<Post> CreateAsync(Post post, CancellationToken cancellationToken = default);
    Task<Post> UpdateAsync(Post post, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}

