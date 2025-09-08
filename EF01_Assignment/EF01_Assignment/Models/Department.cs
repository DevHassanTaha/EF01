using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF01_Assignment.Models
{
    public class Department
    {
        [Key]
        public int ID { get; set; }

        [Required]
        [MaxLength(50)]
        public string Name { get; set; }

        public int Ins_ID { get; set; }

        [DataType(DataType.Date)]
        public DateTime HiringDate { get; set; }
    }
}
