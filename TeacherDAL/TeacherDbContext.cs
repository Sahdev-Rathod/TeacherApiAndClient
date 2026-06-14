using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TeacherDAL.Entities;

namespace TeacherDAL
{
    public class TeacherDbContext : DbContext
    {
        public TeacherDbContext(DbContextOptions<TeacherDbContext> option) : base(option) { }
        public DbSet<Teacher> teachers { get; set; }
    }
}
