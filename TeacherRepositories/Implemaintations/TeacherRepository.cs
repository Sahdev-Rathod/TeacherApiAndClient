using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TeacherDAL;
using TeacherDAL.Entities;
using TeacherRepositories.Interfaces;

namespace TeacherRepositories.Implemaintations
{
    public class TeacherRepository : ITeacherRepository
    {
        private readonly TeacherDbContext _context;

        public TeacherRepository(TeacherDbContext context)
        {
            _context = context;
        }

        public async Task DeleteTeacherById(int id)
        {
            var teacherid = await _context.teachers.FindAsync(id);

            if(teacherid != null)
            {
                _context.teachers.Remove(teacherid);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<Teacher>> GetAll()
        {
            return await _context.teachers.ToListAsync();
        }

        public async Task<Teacher> GetTeacherById(int id)
        {
            return await _context.teachers.FindAsync(id);
        }

        public async Task InsertTeacher(Teacher teacher)
        {
            if(teacher != null)
            {
                await _context.teachers.AddAsync(teacher);
                await _context.SaveChangesAsync();
            }
        }

        public async Task UpdateTeacher(Teacher teacher)
        {
            var existingTeacher = await _context.teachers.FindAsync(teacher.TeacherId);

            if (existingTeacher != null)
            {
                existingTeacher.TeacherName = teacher.TeacherName;
                existingTeacher.Lastname = teacher.Lastname;
                existingTeacher.Subject = teacher.Subject;
                existingTeacher.StandardTeach = teacher.StandardTeach;

                await _context.SaveChangesAsync();
            }
        }
    }
}
