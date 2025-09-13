using Microsoft.AspNetCore.Mvc;
using SV21T1020896.DomainModels;

namespace SV21T1020896.Shop.Models
{
    public class CustomerOrderSearchResult : PaginationSearchResult
    {
        public int Status { get; set; } = 0;
        public List<Order> Data { get; set; } = new List<Order>();
        
    }
}
