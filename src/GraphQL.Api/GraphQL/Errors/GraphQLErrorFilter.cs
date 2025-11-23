using HotChocolate;
using HotChocolate.Execution;

namespace GraphQL.Api.GraphQL.Errors;

public class GraphQLErrorFilter : IErrorFilter
{
    public IError OnError(IError error)
    {
        // Log the error (in production, use proper logging)
        Console.WriteLine($"GraphQL Error: {error.Message}");

        // Customize error messages for better user experience
        if (error.Exception != null)
        {
            return error.WithMessage($"An error occurred: {error.Exception.Message}");
        }

        return error;
    }
}

