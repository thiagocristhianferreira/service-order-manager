using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceOrderManager.Domain.Entities;

namespace ServiceOrderManager.Infrastructure.Persistence.Configurations;

public class ServiceOrderConfiguration : IEntityTypeConfiguration<ServiceOrder>
{
    public void Configure(EntityTypeBuilder<ServiceOrder> builder)
    {
        builder.ToTable("service_orders");

        builder.HasKey(o => o.Id);

        // número sequencial amigável, gerado pelo banco (identity)
        builder.Property(o => o.Number)
            .ValueGeneratedOnAdd()
            .UseIdentityByDefaultColumn();
        builder.HasIndex(o => o.Number).IsUnique();

        builder.Property(o => o.Title)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(o => o.Description)
            .IsRequired()
            .HasMaxLength(2000);

        builder.Property(o => o.Status)
            .IsRequired()
            .HasConversion<string>() // grava o status como texto, fica legível no banco
            .HasMaxLength(20);

        builder.Property(o => o.CreatedByUserId).IsRequired();
        builder.Property(o => o.CreatedAt).IsRequired();

        builder.HasOne(o => o.Customer)
            .WithMany()
            .HasForeignKey(o => o.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        // mapeia a coleção de histórico a partir do campo privado _history
        builder.HasMany(o => o.History)
            .WithOne()
            .HasForeignKey(h => h.ServiceOrderId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Metadata
            .FindNavigation(nameof(ServiceOrder.History))!
            .SetPropertyAccessMode(PropertyAccessMode.Field);
    }
}
