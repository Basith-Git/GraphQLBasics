using GraphQL.Core.Entities;
using GraphQL.Core.Common;
using GraphQL.Infrastructure.Repositories;
using HotChocolate;

namespace GraphQL.Api.GraphQL.Queries;

[ExtendObjectType(typeof(Query))]
public class PostQueries
{
    /// <summary>
    /// Get a post by ID with all related data
    /// Example: { post(id: 1) { id title content author { firstName } comments { content } } }
    /// </summary>
    public async Task<Post?> GetPostAsync(
        int id,
        [Service] IPostRepository postRepository,
        CancellationToken cancellationToken)
    {
        return await postRepository.GetByIdAsync(id, cancellationToken);
    }

    /// <summary>
    /// Get posts with pagination, sorting, and filtering
    /// Example: { posts(pageNumber: 1, pageSize: 10, sortBy: "createdAt", sortDirection: DESC, isPublished: true) { items { id title } totalCount } }
    /// </summary>
    public async Task<PagedResult<Post>> GetPostsAsync(
        [Service] IPostRepository postRepository,
        CancellationToken cancellationToken,
        int pageNumber = 1,
        int pageSize = 10,
        string? sortBy = null,
        SortDirection sortDirection = SortDirection.Descending,
        string? searchTerm = null,
        bool? isPublished = null)
    {
        var paging = new PagingParameters
        {
            PageNumber = pageNumber,
            PageSize = pageSize
        };

        var sorting = new SortingParameters
        {
            SortBy = sortBy,
            SortDirection = sortDirection
        };

        var filtering = new FilteringParameters
        {
            SearchTerm = searchTerm,
            IsPublished = isPublished
        };

        return await postRepository.GetPagedAsync(paging, sorting, filtering, cancellationToken);
    }

    /// <summary>
    /// Get posts by author ID
    /// Example: { postsByAuthor(authorId: 1) { id title content } }
    /// </summary>
    public async Task<List<Post>> GetPostsByAuthorAsync(
        int authorId,
        [Service] IPostRepository postRepository,
        CancellationToken cancellationToken)
    {
        return await postRepository.GetByAuthorIdAsync(authorId, cancellationToken);
    }
}

