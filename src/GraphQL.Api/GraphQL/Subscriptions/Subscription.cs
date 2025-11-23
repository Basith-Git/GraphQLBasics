using GraphQL.Core.Entities;
using HotChocolate.Subscriptions;

namespace GraphQL.Api.GraphQL.Subscriptions;

public class Subscription
{
    /// <summary>
    /// Subscribe to new posts being created
    /// Example: subscription { onPostCreated { id title content } }
    /// </summary>
    [Subscribe]
    public Post OnPostCreated([EventMessage] Post post) => post;

    /// <summary>
    /// Subscribe to posts being updated
    /// Example: subscription { onPostUpdated { id title content } }
    /// </summary>
    [Subscribe]
    public Post OnPostUpdated([EventMessage] Post post) => post;

    /// <summary>
    /// Subscribe to new comments being added
    /// Example: subscription { onCommentAdded(postId: 1) { id content author { firstName } } }
    /// </summary>
    [Subscribe]
    [Topic("CommentAdded_{postId}")]
    public Comment OnCommentAdded(int postId, [EventMessage] Comment comment) => comment;
}

