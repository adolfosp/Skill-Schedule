using SkillScheduleAPI.Contracts;

namespace SkillScheduleAPI.Contract.Tests;

[TestClass]
public sealed class PagedResultTest
{
    [TestMethod]
    [DataRow(1, 1)]
    [DataRow(1, 10)]
    [DataRow(5, 10)]
    [DataRow(10, 10)]
    [DataRow(11, 12)]
    [DataRow(12, 12)]
    public void Page_number_should_be_valid_when_between_one_and_total_pages(int pageNumber, int totalPages)
    {
        //Arrange
        PaginationQuery<ProjectDto> paged = CreatePagedResult(pageNumber, totalPages);

        //Act & Assert
        Assert.IsTrue(paged.IsValidPageNumber);
    }

    [TestMethod]
    [DataRow(0, 10)]
    [DataRow(-1, 10)]
    [DataRow(11, 10)]
    [DataRow(0, 12)]
    [DataRow(-1, 12)]
    [DataRow(13, 12)]
    public void Page_number_should_be_not_valid_when_out_of_total_pages_range(int pageNumber, int totalPages)
    {
        //Arrange
        PaginationQuery<ProjectDto> paged = CreatePagedResult(pageNumber, totalPages);

        //Act & Assert
        Assert.IsFalse(paged.IsValidPageNumber);
    }

    [TestMethod]
    [DataRow(1, 0)]
    [DataRow(0, 0)]
    [DataRow(1, -1)]
    [DataRow(-1, -1)]
    public void Page_number_should_be_not_valid_when_total_pages_is_zero_or_negative(int pageNumber, int totalPages)
    {
        //Arrange
        PaginationQuery<ProjectDto> paged = CreatePagedResult(pageNumber, totalPages);

        //Act & Assert
        Assert.IsFalse(paged.IsValidPageNumber);
    }

    [TestMethod]
    public void Default_instance_should_not_have_a_valid_page_number()
    {
        //Arrange
        PaginationQuery<ProjectDto> paged = new PaginationQuery<ProjectDto>();

        //Act & Assert
        Assert.IsFalse(paged.IsValidPageNumber);
    }

    [TestMethod]
    public void Default_instance_should_have_empty_records()
    {
        //Arrange
        PaginationQuery<ProjectDto> paged = new PaginationQuery<ProjectDto>();

        //Act & Assert
        Assert.IsNotNull(paged.Records);
        Assert.IsEmpty(paged.Records);
    }

    private static PaginationQuery<ProjectDto> CreatePagedResult(int pageNumber, int totalPages)
    {
        return new PaginationQuery<ProjectDto>
        {
            PageNumber = pageNumber,
            PageSize = 10,
            TotalRecords = 100,
            TotalPages = totalPages
        };
    }
}
