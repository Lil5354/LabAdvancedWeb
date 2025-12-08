using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lab03.Models
{
    public class Ticket
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Phim là bắt buộc")]
        [Display(Name = "Phim")]
        public int MovieId { get; set; }

        [Required(ErrorMessage = "Khách hàng là bắt buộc")]
        [Display(Name = "Khách hàng")]
        public int CustomerId { get; set; }

        [Required(ErrorMessage = "Số lượng là bắt buộc")]
        [Range(1, 10, ErrorMessage = "Số lượng phải từ 1 đến 10")]
        [Display(Name = "Số lượng")]
        public int Quantity { get; set; }

        [Required(ErrorMessage = "Giá là bắt buộc")]
        [Range(0.01, 1000000, ErrorMessage = "Giá phải lớn hơn 0")]
        [DataType(DataType.Currency)]
        [Column(TypeName = "decimal(18, 2)")]
        [Display(Name = "Giá")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Ngày mua là bắt buộc")]
        [DataType(DataType.Date)]
        [Display(Name = "Ngày mua")]
        public DateTime PurchaseDate { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "Trạng thái là bắt buộc")]
        [StringLength(50, ErrorMessage = "Trạng thái không được vượt quá 50 ký tự")]
        [Display(Name = "Trạng thái")]
        public string Status { get; set; } = "Active";

        // Navigation properties
        [ForeignKey("MovieId")]
        public Movie? Movie { get; set; }

        [ForeignKey("CustomerId")]
        public Customer? Customer { get; set; }
    }
}

