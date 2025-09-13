using SV21T1020896.DomainModels;

namespace SV21T1020896.Web.Models
{
    public class CategorySearchResult : PaginationSearchResult
    {
        public List<Category> Data { get; set; }
    }
}
