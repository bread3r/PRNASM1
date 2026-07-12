using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace Scientific.WebAppMVC.LuanNTK.ViewModels
{
    public class TrendRecordFormViewModel : IValidatableObject
    {
        public int? TrendId { get; set; }

        [Display(Name = "Keyword")]
        public int? KeywordId { get; set; }

        [Display(Name = "Topic")]
        public int? TopicId { get; set; }

        [Required(ErrorMessage = "Record year is required.")]
        [Range(2000, 2100, ErrorMessage = "Year must be between 2000 and 2100.")]
        [Display(Name = "Record year")]
        public int RecordYear { get; set; } = DateTime.Now.Year;

        [Range(1, 12, ErrorMessage = "Month must be between 1 and 12.")]
        [Display(Name = "Record month")]
        public int? RecordMonth { get; set; }

        [Required(ErrorMessage = "Paper count is required.")]
        [Range(0, int.MaxValue, ErrorMessage = "Paper count cannot be negative.")]
        [Display(Name = "Paper count")]
        public int PaperCount { get; set; }

        [Required(ErrorMessage = "Citation count is required.")]
        [Range(0, int.MaxValue, ErrorMessage = "Citation count cannot be negative.")]
        [Display(Name = "Citation count")]
        public int CitationCount { get; set; }

        [Range(typeof(decimal), "-100000", "100000", ErrorMessage = "Growth rate is out of range.")]
        [Display(Name = "Growth rate (%)")]
        public decimal? GrowthRate { get; set; }

        [Range(typeof(decimal), "0", "100000", ErrorMessage = "Trend score is out of range.")]
        [Display(Name = "Trend score")]
        public decimal? TrendScore { get; set; }

        public List<SelectListItem> KeywordOptions { get; set; } = new();
        public List<SelectListItem> TopicOptions { get; set; } = new();

        /// <summary>
        /// Một TrendRecord phải gắn với ít nhất 1 Keyword hoặc 1 Topic.
        /// </summary>
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (KeywordId == null && TopicId == null)
            {
                yield return new ValidationResult(
                    "You must select at least a Keyword or a Topic.",
                    new[] { nameof(KeywordId), nameof(TopicId) });
            }
        }
    }
}
