using System.ComponentModel.DataAnnotations;

namespace App.Domain.Core.Entities {
    public class Subcategory {
        public int Id { get; set; }
        [MaxLength(20)]
        [Display(Name = "サブカテゴリー名")]
        public string? Name { get; set; }
        [Display(Name = "カテゴリー番号")]
        public short CategoryCode { get; set; }
        [Display(Name = "サブカテゴリー番号")]
        public short SubcategoryCode { get; set; }
        [MaxLength(100)]
        [Display(Name = "サブカテゴリー説明")]
        public string? Description { get; set; }
    }
}
