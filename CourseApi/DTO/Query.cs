using System.ComponentModel.DataAnnotations;
namespace CourseApi.DTO
{
    public class Query
    {
        // Page number for pagination
        [Range(1, int.MaxValue, ErrorMessage = "Page number must be greater than 0.")]
        public int PageNumber { get; set; } = 1;

        // Page size for pagination
        [Range(1, 100, ErrorMessage = "Page size must be between 1 and 100.")]
        public int PageSize { get; set; } = 10;
    }

    //page response 
    public class PageResponse<T>
    {
        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set;}
        public List<T> Items { get; set; } = new();
    }
}
