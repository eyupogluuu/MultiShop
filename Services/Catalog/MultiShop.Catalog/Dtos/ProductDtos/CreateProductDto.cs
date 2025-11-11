namespace MultiShop.Catalog.Dtos.ProductDtos
{
    public class CreateProductDto
    {
        public string productName { get; set; }
        public decimal productPrice { get; set; }
        public string productDescreption { get; set; }
        public string productImageUrl { get; set; }
        public string categoryID { get; set; }
    }
}
