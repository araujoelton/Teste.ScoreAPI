using Microsoft.EntityFrameworkCore;
using Teste.ScoreAPI.Domain.Entities;

namespace Teste.ScoreAPI.Infrastructure.Persistence;

public sealed class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Customer> Customers => Set<Customer>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var customerBuilder = modelBuilder.Entity<Customer>();

        customerBuilder.ToTable("customers");
        customerBuilder.HasKey(customer => customer.Id);

        customerBuilder.Property(customer => customer.Id)
            .HasColumnName("id");

        customerBuilder.Property(customer => customer.Name)
            .HasColumnName("name")
            .HasMaxLength(200);

        customerBuilder.Property(customer => customer.Email)
            .HasColumnName("email")
            .HasMaxLength(200);

        customerBuilder.Property(customer => customer.BirthDate)
            .HasColumnName("birth_date")
            .HasColumnType("date");

        customerBuilder.Property(customer => customer.Cpf)
            .HasColumnName("cpf")
            .HasMaxLength(11)
            .IsRequired();

        customerBuilder.HasIndex(customer => customer.Cpf)
            .IsUnique();

        customerBuilder.Property(customer => customer.AnnualIncome)
            .HasColumnName("annual_income")
            .HasColumnType("numeric(18,2)");

        customerBuilder.OwnsOne(customer => customer.Phone, phoneBuilder =>
        {
            phoneBuilder.Property(phone => phone.Ddd)
                .HasColumnName("phone_ddd")
                .HasMaxLength(3)
                .IsRequired();

            phoneBuilder.Property(phone => phone.Number)
                .HasColumnName("phone_number")
                .HasMaxLength(20)
                .IsRequired();
        });

        customerBuilder.OwnsOne(customer => customer.Address, addressBuilder =>
        {
            addressBuilder.Property(address => address.Street)
                .HasColumnName("address_street")
                .HasMaxLength(200);

            addressBuilder.Property(address => address.Number)
                .HasColumnName("address_number")
                .HasMaxLength(20);

            addressBuilder.Property(address => address.Complement)
                .HasColumnName("address_complement")
                .HasMaxLength(100);

            addressBuilder.Property(address => address.ZipCode)
                .HasColumnName("address_zip_code")
                .HasMaxLength(20);

            addressBuilder.Property(address => address.State)
                .HasColumnName("address_state")
                .HasMaxLength(2)
                .IsRequired();
        });

        customerBuilder.Navigation(customer => customer.Phone).IsRequired();
        customerBuilder.Navigation(customer => customer.Address).IsRequired();

        base.OnModelCreating(modelBuilder);
    }
}
