using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace TranslatorApp
{
    public record DilSecenegi(string Ad, string Kod)
    {
        public override string ToString() => $"{Ad} ({Kod})";
    }

    public class CeviriKaydi
    {
        public DateTime Tarih { get; set; } = DateTime.Now;
        public string KaynakDil { get; set; } = string.Empty;
        public string HedefDil { get; set; } = string.Empty;
        public string KaynakMetin { get; set; } = string.Empty;
        public string CevrilenMetin { get; set; } = string.Empty;

        public override string ToString()
            => $"[{Tarih:HH:mm:ss}] ({KaynakDil} -> {HedefDil}) {KaynakMetin}  ==>  {CevrilenMetin}";
    }

    public class CeviriServisi : IDisposable
    {
        private readonly HttpClient _httpClient;

        public static IReadOnlyList<DilSecenegi> VarsayilanDiller { get; } = new List<DilSecenegi>
        {
            new("Türkçe", "tr"),
            new("İngilizce", "en"),
            new("Almanca", "de"),
            new("Fransızca", "fr"),
            new("İspanyolca", "es"),
            new("İtalyanca", "it"),
            new("Arapça", "ar"),
            new("Rusça", "ru"),
            new("Japonca", "ja")
        };

        public CeviriServisi()
        {
            _httpClient = new HttpClient
            {
                Timeout = TimeSpan.FromSeconds(15)
            };
            _httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("YMH219-Translator/1.0");
        }

        public async Task<string> CevirAsync(
            string metin,
            string kaynakDilKodu,
            string hedefDilKodu,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(metin))
                throw new ArgumentException("Lütfen çevrilecek bir metin girin.");

            if (string.IsNullOrWhiteSpace(kaynakDilKodu) || string.IsNullOrWhiteSpace(hedefDilKodu))
                throw new ArgumentException("Kaynak ve hedef dil seçilmelidir.");

            if (string.Equals(kaynakDilKodu, hedefDilKodu, StringComparison.OrdinalIgnoreCase))
                return metin.Trim();

            string encodedText = Uri.EscapeDataString(metin.Trim());
            string langPair = Uri.EscapeDataString($"{kaynakDilKodu.Trim()}|{hedefDilKodu.Trim()}");
            string url = $"https://api.mymemory.translated.net/get?q={encodedText}&langpair={langPair}";

            HttpResponseMessage response;
            try
            {
                response = await _httpClient.GetAsync(url, cancellationToken).ConfigureAwait(false);
            }
            catch (HttpRequestException ex)
            {
                throw new InvalidOperationException(
                    "İnternet bağlantısı veya çeviri servisine erişim sağlanamadı. Bağlantınızı kontrol edip tekrar deneyin.",
                    ex);
            }
            catch (TaskCanceledException ex) when (!cancellationToken.IsCancellationRequested)
            {
                throw new TimeoutException("Çeviri servisi zaman aşımına uğradı. Lütfen tekrar deneyin.", ex);
            }

            if (!response.IsSuccessStatusCode)
            {
                throw new InvalidOperationException(
                    $"Çeviri servisi hata döndürdü (HTTP {(int)response.StatusCode}).");
            }

            string json = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
            return JsonCevirisiniCozumle(json);
        }

        private static string JsonCevirisiniCozumle(string json)
        {
            try
            {
                using JsonDocument doc = JsonDocument.Parse(json);
                JsonElement root = doc.RootElement;

                if (root.TryGetProperty("responseStatus", out JsonElement statusEl) &&
                    statusEl.ValueKind == JsonValueKind.Number &&
                    statusEl.GetInt32() >= 400)
                {
                    string detay = root.TryGetProperty("responseDetails", out JsonElement detEl)
                        ? detEl.ToString()
                        : "Servis hatası oluştu.";
                    throw new InvalidOperationException($"Çeviri API hatası: {detay}");
                }

                if (root.TryGetProperty("responseData", out JsonElement dataEl) &&
                    dataEl.TryGetProperty("translatedText", out JsonElement textEl))
                {
                    string? ceviri = textEl.GetString();
                    if (!string.IsNullOrWhiteSpace(ceviri))
                        return ceviri.Trim();
                }

                throw new JsonException("API cevabında beklenen 'translatedText' alanı bulunamadı.");
            }
            catch (JsonException ex)
            {
                throw new InvalidOperationException("Servisten dönen JSON verisi çözümlenemedi.", ex);
            }
        }

        public void Dispose()
        {
            _httpClient.Dispose();
        }
    }
}