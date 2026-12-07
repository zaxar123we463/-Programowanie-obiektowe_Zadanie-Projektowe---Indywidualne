namespace RejestrSprzetu;

public sealed class Sprzet
{
    public int Id { get; }
    public string Nazwa { get; }
    public string Lokalizacja { get; }

    public Sprzet(int id, string nazwa, string lokalizacja)
    {
        if (id < 1)
            throw new ArgumentOutOfRangeException(nameof(id));
        ArgumentException.ThrowIfNullOrWhiteSpace(nazwa);
        ArgumentException.ThrowIfNullOrWhiteSpace(lokalizacja);
        Id = id;
        Nazwa = nazwa.Trim();
        Lokalizacja = lokalizacja.Trim();
    }
}
