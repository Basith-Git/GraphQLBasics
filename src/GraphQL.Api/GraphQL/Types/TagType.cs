using EntityTag = GraphQL.Core.Entities.Tag;
using HotChocolate.Types;

namespace GraphQL.Api.GraphQL.Types;

public class TagType : ObjectType<EntityTag>
{
    protected override void Configure(IObjectTypeDescriptor<EntityTag> descriptor)
    {
        descriptor.Description("Represents a tag for categorizing posts");
        
        descriptor
            .Field(t => t.Id)
            .Description("The unique identifier of the tag");
        
        descriptor
            .Field(t => t.Name)
            .Description("The name of the tag");
        
        descriptor
            .Field(t => t.Description)
            .Description("The description of the tag");
        
        descriptor
            .Field(t => t.Posts)
            .Description("The posts associated with this tag");
    }
}

