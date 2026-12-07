namespace RejestrSprzetu;

public sealed class MenuKonsolowe(Rejestr rejestr)
{
    public void Uruchom()
    {
        Console.WriteLine("REJESTR SPRZĘTU KOMPUTEROWEGO");
        while (true)
        {
            Console.WriteLine("\n1. Dodaj sprzęt\n2. Wyświetl rejestr\n3. Edytuj wpis\n4. Usuń wpis\n0. Zakończ");
            try
            {
                switch (Wczytaj("Wybór: "))
                {
                    case null:
                    case "0":
                        Console.WriteLine("Koniec pracy.");
                        return;
                    case "1":
                        Dodaj();
                        break;
                    case "2":
                        Wyswietl();
                        break;
                    case "3":
                        Edytuj();
                        break;
                    case "4":
                        Usun();
                        break;
                    default:
                        Console.WriteLine("Wybierz pozycję od 0 do 4.");
                        break;
                }
            }
            catch (Exception blad) when (blad is IOException or UnauthorizedAccessException or ArgumentException or OverflowException)
            {
                Console.WriteLine($"Operacja nie powiodła się. {blad.Message}");
            }
        }
    }

    private void Dodaj()
    {
        string? nazwa = WymaganePole("Nazwa sprzętu: ");
        if (nazwa is null)
            return;
        string? lokalizacja = WymaganePole("Lokalizacja: ");
        if (lokalizacja is null)
            return;
        var wpis = rejestr.Dodaj(nazwa, lokalizacja);
        Console.WriteLine($"Dodano wpis o ID {wpis.Id}.");
    }

    private void Wyswietl()
    {
        var wpisy = rejestr.Lista();
        if (wpisy.Count == 0)
        {
            Console.WriteLine("Rejestr jest pusty.");
            return;
        }

        Console.WriteLine("ID | Nazwa | Lokalizacja");
        foreach (var wpis in wpisy)
            Pokaz(wpis);
    }

    private void Edytuj()
    {
        Sprzet? wpis = WybierzWpis();
        if (wpis is null)
            return;
        Pokaz(wpis);
        Console.WriteLine("Pusty Enter zachowuje dotychczasową wartość.");
        string? nazwa = Wczytaj("Nowa nazwa: ");
        if (nazwa is null)
            return;
        string? lokalizacja = Wczytaj("Nowa lokalizacja: ");
        if (lokalizacja is null)
            return;

        rejestr.Edytuj(wpis, nazwa.Length == 0 ? wpis.Nazwa : nazwa,
            lokalizacja.Length == 0 ? wpis.Lokalizacja : lokalizacja);
        Console.WriteLine($"Zapisano zmiany we wpisie o ID {wpis.Id}.");
    }

    private void Usun()
    {
        Sprzet? wpis = WybierzWpis();
        if (wpis is null)
            return;
        Pokaz(wpis);
        if (!string.Equals(Wczytaj("Usunąć wpis? [t/N]: "), "t", StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("Anulowano usuwanie.");
            return;
        }
        rejestr.Usun(wpis);
        Console.WriteLine($"Usunięto wpis o ID {wpis.Id}.");
    }

    private Sprzet? WybierzWpis()
    {
        string? odpowiedz = Wczytaj("ID wpisu: ");
        if (odpowiedz is null)
            return null;
        if (!int.TryParse(odpowiedz, out int id) || id < 1)
        {
            Console.WriteLine("ID musi być dodatnią liczbą całkowitą.");
            return null;
        }
        var wpis = rejestr.Znajdz(id);
        if (wpis is null)
            Console.WriteLine($"Brak wpisu o ID {id}.");
        return wpis;
    }

    private static void Pokaz(Sprzet wpis) =>
        Console.WriteLine($"{wpis.Id} | {wpis.Nazwa} | {wpis.Lokalizacja}");

    private static string? WymaganePole(string etykieta)
    {
        while (true)
        {
            string? tekst = Wczytaj(etykieta);
            if (tekst != "")
                return tekst;
            Console.WriteLine("To pole jest wymagane.");
        }
    }

    private static string? Wczytaj(string etykieta)
    {
        Console.Write(etykieta);
        return Console.ReadLine()?.Trim();
    }
}
