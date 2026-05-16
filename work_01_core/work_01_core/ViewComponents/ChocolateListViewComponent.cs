using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using work_01_core.Models;

namespace work_01_core.ViewComponents
{
    public class ChocolateListViewComponent : ViewComponent
    {
        private readonly ChocolateDbContext _context;

        public ChocolateListViewComponent (ChocolateDbContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync ()
        {
            var data = await ( from c in _context.Chocolates
                               join cat in _context.Categories on c.CategoryId equals cat.CategoryId
                               join b in _context.Brands on c.BrandId equals b.BrandId
                               select new Chocolate
                               {
                                   ChocolateId = c.ChocolateId,
                                   Name = c.Name,
                                   Price = c.Price,
                                   ManufactureDate = c.ManufactureDate,
                                   IsSugerFree = c.IsSugerFree,
                                   Picture = c.Picture,
                                   CategoryId = c.CategoryId,
                                   BrandId = c.BrandId,
                                   Category = cat,
                                   Brand = b
                               } ).OrderByDescending(x => x.ChocolateId).ToListAsync();

            return View(data);
        }
    }
}
