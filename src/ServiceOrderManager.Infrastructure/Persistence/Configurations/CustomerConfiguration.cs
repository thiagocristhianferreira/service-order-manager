using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceOrderManager.Domain.Entities;

namespace ServiceOrderManager.Infrastructure.Persistence.Configurations;

public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.ToTable("customers");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Name)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(c => c.Email)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(c => c.Phone)
            .HasMaxLength(20);

        builder.Property(c => c.Document)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(c => c.CreatedAt).IsRequired();

        // não deixa cadastrar dois clientes com o mesmo CPF/CNPJ
        builder.HasIndex(c => c.Document).IsUnique();
    }
}
