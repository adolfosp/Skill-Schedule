using SkillScheduleAPI.Contracts;
using SkillScheduleAPI.Contracts.Validations;

namespace SkillScheduleAPI.Contract.Tests;

[TestClass]
public sealed class PagedResultTest
{
    [TestMethod]
    [DataRow(0, 10, 0)]
    [DataRow(1, 10, 1)]
    [DataRow(10, 10, 1)]
    [DataRow(11, 10, 2)]
    [DataRow(100, 10, 10)]
    [DataRow(101, 10, 11)]
    public void Total_pages_should_be_the_ceiling_of_total_records_divided_by_page_size(int totalRecords, int pageSize, int expectedTotalPages)
    {
        //Arrange
        PagedResult<ProjectDto> paged = CreatePagedResult(pageNumber: 1, pageSize, totalRecords);

        //Act & Assert
        Assert.AreEqual(expectedTotalPages, paged.TotalPages);
    }

    [TestMethod]
    public void Items_should_be_kept_as_provided()
    {
        //Arrange
        PagedResult<ProjectDto> paged = CreatePagedResult(pageNumber: 1, pageSize: 10, totalRecords: 0);

        //Act & Assert
        Assert.IsNotNull(paged.Items);
        Assert.IsEmpty(paged.Items);
    }

    [TestMethod]
    [DataRow(1, 1)]
    [DataRow(1, 10)]
    [DataRow(5, 50)]
    public void Pagination_query_should_be_valid_when_page_number_and_page_size_are_positive(int pageNumber, int pageSize)
    {
        //Arrange
        PaginationQuery query = new(pageNumber, pageSize);

        //Act
        FluentValidation.Results.ValidationResult result = new PagedResultValidation().Validate(query);

        //Assert
        Assert.IsTrue(result.IsValid);
    }

    [TestMethod]
    [DataRow(0, 10)]
    [DataRow(-1, 10)]
    [DataRow(1, 0)]
    [DataRow(1, -1)]
    [DataRow(0, 0)]
    public void Pagination_query_should_be_invalid_when_page_number_or_page_size_is_not_positive(int pageNumber, int pageSize)
    {
        //Arrange
        PaginationQuery query = new(pageNumber, pageSize);

        //Act
        FluentValidation.Results.ValidationResult result = new PagedResultValidation().Validate(query);

        //Assert
        Assert.IsFalse(result.IsValid);
    }

    private static PagedResult<ProjectDto> CreatePagedResult(int pageNumber, int pageSize, int totalRecords)
    {
        return new PagedResult<ProjectDto>(
            Items: [],
            PageNumber: pageNumber,
            PageSize: pageSize,
            TotalRecords: totalRecords);
    }
}
