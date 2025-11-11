using MongoDB.Bson.Serialization.Attributes;

namespace MultiShop.Catalog.Entities
{
    public class Product
    {
        [BsonId]
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        public string productID { get; set; }
        public string productName { get; set; }      
        public decimal productPrice { get; set; }
        public string productDescreption { get; set; }
        public string productImageUrl { get; set; }
        public string categoryID { get; set; }
        [BsonIgnore]
        public Category category { get; set; }
    }
}
