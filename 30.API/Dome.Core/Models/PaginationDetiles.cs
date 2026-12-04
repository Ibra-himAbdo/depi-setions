namespace Dome.Core.Models;

public class PaginationDetiles
{
    public int PageIndex { get; set; } = 1;
    public int PageSize { get; set; } = 10;

    public string? Search { get; set; }
    public string? Sort { get; set; }

    public bool? IsCompleted { get; set; }
}