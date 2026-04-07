using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Connectors.OpenAI;

namespace AngularDotNetDemo.Services
{
    public class AiAgentService
    {
        private readonly Kernel _kernel;

        public AiAgentService()
        {
            var builder = Kernel.CreateBuilder();

            builder.AddOpenAIChatCompletion(
                modelId: "openai/gpt-oss-120b",
                apiKey: "",
                endpoint: new Uri("https://api.groq.com/openai/v1")
            );

            _kernel = builder.Build();
        }

        public async Task<string> ProcessAsync(string input)
        {
            var prompt = $@"
You are a TODO assistant.

User input: {input}

Decide intent:
- create todo
- list todos
- get todo by id
- get todo by searching the matching title

Respond ONLY in JSON like:
{{ ""action"": ""create"", ""title"": ""..."" }}
{{ ""action"": ""list"" }}
{{ ""action"": ""get"", ""id"": 1 }}
";

            var result = await _kernel.InvokePromptAsync(prompt);
            return result.ToString();
        }
    }
}