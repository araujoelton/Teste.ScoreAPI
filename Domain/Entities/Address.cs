namespace Teste.ScoreAPI.Domain.Entities;

public sealed class Address
{
    public string? Street { get; private set; }
    public string? Number { get; private set; }
    public string? Complement { get; private set; }
    public string? ZipCode { get; private set; }
    public string State { get; private set; } = string.Empty;

    private Address()
    {
    }

    public Address(string? street, string? number, string? complement, string? zipCode, string state)
    {
        Street = street;
        Number = number;
        Complement = complement;
        ZipCode = zipCode;
        State = state;
    }
}
