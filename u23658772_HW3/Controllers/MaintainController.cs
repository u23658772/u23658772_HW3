using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using u23658772_HW3.Models;
using System.Data.Entity;
using System.Net;

namespace u23658772_HW3.Controllers
{
    public class MaintainController : Controller
    {
        private readonly BikeStoresEntities _context;

        
        public MaintainController()
        {
            _context = new BikeStoresEntities();
        }

        
        public MaintainController(BikeStoresEntities context)
        {
            _context = context;
        }

        
        public async Task<ActionResult> Index()
        {
            var vm = new MaintainViewModel
            {
                Staffs = await _context.staffs.Include(s => s.stores).Include(s => s.staffs2).ToListAsync(),
                Customers = await _context.customers.ToListAsync(),
                Products = await _context.products.Include(p => p.brands).Include(p => p.categories).ToListAsync(),
                Brands = await _context.brands.ToListAsync(),
                Categories = await _context.categories.ToListAsync(),
                Stores = await _context.stores.ToListAsync()
            };

            return View(vm);
        }

      
        [HttpPost]
      
        public async Task<ActionResult> EditStaff([Bind(Include = "staff_id,first_name,last_name,email,phone,store_id,active,manager_id")] staffs staff)
        {
            if (ModelState.IsValid)
            {
                _context.Entry(staff).State = EntityState.Modified;
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
        }

        [HttpPost]
        
        public async Task<ActionResult> DeleteStaff(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var s = await _context.staffs.FindAsync(id);

            if (s != null)
            {
                _context.staffs.Remove(s);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

    
        [HttpPost]
        
        public async Task<ActionResult> EditCustomer([Bind(Include = "customer_id,first_name,last_name,email,phone,street,city,state,zip_code")] customers customer)
        {
            if (ModelState.IsValid)
            {
                _context.Entry(customer).State = EntityState.Modified;
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
        }

        [HttpPost]
        
        public async Task<ActionResult> DeleteCustomer(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var c = await _context.customers.FindAsync(id);

            if (c != null)
            {
                _context.customers.Remove(c);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        
        public async Task<ActionResult> EditProduct(
        [Bind(Include = "product_id,product_name,brand_id,category_id,model_year,list_price")] products product,
        HttpPostedFileBase ImageFile)
        {
            if (!ModelState.IsValid)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var existingProduct = await _context.products.FindAsync(product.product_id);
            if (existingProduct == null)
                return HttpNotFound();

            
            existingProduct.product_name = product.product_name;
            existingProduct.brand_id = product.brand_id;
            existingProduct.category_id = product.category_id;
            existingProduct.model_year = product.model_year;
            existingProduct.list_price = product.list_price;

            
            if (ImageFile != null && ImageFile.ContentLength > 0)
            {
                var fileName = System.IO.Path.GetFileName(ImageFile.FileName);
                var path = System.IO.Path.Combine(Server.MapPath("~/Images/"), fileName);
                ImageFile.SaveAs(path);
                existingProduct.Image = "/Images/" + fileName;
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }


        [HttpPost]
        
        public async Task<ActionResult> DeleteProduct(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var p = await _context.products.FindAsync(id);

            if (p != null)
            {
                _context.products.Remove(p);
                await _context.SaveChangesAsync();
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