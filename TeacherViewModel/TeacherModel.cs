using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TeacherViewModel
{
    public class TeacherModel
    {
        public int TeacherId { get; set; }
        public string? TeacherName { get; set; }
        public string Lastname { get; set; }
        public string Subject { get; set; }
        public int StandardTeach { get; set; }
    }
}
