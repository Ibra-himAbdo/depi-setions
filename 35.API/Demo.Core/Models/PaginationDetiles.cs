namespace Demo.Core.Models;

public class PaginationDetiles
{
    //private int _pageIndex;

    //public int PageIndex
    //{
    //	get { return _pageIndex; }
    //	set { _pageIndex = value < 1 ? 1 : value; }
    //}

    //public int PageIndex { get; set { field = value < 1 ? 1 : value; } }

    public int PageIndex { get; set; }
    public int PageSize { get; set; }

    public string? Search { get; set; }
    public string? Sort { get; set; }
}
