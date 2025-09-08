using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF01_Demo.Models
{
    //[Table("Employeetable")]


    public class Employee
    {
        public int Id { get; set; }
        [Column(TypeName = "varchar")]
        [MaxLength(10)]
        [StringLength(10,MinimumLength = 5 ,ErrorMessage = "")]
        [Length(10,5)]
        public string? Name { get; set; }
        [Required]
        [DataType(DataType.Currency)]
        [DefaultValue(5000)]
        public decimal Salary { get; set; }
        [Range(18, 60)]
        [AllowedValues(24, 45, 67, 54)]
        [DeniedValues(40, 90)]
        public int Age { get; set; }        
        [EmailAddress]
        public string Email { get; set; }
        [NotMapped]
        public int Test { get; set; }
        [DataType(DataType.Password)]
        public string Password { get; set; }
        public string Address { get; set; }
    }
}
