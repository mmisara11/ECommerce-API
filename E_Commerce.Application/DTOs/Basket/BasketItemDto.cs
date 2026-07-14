using System.ComponentModel.DataAnnotations;

namespace E_Commerce.Application.DTOs.Basket
{
    public class BasketItemDto
    {
        [Required(ErrorMessage ="Product Id Is Required")]
        public int Id { get; set; }

        [Required(ErrorMessage = "Product Id Is Required")]
        public string ProductName { get; set; } = default!;
        public string PictureUrl { get; set; } = default!;

        [Required(ErrorMessage = "Product Id Is Required")]
        [Range(1 , double.MaxValue)]
        public decimal Price { get; set; }

        [Range(1 , 50)]
        public int Quantity { get; set; }
    }
}