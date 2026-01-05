namespace ProductCategoryManagementSystem.Dto
{
    public class ProductDto
    {
       
        public string Prod_Name { get; set; }
        public decimal Prod_Price { get; set; }
        public IFormFile Image { get; set; }

        public int Cat_ID { get; set; }
        
    }
}
