namespace Library.Entities.RequestFeatures;

public abstract class RequestParameters
{
    const int maxPageSize = 20;
    public int PageNumber { get; set; }
    public int _pageSize;
    public int PageSize
    {
        get {return _pageSize;}
        set {_pageSize = (value > maxPageSize) ? maxPageSize : value;}
    }
}