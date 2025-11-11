using MongoDB.Bson.Serialization.Attributes;
using MultiShop.Catalog.Entities;

namespace MultiShop.Catalog.Dtos.ProductDtos
{
    public class ResultProductDto
    {
        public string productID { get; set; }
        public string productName { get; set; }
        public decimal productPrice { get; set; }
        public string productDescreption { get; set; }
        public string productImageUrl { get; set; }
        public string categoryID { get; set; }
       
        
    }
}
