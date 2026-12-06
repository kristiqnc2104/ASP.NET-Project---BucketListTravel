using System.ComponentModel.DataAnnotations;
using BucketListTravel.Common.Models;
using Microsoft.AspNetCore.Identity;
using static BucketListTravel.Common.EntityValidation;

namespace BucketListTravel.Data.Models
{
    public class Review : ISoftDeletableEntity
    {
        [Key]
        public int Id { get; set; }

        public bool IsDeleted { get; set; }

        [Range(ReviewRatingMinValue, ReviewRatingMaxValue)]
        public int Rating { get; set; }

        [Required]
        [MaxLength(ReviewCommentMaxLength)]
        public string Comment { get; set; } = null!;

        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;

        public int DestinationId { get; set; }

        public virtual Destination Destination { get; set; } = null!;

        [Required]
        public string AuthorId { get; set; } = null!;

        public virtual IdentityUser Author { get; set; } = null!;
    }
}

