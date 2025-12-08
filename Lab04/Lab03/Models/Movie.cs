using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lab03.Models
{
    public class Movie
    {
        public int Id { get; set; }
        
        [StringLength(60, MinimumLength = 3, ErrorMessage = "Tiêu đề phải từ 3 đến 60 ký tự")]
        [Required(ErrorMessage = "Tiêu đề là bắt buộc")]
        [Display(Name = "Tiêu đề")]
        public string? Title { get; set; }
        
        [Display(Name = "Ngày phát hành")]
        [DataType(DataType.Date)]
        public DateTime ReleaseDate { get; set; }
        
        [Range(1, 100, ErrorMessage = "Giá phải từ 1 đến 100")]
        [DataType(DataType.Currency)]
        [Column(TypeName = "decimal(18, 2)")]
        [Display(Name = "Giá")]
        public decimal Price { get; set; }
        
        [RegularExpression(@"^[A-Z]+[a-zA-Z\s]*$", ErrorMessage = "Thể loại phải bắt đầu bằng chữ hoa")]
        [Required(ErrorMessage = "Thể loại là bắt buộc")]
        [StringLength(30, ErrorMessage = "Thể loại không được vượt quá 30 ký tự")]
        [Display(Name = "Thể loại")]
        public string? Genre { get; set; }
        
        [RegularExpression(@"^[A-Z]+[a-zA-Z0-9\s\-]*$", ErrorMessage = "Đánh giá phải bắt đầu bằng chữ hoa")]
        [Required(ErrorMessage = "Đánh giá là bắt buộc")]
        [StringLength(5, ErrorMessage = "Đánh giá không được vượt quá 5 ký tự")]
        [Display(Name = "Đánh giá")]
        public string? Rating { get; set; }

        // Foreign key to Category
        [Display(Name = "Danh mục")]
        public int? CategoryId { get; set; }

        // Navigation property
        [ForeignKey("CategoryId")]
        public Category? Category { get; set; }

        // Navigation property for Tickets
        public ICollection<Ticket>? Tickets { get; set; }
    }
}
