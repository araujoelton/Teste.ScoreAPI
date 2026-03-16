namespace Teste.ScoreAPI.Domain.Entities;

public sealed class Phone
{
    public string Ddd { get; private set; } = string.Empty;
    public string Number { get; private set; } = string.Empty;

    private Phone()
    {
    }

    public Phone(string ddd, string number)
    {
        Ddd = ddd;
        Number = number;
    }
}
