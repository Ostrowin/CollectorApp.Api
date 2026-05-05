using Microsoft.EntityFrameworkCore;
using CollectorApp.Api.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace CollectorApp.Api.Data;

public class AppDbContext : IdentityDbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Barcode> Barcodes { get; set; }
}
