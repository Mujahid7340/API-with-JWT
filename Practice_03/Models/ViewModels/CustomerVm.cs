using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Practice_03.Models.ViewModels
{
    public class CustomerVm
    {
        public int CustomerId { get; set; }
        [Required, StringLength(50)]
        public string CustomerName { get; set; } = default!;
        [Required, Column(TypeName = "date")]
        public DateTime OrderDate { get; set; }
        [StringLength(50)]
        public string? Picture { get; set; } = default!;
        public IFormFile? PictureFile { get; set; }
        public bool IsPaid { get; set; }
        public string? ProductStringify { get; set; }
    }
}
