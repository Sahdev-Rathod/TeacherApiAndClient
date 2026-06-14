using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TeacherDAL.Entities;
using TeacherViewModel;

namespace TeacherServices.Interfaces
{
    public interface ITeacherServices
    {
        Task<List<TeacherModel>> GetAll();
        Task<TeacherModel> GetTeacherById(int id);
        Task InsertTeacher(TeacherModel teacher);
        Task DeleteTeacherById(int id);
        Task UpdateTeacher(TeacherModel teacher);
    }
}
