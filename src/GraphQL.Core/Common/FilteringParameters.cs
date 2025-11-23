namespace GraphQL.Core.Common;

public class FilteringParameters
{
    public string? SearchTerm { get; set; }
    public DateTime? CreatedAfter { get; set; }
    public DateTime? CreatedBefore { get; set; }
    public bool? IsPublished { get; set; }
}

