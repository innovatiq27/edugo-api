using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using usermanager.Data;
using usermanager.Models;
using usermanager.ViewModels;

namespace usermanager.Services
{
    public class studentService
    {
        private readonly UserManagerDbContext _dbContext;

        public studentService(UserManagerDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<bool> Login(string username, string password)
        {
            // Find the student by name in the database
            var student = await _dbContext.students
                .FirstOrDefaultAsync(s => s.Name == username);

            if (student == null)
            {
                return false; // Student not found
            }

            // Check if the provided password matches one of the passwords in the student's Passwords list
            return student.Passwords.Contains(password);
        }
    }
}
