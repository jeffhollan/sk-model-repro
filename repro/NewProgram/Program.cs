using Azure.Identity;
using Microsoft.SemanticKernel;

// =============================================================================
// NEW PROGRAM - Updated for gpt-5-chat
// =============================================================================
// This shows what changes are needed for the new model
// ONLY 2 LINES CHANGE: endpoint and deploymentName
// =============================================================================

// CHANGED: New endpoint format (openai.azure.com instead of cognitiveservices)
var endpoint = "https://bakeoff-foundry.openai.azure.com/";

// CHANGED: New model deployment
var deploymentName = "gpt-5-chat";

Console.WriteLine("=== New Program (gpt-5-chat) ===");
Console.WriteLine($"Endpoint: {endpoint}");
Console.WriteLine($"Deployment: {deploymentName}");
Console.WriteLine();

var kernel = Kernel.CreateBuilder()
    .AddAzureOpenAIChatCompletion(
        deploymentName: deploymentName,
        endpoint: endpoint,
        credentials: new DefaultAzureCredential())
    .Build();

Console.WriteLine("Sending prompt: 'Hello!'");
Console.WriteLine();

var result = await kernel.InvokePromptAsync("Hello!");

Console.WriteLine("Response:");
Console.WriteLine(result);
