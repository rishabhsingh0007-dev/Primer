using System.Net.Http.Json;
using System.Text.Json;
using Primer.Application.Drafts;

namespace Primer.Infrastructure.Drafts;

public sealed class GeminiDraftSource : IAiDraftSource
{
    private readonly HttpClient _http;
    private readonly string _apiKey;
    private readonly string _model;

    public GeminiDraftSource(HttpClient http, string apiKey, string model)
    {
        _http = http;
        _apiKey = apiKey;
        _model = model;
    }

    public async Task<DraftResult> DraftAsync(DraftRequest request, CancellationToken cancellationToken)
    {
        var url = $"https://generativelanguage.googleapis.com/v1beta/models/{_model}:generateContent?key={_apiKey}";
        try
        {
            using var response = await _http.PostAsJsonAsync(url, new
            {
                contents = new[] { new { parts = new[] { new { text = DraftPrompt.Build(request) } } } }
            }, cancellationToken);

            if (!response.IsSuccessStatusCode)
                return new DraftResult(false, null, _model);

            using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync(cancellationToken));
            var body = document.RootElement
                .GetProperty("candidates")[0]
                .GetProperty("content")
                .GetProperty("parts")[0]
                .GetProperty("text")
                .GetString();

            return string.IsNullOrWhiteSpace(body)
                ? new DraftResult(false, null, _model)
                : new DraftResult(true, body.Trim(), _model);
        }
        catch (Exception) when (!cancellationToken.IsCancellationRequested)
        {
            return new DraftResult(false, null, _model);
        }
    }
}
