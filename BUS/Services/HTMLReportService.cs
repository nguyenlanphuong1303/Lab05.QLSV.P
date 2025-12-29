using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DAL.Entities;

namespace BUS.Services
{
    public class HTMLReportService
    {
        public string GenerateStudentReport(List<Student> students)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("<html><head><style>table { width: 100%; border-collapse: collapse; } th, td { border: 1px solid black; padding: 8px; text-align: left; } th { background-color: #f2f2f2; }</style></head><body>");
            sb.Append("<h2>Danh Sách Sinh Viên</h2>");
            sb.Append("<table><tr><th>MSSV</th><th>Họ Tên</th><th>Khoa</th><th>Điểm TB</th></tr>");

            foreach (var s in students)
            {
                string facultyName = s.Faculty != null ? s.Faculty.FacultyName : "N/A";
                sb.Append($"<tr><td>{s.StudentID}</td><td>{s.FullName}</td><td>{facultyName}</td><td>{s.AverageScore}</td></tr>");
            }

            sb.Append("</table></body></html>");
            return sb.ToString();
        }
    }
}
