using Microsoft.EntityFrameworkCore;
using MyMVC.Models;

namespace MyMVC.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)//Primary constructor
    {
        //public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)  //General constructor
        //{
        //}
        public DbSet<User> Users { get; set; }
        public DbSet<Products> Products { get; set; }
    }
}

