using SV21T1020896.DomainModels;

namespace SV21T1020896.Shop.Models
{
    public class ProductPhotoSearchResult
    {
        public int ProductID { get; set; }
        public List<ProductPhoto> Data { get; set; }
    }
}
