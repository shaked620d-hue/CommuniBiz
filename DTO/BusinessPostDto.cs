using System.ComponentModel.DataAnnotations;


namespace DTO
{
    public class BusinessPostDto
    {
        [Required]
        [MaxLength(150)]
        public string BusinessName { get; set; } = string.Empty;


        [MaxLength(1000)]
        public string Description { get; set; } = string.Empty;




        [MaxLength(20)]
        public string Phone { get; set; } = string.Empty;


        [MaxLength(200)]
        public string Address { get; set; } = string.Empty;


        [Required]
        public int CategoryId { get; set; }


        [Required]
        public int UserId { get; set; }




    };
}