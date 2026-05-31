using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AIPromptManagementSystem.Models
{
    public class PromptRating
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("Prompt")]
        public int PromptId { get; set; }

        [Required]
        public string UserName { get; set; }

        [Required]
        [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5")]
        public int Rating { get; set; }

        [StringLength(500)]
        public string Comment { get; set; }

        public DateTime CreatedAt { get; set; }

        public virtual Prompt Prompt { get; set; }
    }
}