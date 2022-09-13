using System.ComponentModel.DataAnnotations;

namespace RecoHouse.Entities
{
    public class Interested
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int ProductId { get; set; }

        [EmailAddress]
        public string? Email { get; set; }

        [Required]
        [MaxLength(10)]
        //[Range(9800000000,9899999999)]
        public string MobileNo { get; set; }

        public string? WhyInterested { get; set; }

        [Required]
        public string FullName { get; set; }

        [Required]
        [Range(11,100)]
        public int Age { get; set; }
    }
}
