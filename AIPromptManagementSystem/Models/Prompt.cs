using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AIPromptManagementSystem.Models
{
    public class Prompt
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Title cannot be empty")]
        [StringLength(200)]
        public string Title { get; set; }

        [StringLength(500)]
        public string Description { get; set; }

        [Required]
        public string CurrentText { get; set; }

        [Required]
        public string Category { get; set; }

        [Required]
        public string AITool { get; set; }

        [Required]
        public string Author { get; set; }

        public int CurrentVersion { get; set; }

        public double AverageRating { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }

        public bool IsArchived { get; set; }

        public virtual ICollection<PromptVersion> Versions { get; set; }
        public virtual ICollection<PromptRating> Ratings { get; set; }
    }
}