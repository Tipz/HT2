using HomeServicesDashboard.Domain;
using HomeServicesDashboard.Domain.Categories;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HomeServicesDashboard.Infrastructure.Persistence.Configurations;

internal sealed class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.ToTable("Categories");
        builder.HasKey(category => category.Id);

        builder.Property(category => category.Name)
            .HasMaxLength(ModelLimits.CategoryName)
            .IsRequired();
        builder.Property(category => category.NormalizedName)
            .HasMaxLength(ModelLimits.CategoryName)
            .IsRequired();
        builder.HasIndex(category => category.NormalizedName).IsUnique();
    }
}
