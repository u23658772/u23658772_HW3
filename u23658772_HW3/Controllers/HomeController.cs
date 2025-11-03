using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using u23658772_HW3.Models;
using System.Data.Entity;

namespace u23658772_HW3.Controllers
{
    public class HomeController : Controller
    {
        private readonly BikeStoresEntities _context;

        
        public HomeController()
        {
            _context = new BikeStoresEntities();
        }

        
        public HomeController(BikeStoresEntities context)
        {
            _context = context;
        }

      
        public async Task<ActionResult> Index(int? brandId, int? categoryId)
        {
            var productsQuery = _context.products
                .Include(p => p.brands)
                .Include(p => p.categories)
                .AsQueryable();

            if (brandId.HasValue)
                productsQuery = productsQuery.Where(p => p.brand_id == brandId.Value);
            if (categoryId.HasValue)
                productsQuery = productsQuery.Where(p => p.category_id == categoryId.Value);

            var vm = new HomeViewModel
            {
                Staffs = await _context.staffs.Include(s => s.stores).Include(s => s.staffs2).ToListAsync(),
                Customers = await _context.customers.ToListAsync(),
                Products = await productsQuery.ToListAsync(),
                Brands = await _context.brands.ToListAsync(),
                Categories = await _context.categories.ToListAsync(),
                SelectedBrandId = brandId,
                SelectedCategoryId = categoryId
            };

            return View(vm);
        }

        
        [HttpPost]
        
        public async Task<ActionResult> CreateStaff([Bind(Include = "first_name,last_name,email,phone,store_id,active,manager_id")] staffs staff)
        {
            if (ModelState.IsValid)
            {
                _context.staffs.Add(staff);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        
        [HttpPost]
        
        public async Task<ActionResult> CreateCustomer([Bind(Include = "first_name,last_name,email,phone,street,city,state,zip_code")] customers customer)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _context.customers.Add(customer);
                    await _context.SaveChangesAsync();
                }
                catch (System.Data.Entity.Validation.DbEntityValidationException ex)
                {
                    foreach (var eve in ex.EntityValidationErrors)
                    {
                        System.Diagnostics.Debug.WriteLine(
                            $"Entity of type {eve.Entry.Entity.GetType().Name} in state {eve.Entry.State} has the following validation errors:");

                        foreach (var ve in eve.ValidationErrors)
                        {
                            System.Diagnostics.Debug.WriteLine($"- Property: {ve.PropertyName}, Error: {ve.ErrorMessage}");
                        }
                    }

                    
                    throw new Exception(string.Join("; ",
                        ex.EntityValidationErrors.SelectMany(eve => eve.ValidationErrors)
                                                 .Select(ve => ve.PropertyName + ": " + ve.ErrorMessage)));
                }

            }
            return RedirectToAction(nameof(Index));
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _context.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}