namespace Teste.ScoreAPI.Domain.Entities;

public sealed class Customer
{
    public Guid Id { get; private set; }
    public string? Name { get; private set; }
    public string? Email { get; private set; }
    public DateOnly BirthDate { get; private set; }
    public Phone Phone { get; private set; } = default!;
    public string Cpf { get; private set; } = string.Empty;
    public Address Address { get; private set; } = default!;
    public decimal AnnualIncome { get; private set; }

    private Customer()
    {
    }

    public Customer(
        Guid id,
        string? name,
        string? email,
        DateOnly birthDate,
        Phone phone,
        string cpf,
        Address address,
        decimal annualIncome)
    {
        Id = id;
        Name = name;
        Email = email;
        BirthDate = birthDate;
        Phone = phone;
        Cpf = cpf;
        Address = address;
        AnnualIncome = annualIncome;
    }
}
