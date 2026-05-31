using System.ComponentModel.DataAnnotations;

namespace AIPromptManagementSystem.DTOs
{
    public class RatePromptDto
    {
        [Required]
        public int PromptId { get; set; }

        [Required]
        public string UserName { get; set; }

        [Required]
        [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5")]
        public int Rating { get; set; }

        [StringLength(500)]
        public string Comment { get; set; }
    }
}