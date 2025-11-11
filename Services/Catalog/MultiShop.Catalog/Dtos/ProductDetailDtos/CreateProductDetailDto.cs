using MongoDB.Bson.Serialization.Attributes;
using MultiShop.Catalog.Entities;

namespace MultiShop.Catalog.Dtos.ProductDetailDtos
{
    public class CreateProductDetailDto
    {
        public string prodetail { get; set; }
        public string prodetinfo { get; set; }
        public string productID { get; set; }
    }
}
