using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;

namespace RejestrSprzetu;

public sealed class RepozytoriumJson(string sciezka)
{
    private readonly JsonSerializerOptions opcje = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.Create(UnicodeRanges.BasicLatin, UnicodeRanges.LatinExtendedA)
    };

    // Program zajmuje blokadę na cały czas edycji rejestru.
    public FileStream Zablokuj() =>
        new(sciezka + ".lock", FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);

    public List<Sprzet> Wczytaj()
    {
        try
        {
            using var plik = File.OpenRead(sciezka);
            var wpisy = JsonSerializer.Deserialize<List<Sprzet>>(plik);
            if (wpisy is null || wpisy.Any(wpis => wpis is null) ||
                wpisy.Select(wpis => wpis.Id).Distinct().Count() != wpisy.Count)
                throw new JsonException("Nieprawidłowa lista sprzętu.");
            return wpisy;
        }
        catch (FileNotFoundException)
        {
            return [];
        }
    }

    public void Zapisz(List<Sprzet> wpisy)
    {
        string plikTymczasowy = sciezka + ".tmp";
        try
        {
            using (var plik = File.Create(plikTymczasowy))
            {
                JsonSerializer.Serialize(plik, wpisy, opcje);
                plik.Flush(flushToDisk: true);
            }
            File.Move(plikTymczasowy, sciezka, overwrite: true);
        }
        finally
        {
            File.Delete(plikTymczasowy);
        }
    }
}
