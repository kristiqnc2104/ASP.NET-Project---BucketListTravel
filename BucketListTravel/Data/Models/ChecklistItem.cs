using System.ComponentModel.DataAnnotations;
using static BucketListTravel.Common.EntityValidation;

namespace BucketListTravel.Data.Models
{
    public class ChecklistItem
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(ChecklistItemTitleMaxLength)]
        public string Title { get; set; } = null!;

        public bool IsCompleted { get; set; }

        public int BucketListEntryId { get; set; }

        public virtual BucketListEntry BucketListEntry { get; set; } = null!;
    }
}

