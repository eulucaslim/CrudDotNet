using CrudDotNet.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace CrudDotNet.Data;

public class AppDbContext : DbContext
{

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<ProductModel> Products { get; set; }

}