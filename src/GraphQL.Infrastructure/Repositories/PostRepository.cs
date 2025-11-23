using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using GraphQL.Core.Entities;
using GraphQL.Core.Common;
using GraphQL.Infrastructure.Data;

namespace GraphQL.Infrastructure.Repositories;

public class PostRepository : IPostRepository
{
    private readonly ApplicationDbContext _context;

    public PostRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Post?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Posts
            .Include(p => p.Author)
            .Include(p => p.Comments)
                .ThenInclude(c => c.Author)
            .Include(p => p.Tags)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }

    public async Task<PagedResult<Post>> GetPagedAsync(
        PagingParameters paging,
        SortingParameters? sorting = null,
        FilteringParameters? filtering = null,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Posts
            .Include(p => p.Author)
            .Include(p => p.Tags)
            .AsQueryable();

        // Apply filtering
        if (filtering != null)
        {
            if (!string.IsNullOrWhiteSpace(filtering.SearchTerm))
            {
                query = query.Where(p => 
                    p.Title.Contains(filtering.SearchTerm) || 
                    p.Content.Contains(filtering.SearchTerm));
            }

            if (filtering.CreatedAfter.HasValue)
            {
                query = query.Where(p => p.CreatedAt >= filtering.CreatedAfter.Value);
            }

            if (filtering.CreatedBefore.HasValue)
            {
                query = query.Where(p => p.CreatedAt <= filtering.CreatedBefore.Value);
            }

            if (filtering.IsPublished.HasValue)
            {
                query = query.Where(p => p.IsPublished == filtering.IsPublished.Value);
            }
        }

        // Apply sorting
        if (sorting != null && !string.IsNullOrWhiteSpace(sorting.SortBy))
        {
            query = sorting.SortDirection == SortDirection.Ascending
                ? query.OrderBy(GetSortExpression(sorting.SortBy))
                : query.OrderByDescending(GetSortExpression(sorting.SortBy));
        }
        else
        {
            query = query.OrderByDescending(p => p.CreatedAt);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .Skip(paging.Skip)
            .Take(paging.Take)
            .ToListAsync(cancellationToken);

        return new PagedResult<Post>
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = paging.PageNumber,
            PageSize = paging.PageSize
        };
    }

    public async Task<List<Post>> GetByAuthorIdAsync(int authorId, CancellationToken cancellationToken = default)
    {
        return await _context.Posts
            .Where(p => p.AuthorId == authorId)
            .Include(p => p.Tags)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<Post> CreateAsync(Post post, CancellationToken cancellationToken = default)
    {
        post.CreatedAt = DateTime.UtcNow;
        _context.Posts.Add(post);
        await _context.SaveChangesAsync(cancellationToken);
        return post;
    }

    public async Task<Post> UpdateAsync(Post post, CancellationToken cancellationToken = default)
    {
        post.UpdatedAt = DateTime.UtcNow;
        _context.Posts.Update(post);
        await _context.SaveChangesAsync(cancellationToken);
        return post;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var post = await _context.Posts.FindAsync(new object[] { id }, cancellationToken);
        if (post == null)
            return false;

        _context.Posts.Remove(post);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static Expression<Func<Post, object>> GetSortExpression(string sortBy)
    {
        return sortBy.ToLower() switch
        {
            "title" => p => p.Title,
            "createdat" => p => p.CreatedAt,
            "author" => p => p.Author.FirstName,
            _ => p => p.Id
        };
    }
}

