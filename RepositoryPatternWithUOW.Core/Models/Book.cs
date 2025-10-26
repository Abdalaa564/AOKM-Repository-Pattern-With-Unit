using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryPatternWithUOW.Core.Models
{
    public class Book
    {
        public int Id { get; set; }

        [Required, MaxLength(250)]
        public string? Title { get; set; }

        [MaxLength(100000)]
        public string? Description { get; set; }     // وصف أو ملخص الكتاب

        [Range(0, 5)]
        public double? Rating { get; set; }

        public DateTime? PublishDate { get; set; }     // تاريخ النشر

        public int? Pages { get; set; }     // عدد الصفحات

        [MaxLength(100)]
        public string? Genre { get; set; }     // تصنيف الكتاب رواية، خيال علمي، دراما

        [MaxLength(150)]
        public string? Publisher { get; set; }     // اسم الناشر 

        public decimal? Price { get; set; }

        [MaxLength(500)]
        public string? CoverImageUrl { get; set; }

        public string? Language { get; set; }     // لغة الكتاب

        public int? StockQuantity { get; set; }     // عدد النسخ المتاحة

        [MaxLength(20)]
        public string? Isbn { get; set; }     // رقم ISBN الدولي

        [MaxLength(10000)]
        public string? Features { get; set; }     // مميزات إضافية حائز على جوائز، نسخة أصلية، طبعة مميزة

        public int AuthorId { get; set; }     // Foreign Key
        public Author? Author { get; set; }     //هي العلاقة مع Book
    }
}
