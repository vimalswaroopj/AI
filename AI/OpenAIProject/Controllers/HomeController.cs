using System;
using Microsoft.AspNetCore.Mvc;
using OpenAI.Chat;
using Azure;
using Azure.AI.OpenAI;
using Azure.Identity;
using Azure.Security.KeyVault.Secrets;
namespace OpenAIProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class HomeController : ControllerBase
    {
        public HomeController() { }
        [HttpGet]
        public IActionResult GetWelcome(string apiKey, string message)
        {

            // ChatClient client = new(model: "gpt-4o-mini", apiKey: "CnCoIq3rg1lUaHGR63okR8JZWiBafDuzXPAc4sbgmXU7AH66V9yIJQQJ99BHAC4f1cMXJ3w3AAABACOG2k1Y");

            // ChatCompletion completion = client.CompleteChat("Say 'this is a test.'");

            // Console.WriteLine($"[ASSISTANT]: {completion.Content[0].Text}");
            // var output = $"[ASSISTANT]: {completion.Content[0].Text}";
            // return Ok(output);
            // key vault
            var kvUri = "";

            var client = new SecretClient(new Uri(kvUri), new DefaultAzureCredential());
            KeyVaultSecret secret = client.GetSecret("aimodalkey");
            var endpoint = new Uri("https://azuregenerativeailearning.openai.azure.com/");
            var deploymentName = "genailearning";
            // var apiKey = "";

            AzureOpenAIClient azureClient = new(
                endpoint,
                new AzureKeyCredential(apiKey));
            ChatClient chatClient = azureClient.GetChatClient(deploymentName);

            var requestOptions = new ChatCompletionOptions()
            {
                MaxOutputTokenCount = 4096,
                Temperature = 1.0f,
                TopP = 1.0f,

            };

            List<ChatMessage> messages = new List<ChatMessage>() {
                new SystemChatMessage("You are a helpful assistant."),
                new UserChatMessage(message),
        };

            var response = chatClient.CompleteChat(messages, requestOptions);
            System.Console.WriteLine(response.Value.Content[0].Text);
            return Ok(response.Value.Content[0].Text);
        }
    }
}
