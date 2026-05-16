using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using work_01_core.Models;
using Microsoft.AspNetCore.Authorization;


namespace work_01_core.Controllers
{
    [Authorize]
    public class ChocolateController : Controller
    {
        private readonly ChocolateDbContext _context;
        private readonly IWebHostEnvironment _env;

        public ChocolateController (ChocolateDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public async Task<IActionResult> Index ()
        {
            ViewBag.Brands = new SelectList(await _context.Brands.ToListAsync(), "BrandId", "BrandName");
            ViewBag.Categories = new SelectList(await _context.Categories.ToListAsync(), "CategoryId", "CategoryName");
            return View();
        }

        public IActionResult GetList ()
        {
            return ViewComponent("ChocolateList");
        }

        [HttpPost]
        public async Task<IActionResult> Upsert (Chocolate chocolate, IFormFile? pictureFile)
        {
            try
            {
                if( pictureFile != null )
                {
                    string folder = Path.Combine(_env.WebRootPath, "Images");
                    if( !Directory.Exists(folder) ) Directory.CreateDirectory(folder);

                    string fileName = Guid.NewGuid().ToString() + "_" + pictureFile.FileName;
                    string filePath = Path.Combine(folder, fileName);
                    using( var stream = new FileStream(filePath, FileMode.Create) )
                    {
                        await pictureFile.CopyToAsync(stream);
                    }
                    chocolate.Picture = fileName;
                }

                if( chocolate.ChocolateId > 0 ) // Update Logic
                {
                    var existing = await _context.Chocolates.Include(x => x.ChocolateItems)
                        .FirstOrDefaultAsync(x => x.ChocolateId == chocolate.ChocolateId);

                    if( existing != null )
                    {
                        existing.Name = chocolate.Name;
                        existing.ManufactureDate = chocolate.ManufactureDate;
                        existing.IsSugerFree = chocolate.IsSugerFree;
                        existing.Price = chocolate.Price;
                        existing.BrandId = chocolate.BrandId;
                        existing.CategoryId = chocolate.CategoryId;
                        if( chocolate.Picture != null ) existing.Picture = chocolate.Picture;

                        _context.ChocolateItems.RemoveRange(existing.ChocolateItems);
                        existing.ChocolateItems = chocolate.ChocolateItems;
                        _context.Update(existing);
                    }
                }
                else // Insert Logic
                {
                    _context.Add(chocolate);
                }

                await _context.SaveChangesAsync();
                return Json(new { success = true });
            }
            catch( Exception ex )
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetChocolate (int id)
        {
            var data = await _context.Chocolates.Include(x => x.ChocolateItems)
                .FirstOrDefaultAsync(x => x.ChocolateId == id);
            return Json(data);
        }
        [HttpGet]
        public async Task<IActionResult> GetChocolates (int id)
        {
            var data = await _context.Chocolates
                                     .Include(x => x.ChocolateItems)
                                     .FirstOrDefaultAsync(x => x.ChocolateId == id);
            if( data == null ) return NotFound();

            return Json(new
            {
                chocolateId = data.ChocolateId,
                name = data.Name,
                price = data.Price,
                manufactureDate = data.ManufactureDate,
                isSugerFree = data.IsSugerFree,
                brandId = data.BrandId,
                categoryId = data.CategoryId,
                picture = data.Picture,
                chocolateItems = data.ChocolateItems.Select(i => new {
                    bacthNumber = i.BacthNumber,
                    quantity = i.Quantity
                }).ToList()
            });
        }

        [HttpPost]
        public async Task<IActionResult> Delete (int id)
        {
            var data = await _context.Chocolates.FindAsync(id);
            if( data != null )
            {
                _context.Chocolates.Remove(data);
                await _context.SaveChangesAsync();
                return Json(new { success = true });
            }
            return Json(new { success = false });
        }
    }
}
