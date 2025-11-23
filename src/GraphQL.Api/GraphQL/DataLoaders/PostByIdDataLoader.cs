using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using GraphQL.Core.Entities;
using GraphQL.Infrastructure.Data;
using GreenDonut;

namespace GraphQL.Api.GraphQL.DataLoaders;

public class PostByIdDataLoader : BatchDataLoader<int, Post>
{
    private readonly IServiceScopeFactory _serviceScopeFactory;

    public PostByIdDataLoader(
        IServiceScopeFactory serviceScopeFactory,
        IBatchScheduler batchScheduler,
        DataLoaderOptions? options = null)
        : base(batchScheduler, options)
    {
        _serviceScopeFactory = serviceScopeFactory;
    }

    protected override async Task<IReadOnlyDictionary<int, Post>> LoadBatchAsync(
        IReadOnlyList<int> keys,
        CancellationToken cancellationToken)
    {
        await using var scope = _serviceScopeFactory.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        
        var posts = await context.Posts
            .Where(p => keys.Contains(p.Id))
            .ToListAsync(cancellationToken);

        return posts.ToDictionary(p => p.Id);
    }
}

