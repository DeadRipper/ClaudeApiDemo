using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using ClaudeApiDemo.LlmManager;
using ClaudeApiDemo.Models;
using ClaudeApiDemo.Models.ClaudeModel;
using ClaudeApiDemo.Models.LlmModel;
using ClaudeApiDemo.Models.LlmModel.ChatModel;
using ClaudeApiDemo.Models.LlmModel.ClassifyModel;
using ClaudeApiDemo.Models.LlmModel.SummarizeModel;
using ClaudeApiDemo.Options;
using Microsoft.Extensions.Options;

namespace ClaudeApiDemo.Services;

public class ClaudeProvider : ILlmProvider
{
    private readonly ProviderOptions _providerOptions;
    private readonly HttpClient _http;
    private readonly ILogger<ClaudeProvider> _logger;
    private static readonly JsonSerializerOptions _json = new()
    {
        PropertyNamingPolicy        = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition      = JsonIgnoreCondition.WhenWritingNull,
    };
    private readonly string? _providerName;

    public ClaudeProvider(HttpClient http, IOptions<LlmOptions> llmOptions, ILogger<ClaudeProvider> logger)
    {
        _http   = http;
        _logger = logger;

        if (!llmOptions.Value.Providers.TryGetValue("Claude", out var cfg) || string.IsNullOrWhiteSpace(cfg.ApiKey))
            throw new InvalidOperationException("Llm:Providers:Claude:ApiKey is not configured.");
        _providerOptions = cfg;
        _providerName = llmOptions.Value.DefaultProvider;

        _http.BaseAddress = new Uri("https://api.anthropic.com/");
        _http.DefaultRequestHeaders.Add("x-api-key", _providerOptions.ApiKey);
        _http.DefaultRequestHeaders.Add("anthropic-version", "2023-06-01");
        _http.DefaultRequestHeaders.Accept.Add(
            new MediaTypeWithQualityHeaderValue("application/json"));
    }

    public async Task<LlmChatResponse> ChatAsync(LlmChatRequest request, CancellationToken ct)
    {
        var cluadeRequest = new ClaudeRequest
        {
            MaxTokens = request.MaxTokens,
            System = request.System,
            Messages = request.Messages
                .Select(m => new ClaudeMessage(m.Role, m.Content))
                .ToList() ?? new List<ClaudeMessage>(),
        };

        var result = await SendAsync(cluadeRequest, ct);
        var text = result.Content.FirstOrDefault(b => b.Type == "text")?.Text ?? string.Empty;

        return new LlmChatResponse
        {
            Reply = text,
            InputTokens = result.Usage.InputTokens,
            OutputTokens = result.Usage.OutputTokens,
            StopReason = result.StopReason,
        };
    }

    public async Task<LlmSummarizeResponse> SummarizeAsync(LlmSummarizeRequest req, CancellationToken ct)
    {
        var styleGuide = req.Style.ToLower() switch
        {
            "detailed" => "Write a detailed, multi-paragraph summary.",
            "bullet points" => "Summarize using concise bullet points.",
            _ => "Write a brief 2-3 sentence summary.",
        };

        var request = new ClaudeRequest
        {
            System = $"You are a summarization assistant. {styleGuide} Return only the summary, no preamble.",
            Messages = [new("user", req.Text)],
        };

        var result = await SendAsync(request, ct);
        return new LlmSummarizeResponse
        {
            Summary = result.Content.FirstOrDefault(b => b.Type == "text")?.Text ?? string.Empty
        };
    }

    public async Task<LlmClassifyResponse> ClassifyAsync(LlmClassifyRequest req, CancellationToken ct)
    {
        var labels = string.Join(", ", req.Labels);
        var prompt =
            $$"""
            Classify the following text into exactly ONE of these labels: {{labels}}.

            Text:
            {{req.Text}}

            Respond with valid JSON only — no markdown, no explanation outside JSON:
            {"label": "<chosen label>", "reasoning": "<one sentence why>"}
            """;

        var request = new ClaudeRequest
        {
            System = "You are a text classification assistant. Output only valid JSON.",
            Messages = [new("user", prompt)],
        };

        var result = await SendAsync(request, ct);
        var raw = result.Content.FirstOrDefault(b => b.Type == "text")?.Text ?? "{}";

        // Strip accidental markdown fences
        raw = raw.Trim().TrimStart('`').TrimEnd('`');
        if (raw.StartsWith("json", StringComparison.OrdinalIgnoreCase))
            raw = raw[4..].TrimStart();

        return JsonSerializer.Deserialize<LlmClassifyResponse>(raw, _json)
               ?? new LlmClassifyResponse { Label = "unknown" };
    }

    private async Task<ClaudeResponse> SendAsync(ClaudeRequest request, CancellationToken ct = default)
    {
        request.Model = _providerOptions.Model ?? throw new InvalidOperationException("Empty model");
        var body = JsonSerializer.Serialize(request, _json);
        var content = new StringContent(body, Encoding.UTF8, "application/json");

        _logger.LogDebug("→ Anthropic: {Body}", body);

        var response = await _http.PostAsync("v1/messages", content, ct);

        var raw = await response.Content.ReadAsStringAsync(ct);
        _logger.LogDebug("← Anthropic ({Status}): {Raw}", response.StatusCode, raw);

        try
        {
            response.EnsureSuccessStatusCode();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Anthropic API request failed with status {Status}: {Raw}", response.StatusCode, raw);
            return new ClaudeResponse
            {
                Content = new List<ClaudeContentBlock>
                {
                    new ClaudeContentBlock
                    {
                        Type = "error",
                        Text = $"Anthropic API request failed with status {response.StatusCode}: {raw}"
                    }
                },
                Usage = new ClaudeUsage(),
                StopReason = "error"
            };
        }


        return JsonSerializer.Deserialize<ClaudeResponse>(raw, _json)
               ?? throw new InvalidOperationException("Empty response from Anthropic API.");
    }

    public async Task<LlmResponse> CompleteAsync(LlmRequest request, CancellationToken ct)
    {
        var cluadeRequest = new ClaudeRequest
        {
            MaxTokens = request.MaxTokens,
            System = request.System,
            Messages = new List<ClaudeMessage> { new ClaudeMessage(request.Role, request.Message) }
        };
        var result = await SendAsync(cluadeRequest, ct);

        if (result.Content.Any(b => b.Type == "error"))
        {
            return new LlmResponse
            {
                Text = result.Content.First(b => b.Type == "error").Text,
                InputTokens = result.Usage.InputTokens,
                OutputTokens = result.Usage.OutputTokens,
                StopReason = result.StopReason,
                Provider = _providerName ?? "claude",
                ErrorCode = ErrorCodes.InternalError
            };
        }

        return new LlmResponse
        {
            Text = result.Content.FirstOrDefault(b => b.Type == "text")?.Text ?? string.Empty,
            InputTokens = result.Usage.InputTokens,
            OutputTokens = result.Usage.OutputTokens,
            StopReason = result.StopReason,
            Provider = _providerName ?? "claude"
        };
    }
}