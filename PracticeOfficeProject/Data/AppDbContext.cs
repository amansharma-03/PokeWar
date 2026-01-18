using Microsoft.EntityFrameworkCore;
using PracticeOfficeProject.Pages.Models;

namespace PracticeOfficeProject.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Employee> Employees { get; set; }
        public DbSet<Pokemon> Pokemons { get; set; }
    }
}
