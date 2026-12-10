using System.Text.Json;

namespace YMH219_Translator
{
    public class CeviriServisi
    {
        private const string ApiAdresi = "https://api.mymemory.translated.net/get";
        private static readonly HttpClient _httpClient = new HttpClient();
        public async Task<string> CevirAsync(string metin, Dil kaynakDil, Dil hedefDil)
        {
            string adres = $"{ApiAdresi}?q={Uri.EscapeDataString(metin)}&langpair={kaynakDil.Kod}%7C{hedefDil.Kod}";
            string json = await _httpClient.GetStringAsync(adres);

            CeviriYaniti? yanit = JsonSerializer.Deserialize<CeviriYaniti>(json);

            return yanit?.Veri?.CevrilenMetin ?? "";
        }
    }
}