namespace RejestrSprzetu;

public sealed class Rejestr(RepozytoriumJson repozytorium)
{
    private List<Sprzet> wpisy = repozytorium.Wczytaj();

    public IReadOnlyList<Sprzet> Lista() => wpisy.AsReadOnly();

    public Sprzet? Znajdz(int id) => wpisy.Find(wpis => wpis.Id == id);

    public Sprzet Dodaj(string nazwa, string lokalizacja)
    {
        var wpis = new Sprzet(checked(wpisy.Select(s => s.Id).DefaultIfEmpty().Max() + 1),
            nazwa, lokalizacja);
        Zatwierdz([.. wpisy, wpis]);
        return wpis;
    }

    public void Edytuj(Sprzet wpis, string nazwa, string lokalizacja)
    {
        var zmieniony = new Sprzet(wpis.Id, nazwa, lokalizacja);
        Zatwierdz(wpisy.Select(s => s.Id == wpis.Id ? zmieniony : s).ToList());
    }

    public void Usun(Sprzet wpis) =>
        Zatwierdz(wpisy.Where(s => s.Id != wpis.Id).ToList());

    private void Zatwierdz(List<Sprzet> zmiany)
    {
        repozytorium.Zapisz(zmiany);
        wpisy = zmiany;
    }
}
