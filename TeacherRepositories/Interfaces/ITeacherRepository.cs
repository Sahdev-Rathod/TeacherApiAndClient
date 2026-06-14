using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TeacherDAL.Entities;

namespace TeacherRepositories.Interfaces
{
    public interface ITeacherRepository
    {
        Task<List<Teacher>> GetAll();
        Task<Teacher> GetTeacherById(int id);
        Task InsertTeacher(Teacher teacher);
        Task DeleteTeacherById(int id);
        Task UpdateTeacher(Teacher teacher);
    }
}
