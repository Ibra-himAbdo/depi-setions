namespace Dome.Core.Models;

public class Pagination<T>
{
    public int PageIndex { get; set; } // 1 , 2 ,3 ....
    public int PageSize { get; set; } // 10 - 50 - 500 - 1000
    public int Count { get; set; } // items' count in db
    public int TotalPages { get; private set; }
    public IReadOnlyList<T> Data { get; set; }

    public bool HasPrevious => PageIndex > 1;
    public bool HasNext => PageIndex < TotalPages;

    public Pagination(int pageIndex, int pageSize, int count, IReadOnlyList<T> data)
    {
        PageIndex = pageIndex;
        PageSize = pageSize;
        Count = count;
        Data = data;
        TotalPages = (int)Math.Ceiling(count / (decimal)pageSize);
    }
}