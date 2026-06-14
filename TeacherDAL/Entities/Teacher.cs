using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TeacherDAL.Entities
{
    [Table("Teacher")]
    public class Teacher
    {
        public int TeacherId { get; set; }
        public string TeacherName { get; set; }
        public string Lastname { get; set; }
        public string Subject { get; set; }
        public int StandardTeach { get; set; }
    }
}
