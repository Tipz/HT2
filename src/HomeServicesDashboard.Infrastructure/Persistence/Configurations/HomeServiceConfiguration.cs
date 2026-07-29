using HomeServicesDashboard.Domain;
using HomeServicesDashboard.Domain.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HomeServicesDashboard.Infrastructure.Persistence.Configurations;

internal sealed class HomeServiceConfiguration : IEntityTypeConfiguration<HomeService>
{
    public void Configure(EntityTypeBuilder<HomeService> builder)
    {
        builder.ToTable("HomeServices");
        builder.HasKey(service => service.Id);

        builder.Property(service => service.Name)
            .HasMaxLength(ModelLimits.ServiceName)
            .IsRequired();
        builder.Property(service => service.NormalizedName)
            .HasMaxLength(ModelLimits.ServiceName)
            .IsRequired();
        builder.HasIndex(service => service.NormalizedName).IsUnique();

        builder.Property(service => service.Description)
            .HasMaxLength(ModelLimits.ServiceDescription);

        builder.Property(service => service.Url)
            .HasMaxLength(ModelLimits.ServiceUrl)
            .IsRequired();
        builder.Property(service => service.NormalizedUrl)
            .HasMaxLength(ModelLimits.ServiceUrl)
            .IsRequired();
        builder.HasIndex(service => service.NormalizedUrl).IsUnique();

        builder.Property(service => service.Icon)
            .HasMaxLength(ModelLimits.ServiceIcon);

        builder.Property(service => service.Accent)
            .HasMaxLength(ModelLimits.ServiceAccent)
            .HasDefaultValue(ServiceAccent.Default)
            .IsRequired();

        builder.Property(service => service.CreatedAtUtc).IsRequired();
        builder.Property(service => service.UpdatedAtUtc).IsRequired();

        builder.HasOne(service => service.Category)
            .WithMany()
            .HasForeignKey(service => service.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
