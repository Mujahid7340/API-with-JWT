using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Practice_03.Models;
using Practice_03.Models.ViewModels;
using System.Text.Json;

namespace Practice_03.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CustomerController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly IWebHostEnvironment _ev;
        public CustomerController (AppDbContext db, IWebHostEnvironment ev)
        {
            _db = db;
            _ev = ev;
        }

        [HttpGet]
        public async Task<IActionResult> GetCustomers ()
        {
            var customer = await _db.Customers.Include(c => c.ProductList).ThenInclude(c => c.Product).ToListAsync();
            return Ok(customer);
        }

        [HttpPost]
        public async Task<IActionResult> PostCustomers ([FromForm] CustomerVm cm)
        {
            var cust = new Customer
            {
                CustomerName = cm.CustomerName,
                OrderDate = cm.OrderDate,
                IsPaid = cm.IsPaid
            };

            if(cm.PictureFile != null)
            {
                var webroot = _ev.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
                var folder = Path.Combine(webroot, "Images");
                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(cm.PictureFile.FileName);
                var filePath = Path.Combine(folder,fileName);


                using(var stream = new FileStream(filePath, FileMode.Create) )
                {
                    await cm.PictureFile.CopyToAsync(stream);
                }
                cust.Picture = fileName;

                if(!string.IsNullOrEmpty(cm.ProductStringify) )
                {
                    var Pro = JsonSerializer.Deserialize<int[]>(cm.ProductStringify);
                    if( Pro != null )
                    {
                        foreach( var Id in Pro )
                        {
                            cust.ProductList.Add(new ProductList
                            {
                                ProductId = Id,
                            });
                        }
                    }
                }
                _db.Customers.Add(cust);
                await _db.SaveChangesAsync();
            }
            return Ok(cust);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutCustomers (int id, [FromForm] CustomerVm cm)
        {
            var csut = await _db.Customers.Include(c => c.ProductList).FirstOrDefaultAsync(c => c.CustomerId == id);
            if( csut == null ) return NotFound();
            csut.CustomerName = cm.CustomerName;
            csut.OrderDate = cm.OrderDate;
            csut.IsPaid = cm.IsPaid;

            if( cm.PictureFile != null )
            {
                var webroot = _ev.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
                var folder = Path.Combine(webroot, "Images");
                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(cm.PictureFile.FileName);
                var filePath = Path.Combine(folder, fileName);


                using( var stream = new FileStream(filePath, FileMode.Create) )
                {
                    await cm.PictureFile.CopyToAsync(stream);
                }
                csut.Picture = fileName;

                _db.ProductList.RemoveRange(csut.ProductList);

                if( !string.IsNullOrEmpty(cm.ProductStringify) )
                {
                    var Pro = JsonSerializer.Deserialize<int[]>(cm.ProductStringify);
                    if( Pro != null )
                    {
                        foreach( var Id in Pro )
                        {
                            csut.ProductList.Add(new ProductList
                            {
                                ProductId = Id,
                            });
                        }
                    }
                }
                await _db.SaveChangesAsync();
            }
            return Ok(csut);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCustomer(int id)
        {
            var csut = await _db.Customers.Include(c => c.ProductList).FirstOrDefaultAsync(c => c.CustomerId == id);
            if( csut == null ) return NotFound();
            _db.ProductList.RemoveRange(csut.ProductList);
            _db.Customers.Remove(csut);

            await _db.SaveChangesAsync();
            return Ok(new { message = " Data deleted Successfully!!" });
        }
    }
}
