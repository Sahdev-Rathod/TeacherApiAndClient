using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TeacherDAL.Entities;
using TeacherRepositories.Interfaces;
using TeacherServices.Interfaces;
using TeacherViewModel;

namespace TeacherServices.Implemanatations
{
    public class TeacherServices : ITeacherServices
    {
        private readonly ITeacherRepository _repo;

        public TeacherServices(ITeacherRepository repo)
        {
            _repo = repo;
        }

        public async Task DeleteTeacherById(int id)
        {
            await _repo.DeleteTeacherById(id);
        }

        public async Task<List<TeacherModel>> GetAll()
        {
            var teachers =  await _repo.GetAll();

            return teachers.Select(s => new TeacherModel()
            {
                TeacherName = s.TeacherName,
                Lastname = s.Lastname,
                Subject = s.Subject,
                StandardTeach = s.StandardTeach,
            }).ToList();
        }

        public async Task<TeacherModel> GetTeacherById(int id)
        {
           var result = await _repo.GetTeacherById(id);

            return new TeacherModel()
            {
                TeacherName = result.TeacherName,
                Lastname = result.Lastname,
                Subject = result.Subject,
                StandardTeach = result.StandardTeach,
            };
        }

        public async Task InsertTeacher(TeacherModel teacher)
        {
            Teacher teacher1 = new Teacher()
            {
                TeacherName = teacher.TeacherName,
                Lastname = teacher.Lastname,
                Subject = teacher.Subject,
                StandardTeach = teacher.StandardTeach,
            };

            await _repo.InsertTeacher(teacher1);
        }

        public async Task UpdateTeacher(TeacherModel teacher)
        {
            Teacher teacherEntity = new Teacher()
            {
                TeacherId = teacher.TeacherId,
                TeacherName = teacher.TeacherName,
                Lastname = teacher.Lastname,
                Subject = teacher.Subject,
                StandardTeach = teacher.StandardTeach
            };

            await _repo.UpdateTeacher(teacherEntity);
        }
    }
}
