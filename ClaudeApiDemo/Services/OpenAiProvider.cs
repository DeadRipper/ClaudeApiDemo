using ClaudeApiDemo.Models;
using ClaudeApiDemo.Options;
using Microsoft.Extensions.Options;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ClaudeApiDemo.Services
{
    public class ChatCompletionRequest
    {
        [JsonPropertyName("model")]
        public string Model { get; set; }
        [JsonPropertyName("messages")]
        public List<Message> Messages { get; set; }
        [JsonPropertyName("max_tokens")]
        public int MaxTokens { get; set; }

    }

    public class Choice
    {
        [JsonPropertyName("index")]
        public int Index { get; set; }

        [JsonPropertyName("message")]
        public Message Message { get; set; }

        [JsonPropertyName("logprobs")]
        public object Logprobs { get; set; }

        [JsonPropertyName("finish_reason")]
        public string FinishReason { get; set; }
    }

    public class Message
    {
        [JsonPropertyName("role")]
        public string Role { get; set; }

        [JsonPropertyName("content")]
        public string Content { get; set; }
    }

    public class ChatCompletionResponse
    {
        [JsonPropertyName("id")]
        public string Id { get; set; }

        [JsonPropertyName("object")]
        public string Object { get; set; }

        [JsonPropertyName("created")]
        public int Created { get; set; }

        [JsonPropertyName("model")]
        public string Model { get; set; }

        [JsonPropertyName("choices")]
        public List<Choice> Choices { get; set; }

        [JsonPropertyName("usage")]
        internal Usage Usage { get; set; }

        [JsonPropertyName("system_fingerprint")]
        public object SystemFingerprint { get; set; }
    }

    public class OpenAiProvider
    {
        private readonly ProviderOptions _providerOptions;
        private readonly HttpClient _http;
        private readonly ILogger<OpenAiProvider> _logger;
        private static readonly JsonSerializerOptions _json = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        };

        public OpenAiProvider(HttpClient http, IOptions<LlmOptions> llmOptions, ILogger<OpenAiProvider> logger)
        {
            if (!llmOptions.Value.Providers.TryGetValue("OpenAi", out var cfg) || string.IsNullOrWhiteSpace(cfg.ApiKey))
                throw new InvalidOperationException("Llm:Providers:OpenAi:ApiKey is not configured.");
            _providerOptions = cfg;

            _http = http;
            _logger = logger;
            // Set the base address for the OpenAI API
            _http.BaseAddress = new Uri("https://api.openai.com/v1/");
            // Add the API key to the default request headers
            var apiKey = _providerOptions.ApiKey;
            if (string.IsNullOrEmpty(apiKey))
            {
                throw new InvalidOperationException("OpenAI API key is not configured.");
            }
            _http.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", apiKey);
        }

        public async Task<string> GetChatCompletionAsync(string question)
        {
            ChatCompletionRequest completionRequest = new()
            {
                Model = _providerOptions.Model,
                MaxTokens = 1000,
                Messages = [
                                new Message()
                                {
                                    Role = "user",
                                    Content = question,

                                }
                            ]
            };


            using var httpReq = new HttpRequestMessage(HttpMethod.Post, "https://api.openai.com/v1/chat/completions");            

            string requestString = JsonSerializer.Serialize(completionRequest);
            httpReq.Content = new StringContent(requestString, Encoding.UTF8, "application/json");

            using HttpResponseMessage? httpResponse = await _http.SendAsync(httpReq);
            httpResponse.EnsureSuccessStatusCode();

            var completionResponse = httpResponse.IsSuccessStatusCode ? JsonSerializer.Deserialize<ChatCompletionResponse>(await httpResponse.Content.ReadAsStringAsync()) : null;

            return completionResponse.Choices?[0]?.Message?.Content;

        }
    }
}