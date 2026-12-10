using System.Text.Json.Serialization;

namespace YMH219_Translator
{
    public class CeviriYaniti
    {
        [JsonPropertyName("responseData")]
        public CeviriVerisi? Veri { get; set; }

        [JsonPropertyName("responseStatus")]
        [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)]
        public int DurumKodu { get; set; }
    }

    public class CeviriVerisi
    {
        [JsonPropertyName("translatedText")]
        public string? CevrilenMetin { get; set; }
    }
}