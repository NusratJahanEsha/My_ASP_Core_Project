using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using work_01_core.Models;

namespace work_01_core.Models
{
    public class Brand
    {
        public int BrandId { get; set; }

        [Required, StringLength(50),Display (Name = "Brand Name")]
        public string BrandName { get; set; } = default!;


        public virtual ICollection<Chocolate> Chocolates { get; set; } = new List<Chocolate>();
    }
    public class Category
    {
        public int CategoryId { get; set; }

        [Required, StringLength(50), Display(Name = "Category Name")]
        public string CategoryName { get; set; } = default!;


        public virtual ICollection<Chocolate> Chocolates { get; set; } = new List<Chocolate>();
    }

    public class Chocolate
    {
        //internal object Category;

        public int ChocolateId { get; set; }
        [Required, StringLength(50), Display(Name = "Chocolate Name")]
        public string Name { get; set; } = default!;

        [Required, Column(TypeName = "date"), Display(Name = "Manufacture Date")]
        public DateTime ManufactureDate { get; set; }
        [Display(Name = "Suger Free?")]
        public bool IsSugerFree { get; set; }
        [Column(TypeName = "money")]
        public decimal Price { get; set; }
        public string Picture { get; set; } = default!;
        [Required, ForeignKey("Brand")]
        public int BrandId { get; set; }
        [Required, ForeignKey("Category")]
        public int CategoryId { get; set; }

        public virtual ICollection<ChocolateItem> ChocolateItems { get; set; } = new List<ChocolateItem>();
        //public object Brand { get; internal set; }
        public virtual Category? Category { get; set; }
        public virtual Brand? Brand { get; set; }
    }
    public class ChocolateItem
    {
        public int ChocolateItemId { get; set; }
        [Required, StringLength(50), Display(Name = "Bacth Number")]
        public string BacthNumber { get; set; } = default!;

        [Required]
        public int Quantity { get; set; } = default!;

        [Required, ForeignKey("Chocolate")]
        public int ChocolateId { get; set; }
        public virtual Chocolate? Chocolate { get; set; }
    }
}
       
    public class ChocolateDbContext : DbContext
    {
        public ChocolateDbContext(DbContextOptions<ChocolateDbContext> options) : base(options)
        {

        }

        public DbSet<Brand> Brands { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Chocolate> Chocolates { get; set; }
        public DbSet<ChocolateItem> ChocolateItems { get; set; }
    }

