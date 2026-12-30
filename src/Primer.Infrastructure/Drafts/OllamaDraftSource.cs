using System.Net.Http.Json;
using System.Text.Json;
using Primer.Application.Drafts;

namespace Primer.Infrastructure.Drafts;

public sealed class OllamaDraftSource : IAiDraftSource
{
    private readonly HttpClient _http;
    private readonly string _baseUrl;
    private readonly string _model;

    public OllamaDraftSource(HttpClient http, string baseUrl, string model)
    {
        _http = http;
        _baseUrl = baseUrl.TrimEnd('/');
        _model = model;
    }

    public async Task<DraftResult> DraftAsync(DraftRequest request, CancellationToken cancellationToken)
    {
        try
        {
            using var response = await _http.PostAsJsonAsync($"{_baseUrl}/api/generate", new
            {
                model = _model,
                prompt = DraftPrompt.Build(request),
                stream = false
            }, cancellationToken);

            if (!response.IsSuccessStatusCode)
                return new DraftResult(false, null, _model);

            using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync(cancellationToken));
            var body = document.RootElement.GetProperty("response").GetString();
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
