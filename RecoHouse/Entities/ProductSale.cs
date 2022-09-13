using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.Build.Framework;
using RequiredAttribute = System.ComponentModel.DataAnnotations.RequiredAttribute;

namespace RecoHouse.Entities
{
    public class ProductSale
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string ProductName { get; set; } = string.Empty;


        public decimal MilegPerKm { get; set; }

        [Required]
        [Range(0, 90000000)]
        public decimal Price { get; set; }

        [NotMapped]
        [Required]
        public IFormFile UploadedFile { get; set; }


        public string PhotoLocation { get; set; } = String.Empty;

        [Required]
        public string BrandName { get; set; }

        //[MaxLength(9999999)]
        public decimal DistanceCovered { get; set; }

        [Required]
        [MaxLength(20)]
        public string NoPlate { get; set; }

        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [MaxLength(10)]
        //[Range(9800000000, 9899999999)]
        public string MobileNo { get; set; }

        [Required]
        public string Address { get; set; }

        public string? Remarks { get; set; } = string.Empty;
        public bool Approved { get; set; } = false;
        public string RecStatus { get; set; } = "A";
    }
}
