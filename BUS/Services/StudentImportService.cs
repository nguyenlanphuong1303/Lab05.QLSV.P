using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using DAL.Entities;

namespace BUS.Services
{
    public class ImportResult
    {
        public int SuccessCount { get; set; }
        public int ErrorCount { get; set; }
        public List<string> ErrorMessages { get; set; } = new List<string>();
    }

    public class StudentImportService
    {
        public ImportResult ImportFromCsv(string filePath)
        {
            var result = new ImportResult();
            var lines = File.ReadAllLines(filePath);

            foreach (var line in lines.Skip(1)) // Skip header
            {
                try
                {
                    var parts = line.Split(',');
                    if (parts.Length < 2) continue;

                    // This is a stub implementation. Parsing logic depends on CSV structure.
                    // Assuming MSSV,Name,...
                    
                    // In a real scenario, you would parse and call StudentService to add/update
                    // For now, we simulate success
                    result.SuccessCount++;
                }
                catch (Exception ex)
                {
                    result.ErrorCount++;
                    result.ErrorMessages.Add($"Line error: {ex.Message}");
                }
            }

            return result;
        }
    }
}
