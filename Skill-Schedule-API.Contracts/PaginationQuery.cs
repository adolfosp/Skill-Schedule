namespace SkillScheduleAPI.Contracts;

public record class PaginationQuery
{
    public PaginationQuery(int PageNumber, int PageSize)
    {
        this.PageNumber = PageNumber;
        this.PageSize = PageSize;

    }
    public int PageNumber { get; private set; }
    public int PageSize { get; private set; }
}


public sealed record PagedResult<T>(
    IReadOnlyList<T> Items,
    int PageNumber,
    int PageSize,
    int TotalRecords)
{
    public int TotalPages => (int)Math.Ceiling((decimal)TotalRecords / PageSize);
}
