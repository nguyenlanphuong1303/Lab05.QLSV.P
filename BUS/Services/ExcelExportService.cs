using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using DAL.Entities;

namespace BUS.Services
{
    public class ExcelExportService
    {
        public void ExportToCsv(List<Student> students, string filePath)
        {
            var sb = new StringBuilder();
            sb.AppendLine("MSSV,HoTen,Khoa,DiemTB,ChuyenNganh");

            foreach (var s in students)
            {
                var facultyName = s.Faculty != null ? s.Faculty.FacultyName : "";
                var majorName = s.Major != null ? s.Major.Name : "";
                sb.AppendLine($"{s.StudentID},{s.FullName},{facultyName},{s.AverageScore},{majorName}");
            }

            File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);
        }
    }
}
