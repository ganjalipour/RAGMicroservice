namespace Integration.AI2.Service.Models;

/// <summary>
/// general response model for search results
/// </summary>
public class SearchResponse<T>
{
    public int TotalCount { get; set; }

    public int PageNumber { get; set; }

    public int PageSize { get; set; }

    public List<T> Items { get; set; } = [];
}