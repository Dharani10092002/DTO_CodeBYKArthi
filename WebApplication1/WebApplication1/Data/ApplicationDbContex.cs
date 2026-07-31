using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System.Data;
using WebApplication1.Model;


namespace WebApplication1.Data
{
    public class ApplicationDbContex : DbContext

    {
        public ApplicationDbContex(DbContextOptions<ApplicationDbContex> options) : base(options)
        {

        }

        public DbSet<Catogery> category { get; set; }
    
    }
}
