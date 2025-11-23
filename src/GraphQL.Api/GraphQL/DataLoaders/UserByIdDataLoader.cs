using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using GraphQL.Core.Entities;
using GraphQL.Infrastructure.Data;
using GreenDonut;

namespace GraphQL.Api.GraphQL.DataLoaders;

public class UserByIdDataLoader : BatchDataLoader<int, User>
{
    private readonly IServiceScopeFactory _serviceScopeFactory;

    public UserByIdDataLoader(
        IServiceScopeFactory serviceScopeFactory,
        IBatchScheduler batchScheduler,
        DataLoaderOptions? options = null)
        : base(batchScheduler, options)
    {
        _serviceScopeFactory = serviceScopeFactory;
    }

    protected override async Task<IReadOnlyDictionary<int, User>> LoadBatchAsync(
        IReadOnlyList<int> keys,
        CancellationToken cancellationToken)
    {
        await using var scope = _serviceScopeFactory.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        
        var users = await context.Users
            .Where(u => keys.Contains(u.Id))
            .ToListAsync(cancellationToken);

        return users.ToDictionary(u => u.Id);
    }
}

