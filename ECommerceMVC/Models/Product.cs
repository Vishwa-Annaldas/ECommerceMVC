using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ECommerceMVC.Models
{
    public class Product
    {
        public int ProductId { get; set; }

        [Required(ErrorMessage = "Product name is required")]
        [StringLength(150)]
        [Display(Name = "Product Name")]
        public string Name { get; set; }

        [DataType(DataType.MultilineText)]
        [StringLength(1000)]
        public string Description { get; set; }

        [Required]
        [Range(0.01, 1000000, ErrorMessage = "Price must be greater than 0")]
        [DataType(DataType.Currency)]
        [Column(TypeName = "decimal")]
        public decimal Price { get; set; }

        [Required]
        [Range(0, int.MaxValue, ErrorMessage = "Stock cannot be negative")]
        [Display(Name = "Stock Quantity")]
        public int Stock { get; set; }

        [Display(Name = "Image URL")]
        [StringLength(300)]
        public string ImageUrl { get; set; }

        [Required(ErrorMessage = "Please select a category")]
        [Display(Name = "Category")]
        public int CategoryId { get; set; }

        public virtual Category Category { get; set; }

        [Display(Name = "Date Created")]
        [DataType(DataType.Date)]
        public DateTime CreatedDate { get; set; }

        public Product()
        {
            CreatedDate = DateTime.Now;
        }
    }
}
