using SV21T1020896.DomainModels;

namespace SV21T1020896.Web.Models
{
    public class SupplierSearchResult : PaginationSearchResult
    {
        public List<Supplier> Data { get; set; }
    }
}
