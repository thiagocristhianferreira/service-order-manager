using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceOrderManager.Domain.Entities;

namespace ServiceOrderManager.Infrastructure.Persistence.Configurations;

public class ServiceOrderHistoryConfiguration : IEntityTypeConfiguration<ServiceOrderHistory>
{
    public void Configure(EntityTypeBuilder<ServiceOrderHistory> builder)
    {
        builder.ToTable("service_order_histories");

        builder.HasKey(h => h.Id);

        builder.Property(h => h.OldStatus)
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(h => h.NewStatus)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(h => h.Comment)
            .HasMaxLength(500);

        builder.Property(h => h.ChangedByUserId).IsRequired();
        builder.Property(h => h.ChangedAt).IsRequired();

        builder.HasIndex(h => h.ServiceOrderId);
    }
}
