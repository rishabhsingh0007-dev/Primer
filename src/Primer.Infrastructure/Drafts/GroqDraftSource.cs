using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Primer.Application.Drafts;

namespace Primer.Infrastructure.Drafts;

public sealed class GroqDraftSource : IAiDraftSource
{
    private readonly HttpClient _http;
    private readonly string _apiKey;
    private readonly string _model;

    public GroqDraftSource(HttpClient http, string apiKey, string model)
    {
        _http = http;
        _apiKey = apiKey;
        _model = model;
    }

    public async Task<DraftResult> DraftAsync(DraftRequest request, CancellationToken cancellationToken)
    {
        using var message = new HttpRequestMessage(HttpMethod.Post, "https://api.groq.com/openai/v1/chat/completions");
        message.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);
        message.Content = JsonContent.Create(new
        {
            model = _model,
            messages = new[] { new { role = "user", content = DraftPrompt.Build(request) } }
        });

        try
        {
            using var response = await _http.SendAsync(message, cancellationToken);
            if (!response.IsSuccessStatusCode)
                return new DraftResult(false, null, _model);

            using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync(cancellationToken));
            var body = document.RootElement.GetProperty("choices")[0].GetProperty("message").GetProperty("content").GetString();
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
