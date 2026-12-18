using ClaudeApiDemo.Helpers.ExceptionHelpers;
using ClaudeApiDemo.LlmManager;
using ClaudeApiDemo.Options;
using ClaudeApiDemo.Services;

var builder = WebApplication.CreateBuilder(args);

// ── Services ─────────────────────────────────────────────────────────────────

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new()
    {
        Title       = "Claude AI Demo API",
        Version     = "v1",
        Description = "ASP.NET Core + Anthropic Claude — chat, summarize, classify",
    });
    // Include XML doc comments if generated
    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
        c.IncludeXmlComments(xmlPath);
});

// Get the LLM options from configuration and register them
builder.Services.AddOptions<LlmOptions>()
    .Bind(builder.Configuration.GetSection("Llm"))
    .Validate(o => o.Providers.Values.All(p => !string.IsNullOrWhiteSpace(p.Model)),
              "Every Llm provider must have a Model")
    .ValidateOnStart();

// Register ClaudeProvider with its own HttpClient
builder.Services.AddHttpClient<ClaudeProvider>();
// Register OpenAiProvider with its own HttpClient
builder.Services.AddHttpClient<OpenAiProvider>();

builder.Services.AddKeyedTransient<ILlmProvider>("claude",
    (sp, _) => sp.GetRequiredService<ClaudeProvider>());
builder.Services.AddKeyedTransient<ILlmProvider>("openai",
    (sp, _) => sp.GetRequiredService<OpenAiProvider>());

builder.Services.AddScoped<ILlmProviderResolver, LlmProviderResolver>();

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

// ── App ───────────────────────────────────────────────────────────────────────

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Claude AI Demo v1");
        c.RoutePrefix = string.Empty; // Swagger UI at root
    });
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();