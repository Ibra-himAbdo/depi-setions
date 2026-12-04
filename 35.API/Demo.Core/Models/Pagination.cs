namespace Demo.Core.Models;

public class Pagination<T>
{
    public int PageIndex { get; init; } // 1 ,2 ,3, 4,???
    public int PageSize { get; init; } // 10, 50, 100, 500, 1000
    public int Count { get; init; } // db items' count
    public int TotalPages { get; init; } // (count/pagesize)
    public IReadOnlyList<T> Data { get; init; }

    public bool HasPrevious => PageIndex > 1;
    public bool HasNext => PageIndex < TotalPages;

    public Pagination(int pageIndex, int pageSize, int count, IReadOnlyList<T> data)
    {
        PageIndex = pageIndex;
        PageSize = pageSize;
        Count = count;
        Data = data;
        TotalPages = (int)Math.Ceiling((double)Count / PageSize);
    }


}
