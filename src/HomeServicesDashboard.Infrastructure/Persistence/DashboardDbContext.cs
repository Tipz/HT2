using HomeServicesDashboard.Domain.Categories;
using HomeServicesDashboard.Domain.Services;
using Microsoft.EntityFrameworkCore;

namespace HomeServicesDashboard.Infrastructure.Persistence;

public sealed class DashboardDbContext(DbContextOptions<DashboardDbContext> options)
    : DbContext(options)
{
    public DbSet<HomeService> HomeServices => Set<HomeService>();

    public DbSet<Category> Categories => Set<Category>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(DashboardDbContext).Assembly);
    }
}
