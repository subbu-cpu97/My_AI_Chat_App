using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using OpenAI;

var host = Host.CreateApplicationBuilder(args);

host.Configuration.AddUserSecrets<Program>();


var endpoint = "https://api.openai.com/v1/chat/completions";
var apiKey = "";

// Azure fondary Azure OpenAI with endpoint and key
var client = new OpenAIClient(apiKey);

var model = "gpt-4o-mini";
IChatClient innerClient = client.GetChatClient(model).AsIChatClient();


host.Services.AddHttpClient();
host.Services.AddChatClient(innerClient);
// host.Services.AddHostedService<ChatApp>();
host.Services.AddHostedService<WebChatApp>();

var app = host.Build();


// Run the application
await app.RunAsync();