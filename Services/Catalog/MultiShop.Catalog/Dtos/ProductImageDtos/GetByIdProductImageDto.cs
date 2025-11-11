using MongoDB.Bson.Serialization.Attributes;
using MultiShop.Catalog.Entities;

namespace MultiShop.Catalog.Dtos.ProductImageDtos
{
    public class GetByIdProductImageDto
    {
        public string proimageID { get; set; }
        public string proimage1 { get; set; }
        public string proimage2 { get; set; }
        public string proimage3 { get; set; }

        public string productID { get; set; }
    }
}
