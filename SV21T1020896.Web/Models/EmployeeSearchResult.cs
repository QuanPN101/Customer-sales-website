using SV21T1020896.DomainModels;

namespace SV21T1020896.Web.Models
{
    public class EmployeeSearchResult : PaginationSearchResult
    {
        public List<Employee> Data { get; set; }
    }
}
