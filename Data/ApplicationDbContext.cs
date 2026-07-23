using Microsoft.EntityFrameworkCore;
using FirstMcvApp.Models;
namespace FirstMcvApp.Data;
public class ApplicationDbContext: DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    :base(options)
    {
        
    }
    public DbSet<Student> Students {get;set;}
}