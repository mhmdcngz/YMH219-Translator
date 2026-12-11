using System.Text.Json;

namespace YMH219_Translator
{
    public class CeviriServisi
    {
        private const string ApiAdresi = "https://api.mymemory.translated.net/get";
        private static readonly HttpClient _httpClient = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(15)
        };

        public async Task<string> CevirAsync(string metin, Dil kaynakDil, Dil hedefDil)
        {
            string adres = $"{ApiAdresi}?q={Uri.EscapeDataString(metin)}&langpair={kaynakDil.Kod}%7C{hedefDil.Kod}";

            try
            {
                string json = await _httpClient.GetStringAsync(adres);

                CeviriYaniti? yanit = JsonSerializer.Deserialize<CeviriYaniti>(json);
                string? ceviri = yanit?.Veri?.CevrilenMetin;

                if(yanit?.DurumKodu != 200 || string.IsNullOrWhiteSpace(ceviri))
                {
                    throw new CeviriHatasi("Çeviri servisi bu metni çeviremedi. Metni kısaltıp tekrar deneyin.");
                }

                return ceviri;
            }
            catch (HttpRequestException hata) when (hata.StatusCode != null)
            {
                throw new CeviriHatasi($"Çeviri servisi hata döndürdü (kod: {(int)hata.StatusCode}). Daha sonra tekrar deneyin.");
            }
            catch (HttpRequestException)
            {
                throw new CeviriHatasi("Çeviri servisine ulaşılamadı. İnternet bağlantınızı kontrol edin.");
            }
            catch (TaskCanceledException)
            {
                throw new CeviriHatasi("Çeviri servisi zamanında cevap vermedi. Tekrar deneyin.");
            }
            catch (JsonException)
            {
                throw new CeviriHatasi("Çeviri servisinden beklenmeyen bir cevap geldi.");
            }
        }
    }
}