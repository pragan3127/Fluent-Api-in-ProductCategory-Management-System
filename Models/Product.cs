using System.ComponentModel.DataAnnotations;

namespace ProductCategoryManagementSystem.Models
{
    public class Product
    {
        [Key]
        public int Prod_Id { get; set; }
        public string Prod_Name { get; set; }
        public decimal Prod_Price { get; set; }
        public string ImagePath { get; set; }

        public int Cat_ID { get; set; }

        //navigation
       public Category? Category { get; set; }

    }
}
