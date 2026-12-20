using System.Text.Json;
using AgentFrameworkToolkit.Anthropic;
using Microsoft.Agents.AI;
using Microsoft.Extensions.DependencyInjection;
using Secrets;

namespace AgentFrameworkToolkit.Tests.Providers;

public sealed class AnthropicTests : TestsBase
{
    [Fact]
    public Task AgentFactory_StructuredOutput() => StructuredOutputAgentTestsAsync(AgentProvider.Anthropic);

    [Fact]
    public async Task AgentFactory_StructuredOutputWithOptionalProperties()
    {
        AnthropicAgentFactory factory = new(SecretsManager.GetSecrets().AnthropicApiKey);
        string? request = null;
        AnthropicAgent agent = factory.CreateAgent(new AnthropicAgentOptions
        {
            Model = AnthropicChatModels.ClaudeHaiku55,
            MaxOutputTokens = 256,
            RawHttpCallDetails = details => request = details.RequestData
        });

        AgentResponse<CapitalResult> response = await agent.RunAsync<CapitalResult>(
            "What is the capital of Denmark?", cancellationToken: TestContext.Current.CancellationToken);

        Assert.NotNull(request);
        using JsonDocument document = JsonDocument.Parse(request);
        JsonElement format = document.RootElement.GetProperty("output_config").GetProperty("format");
        Assert.Equal("json_schema", format.GetProperty("type").GetString());
        JsonElement schema = format.GetProperty("schema");
        Assert.False(schema.TryGetProperty("required", out JsonElement required) && required.GetArrayLength() > 0);
        Assert.Equal("Copenhagen", response.Result.Capital);
    }

    private sealed class CapitalResult
    {
        public string? Capital { get; set; }
    }

    [Fact]
    public Task AgentFactory_Simple() => SimpleAgentTestsAsync(AgentProvider.Anthropic);

    [Fact]
    public Task AgentFactory_Normal() => NormalAgentTestsAsync(AgentProvider.Anthropic);

    [Fact]
    public Task AgentFactory_OpenTelemetryAndLoggingMiddleware() => OpenTelemetryAndLoggingMiddlewareTestsAsync(AgentProvider.Anthropic);

    [Fact]
    public Task AgentFactory_ToolCall() => ToolCallAgentTestsAsync(AgentProvider.Anthropic);

    [Fact]
    public Task AgentFactory_McpToolCall() => McpToolCallAgentTestsAsync(AgentProvider.Anthropic);

    [Fact]
    public async Task AgentFactory_DependencyInjection()
    {
        Secrets.Secrets secrets = SecretsManager.GetSecrets();
        ServiceCollection services = new();
        services.AddAnthropicAgentFactory(secrets.AnthropicApiKey);

        ServiceProvider provider = services.BuildServiceProvider();

        CancellationToken cancellationToken = TestContext.Current.CancellationToken;
        string text = (await provider.GetRequiredService<AnthropicAgentFactory>()
            .CreateAgent(AnthropicChatModels.ClaudeHaiku55, 2000)
            .RunAsync("Hello", cancellationToken: cancellationToken)).Text;
        Assert.NotEmpty(text);
    }

    [Fact]
    public async Task AgentFactory_DependencyInjection_Connection()
    {
        Secrets.Secrets secrets = SecretsManager.GetSecrets();
        ServiceCollection services = new();
        services.AddAnthropicAgentFactory(new AnthropicConnection
        {
            ApiKey = secrets.AnthropicApiKey,
            NetworkTimeout = TimeSpan.FromSeconds(10)
        });

        ServiceProvider provider = services.BuildServiceProvider();

        CancellationToken cancellationToken = TestContext.Current.CancellationToken;
        string text = (await provider.GetRequiredService<AnthropicAgentFactory>()
            .CreateAgent(AnthropicChatModels.ClaudeHaiku55, 2000)
            .RunAsync("Hello", cancellationToken: cancellationToken)).Text;
        Assert.NotEmpty(text);
    }
}
