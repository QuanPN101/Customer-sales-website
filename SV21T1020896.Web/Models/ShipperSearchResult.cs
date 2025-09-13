using SV21T1020896.DomainModels;

namespace SV21T1020896.Web.Models
{
    public class ShipperSearchResult : PaginationSearchResult
    {
        public List<Shipper> Data { get; set; }
    }
}
