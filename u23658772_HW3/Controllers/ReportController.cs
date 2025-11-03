using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Hosting;
using System.Web.Mvc;
using u23658772_HW3.Models;
using System.Data.Entity;
using System.IO;

namespace u23658772_HW3.Controllers
{
    public class ReportController : Controller
    {
        private readonly BikeStoresEntities _context;

        public ReportController()
        {
            _context = new BikeStoresEntities();
        }

        
        public ActionResult Index()
        {
            var reportsPath = HostingEnvironment.MapPath("~/Reports");
            Directory.CreateDirectory(reportsPath);

            var files = Directory.Exists(reportsPath)
                ? Directory.GetFiles(reportsPath).Select(Path.GetFileName)
                : Enumerable.Empty<string>();

            return View(new ReportViewModel { SavedReports = files });
        }

        
        [HttpPost]
        
        public async Task<ActionResult> Generate(string reportType)
        {
            var vm = new ReportViewModel { ReportType = reportType };

            try
            {
                switch (reportType)
                {
                    case "PopularProducts":
                        vm.ReportTitle = "Popular Products Report";
                        vm.ReportData = await _context.order_items
                            .Include(oi => oi.products)
                            .GroupBy(oi => oi.products.product_name)
                            .Select(g => new ReportItem { Key = g.Key, Value = g.Count() })
                            .OrderByDescending(x => x.Value)
                            .Take(10) 
                            .ToListAsync();
                        vm.Description = "Identifies the top 10 most frequently ordered products to manage inventory.";
                        break;


                    case "CustomerPerformance":
                        vm.ReportTitle = "Customer Performance Ranking";
                        vm.ReportData = await _context.orders
                            .Include(o => o.customers)
                            .GroupBy(o => o.customers.first_name + " " + o.customers.last_name)
                            .Select(g => new ReportItem
                            {
                                Key = g.Key,
                                Value = g.Count()
                            })
                            .OrderByDescending(x => x.Value)
                            .Take(5) 
                            .ToListAsync();
                        vm.Description = "Ranks the top 5 customers based on order frequency for loyalty programs.";
                        break;


                    
                    case "StaffPerformance":
                        vm.ReportTitle = "Staff Performance Ranking";
                        vm.ReportData = await _context.orders
                            .Include(o => o.staffs)
                            .GroupBy(o => o.staffs.first_name + " " + o.staffs.last_name)
                            
                            .Select(g => new ReportItem
                            {
                                Key = g.Key,
                                Value = g.Count()
                            })
                            .OrderByDescending(x => x.Value)
                            .ToListAsync();
                        vm.Description = "Ranks staff based on the total number of orders they processed.";
                        break;

                    default:
                        ViewBag.Error = "Unknown report type selected.";
                        return RedirectToAction("Index");
                }

                var reportsPath = HostingEnvironment.MapPath("~/Reports");
                Directory.CreateDirectory(reportsPath);
                vm.SavedReports = Directory.GetFiles(reportsPath).Select(Path.GetFileName);

                return View("Index", vm);
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Error generating report: " + ex.Message;
                return View("Index", new ReportViewModel());
            }
        }

       
        [HttpPost]
       
        public ActionResult SaveReport(string reportName, string reportContent, string description)
        {
            var folder = HostingEnvironment.MapPath("~/Reports");
            Directory.CreateDirectory(folder);
            var path = Path.Combine(folder, $"{reportName}.txt");
            System.IO.File.WriteAllText(path, $"Title: {reportName}\n\nDescription: {description}\n\n{reportContent}");

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
       
        public ActionResult DeleteReport(string fileName)
        {
            var path = HostingEnvironment.MapPath(Path.Combine("~/Reports", fileName));
            if (System.IO.File.Exists(path)) System.IO.File.Delete(path);
            return RedirectToAction(nameof(Index));
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _context.Dispose();
            base.Dispose(disposing);
        }
    }
}