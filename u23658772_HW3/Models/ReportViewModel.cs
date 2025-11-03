using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace u23658772_HW3.Models
{
    public class ReportViewModel
    {
        public string ReportTitle { get; set; }
        public string ReportType { get; set; }
        public IEnumerable<ReportItem> ReportData { get; set; }
        public IEnumerable<string> SavedReports { get; set; } // List of files for the Archive
        public string SelectedReportFile { get; set; }
        public string Description { get; set; } // Report description for display and saving
    }

    public class ReportItem
    {
        public string Key { get; set; }          // e.g., Product Name, Customer Name
        public string SubKey { get; set; }       // optional: Staff, Category, etc.
        public int Value { get; set; }           // numeric value (e.g., count, quantity)
        public DateTime? Date { get; set; }      // optional date (for frequency reports)
    }
}