using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ProductCategoryManagementSystem.Models
{
    public class Category
    {
        [Key]
        public int Cat_Id { get; set; }
           public string Cat_Name { get; set; }
        [JsonIgnore]

        public List<Product> Products { get; set; }=new List<Product>(); 
    }
}
