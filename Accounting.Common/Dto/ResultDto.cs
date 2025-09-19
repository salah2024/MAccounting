namespace Accounting.Common.Dto;

public class ResultDto
{
    public bool IsSuccess { get; set; }
    public string Message { get; set; }
    public List<string>? Errors { get; set; }
    public long ListCount { get; set; }
    public void AddError(string error)
    {
        //if (Errors is null)
        //{
        //    Errors = new();
        //}
        Errors ??= new();
        Errors.Add(error);
    }

    public void AddErrors(List<string> errors)
    {
        //if (Errors is null)
        //{
        //    Errors = new();
        //}
        Errors ??= new();
        Errors.AddRange(errors);
    }
}

public class ResultDto<T>
{
    public bool IsSuccess { get; set; } = false;
    public string Message { get; set; } = string.Empty;
    public T? Data { get; set; }
    public long ListCount { get; set; }
}

public class RequestPagination
{
    public RequestPagination()
    {
        
    }

    public RequestPagination(int pageNumber, PageItemsCount pageItemsCount)
    {
        PageNumber = pageNumber;
        PageItemsCount = pageItemsCount;
    }

    public int PageNumber { get; set; }
    public PageItemsCount PageItemsCount { get; set; } = PageItemsCount.Five;
}

public class MediaResultAppDto<T>
{
    public bool IsSuccess { get; set; }
    public string Message { get; set; }
    public T? Data { get; set; }

}