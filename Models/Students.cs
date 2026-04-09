using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace projectweb.Models
{
    public class Student
    {
        [Key]
        public int StudentId { get; set; }
        [Required]
        [StringLength(200)]
        public string FullName { get; set; }
        [Required]
        [StringLength(20)]
        public string NationalId { get; set; }
        [Required]
        [Range(1, 4, ErrorMessage = "يجب اختيار سنة دراسية صحيحة")]
        public int AcademicYear { get; set; }
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "يجب إدخال رقم مقعد صحيح")]
        public int SeatNumber { get; set; }

        public int? CommitteeId { get; set; }
        [ForeignKey("CommitteeId")]
        [ValidateNever]
        public virtual Committee? Committee { get; set; }

        [ValidateNever]
        public virtual ICollection<Relative>? Relatives { get; set; }

        [ValidateNever]
        public virtual ICollection<Account>? Accounts { get; set; }
    }

}
