using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF01_Assignment.Models
{
    public class Course
    {
        [Key]
        public int ID { get; set; }

        [Required]
        [Length(10,20)]
        [Column(TypeName = "varchar")]
        public string Name { get; set; }

        [Range(1, 12)]
        public int Duration { get; set; }

        public string Description { get; set; }

        public int Top_ID { get; set; }
    }
}
