using MongoDB.Bson.Serialization.Attributes;

namespace MultiShop.Catalog.Entities
{
    public class ProductDetail
    {
        [BsonId]
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        public string prodetID { get; set; }
        public string prodetail { get; set; }
        public string prodetinfo { get; set; }
        [BsonIgnore]
        public string productID { get; set; }
        public Product product { get; set; }
    }
}
