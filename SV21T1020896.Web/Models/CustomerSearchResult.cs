using SV21T1020896.DomainModels;

namespace SV21T1020896.Web.Models
{
    public class CustomerSearchResult : PaginationSearchResult
    {
        public List<Customer> Data { get; set; }
    }
}
