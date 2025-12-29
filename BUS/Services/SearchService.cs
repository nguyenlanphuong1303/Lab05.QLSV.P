using System;
using System.Collections.Generic;
using System.Linq;
using System.Data.Entity;
using DAL.Entities;

namespace BUS.Services
{
    public class SearchService
    {
        public List<Student> Search(string studentID, string fullName, int? facultyID)
        {
            using (StudentModel context = new StudentModel())
            {
                var query = context.Students.Include(s => s.Faculty).Include(s => s.Major).AsQueryable();

                if (!string.IsNullOrEmpty(studentID))
                {
                    query = query.Where(s => s.StudentID.Contains(studentID));
                }

                if (!string.IsNullOrEmpty(fullName))
                {
                    query = query.Where(s => s.FullName.Contains(fullName));
                }

                if (facultyID.HasValue)
                {
                    query = query.Where(s => s.FacultyID == facultyID.Value);
                }

                return query.ToList();
            }
        }
    }
}
