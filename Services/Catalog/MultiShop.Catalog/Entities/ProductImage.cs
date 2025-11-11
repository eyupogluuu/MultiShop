using MongoDB.Bson.Serialization.Attributes;

namespace MultiShop.Catalog.Entities
{
    public class ProductImage
    {
        [BsonId]
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        public string proimageID { get; set; }
        public string proimage1 { get; set; }
        public string proimage2 { get; set; }
        public string proimage3 { get; set; }
        [BsonIgnore]
        public string productID { get; set; }
        public Product product { get; set; }
    }
}
