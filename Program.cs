using System.Text;
using System.Text.Json;

namespace RejestrSprzetu;

internal static class Program
{
    private static int Main()
    {
        Console.InputEncoding = Encoding.UTF8;
        Console.OutputEncoding = Encoding.UTF8;
        var repozytorium = new RepozytoriumJson(Path.GetFullPath("sprzet.json"));

        try
        {
            using var blokada = repozytorium.Zablokuj();
            var rejestr = new Rejestr(repozytorium);
            new MenuKonsolowe(rejestr).Uruchom();
            return 0;
        }
        catch (Exception blad) when (blad is IOException or UnauthorizedAccessException or JsonException or ArgumentException)
        {
            Console.Error.WriteLine($"Nie można otworzyć rejestru. {blad.Message}");
            return 1;
        }
    }
}
