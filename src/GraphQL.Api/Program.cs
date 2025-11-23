using Microsoft.EntityFrameworkCore;
using GraphQL.Infrastructure.Data;
using GraphQL.Infrastructure.Repositories;
using GraphQL.Api.GraphQL.Queries;
using GraphQL.Api.GraphQL.Mutations;
using GraphQL.Api.GraphQL.Subscriptions;
using GraphQL.Api.GraphQL.Types;
using GraphQL.Api.GraphQL.DataLoaders;
using GraphQL.Api.GraphQL.Errors;
using FluentValidation;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Add authorization services for ASP.NET and GraphQL
builder.Services.AddAuthorization();

// Add Entity Framework
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite("Data Source=graphql.db"));
// Note: Removed AddDbContextFactory to avoid conflicting lifetimes between
// the DbContextOptions (scoped) and the IDbContextFactory (singleton).

// Add Repositories
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IPostRepository, PostRepository>();
builder.Services.AddScoped<ICommentRepository, CommentRepository>();

// Add FluentValidation
builder.Services.AddValidatorsFromAssemblyContaining<Program>();

// Add GraphQL
builder.Services
    .AddGraphQLServer()
    .AddQueryType<Query>()
    .AddMutationType<Mutation>()
    .AddSubscriptionType<Subscription>()
    .AddType<UserType>()
    .AddType<PostType>()
    .AddType<CommentType>()
    .AddType<TagType>()
    .AddTypeExtension<UserQueries>()
    .AddTypeExtension<PostQueries>()
    .AddTypeExtension<UserMutations>()
    .AddTypeExtension<PostMutations>()
    .AddDataLoader<UserByIdDataLoader>()
    .AddDataLoader<PostByIdDataLoader>()
    .AddInMemorySubscriptions()
    .AddProjections()
    .AddFiltering()
    .AddSorting()
    .AddErrorFilter<GraphQLErrorFilter>();

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseWebSockets();
app.UseRouting();

app.MapGraphQL();
app.MapControllers();

// Initialize database
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    context.Database.EnsureCreated();
    
    // Seed data
    if (!context.Users.Any())
    {
        SeedData.Initialize(context);
    }
}

app.Run();

// Make Program class accessible for testing
public partial class Program { }

