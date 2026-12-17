namespace Integration.AI2.Service.Models;

/// <summary>
/// request base
/// </summary>
public class SearchRequestBase
{
    public int PageNumber { get; set; } = 1;

    public int PageSize { get; set; } = 5;

    public string? SortBy { get; set; }

    public bool SortDescending { get; set; }
}