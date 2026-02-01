using Azure.Identity;
using Microsoft.SemanticKernel;

// =============================================================================
// LEGACY PROGRAM - Current Production Setup (gpt-4o)
// =============================================================================
// This is how the code works TODAY with the existing cognitiveservices endpoint
// =============================================================================

// Current production endpoint (cognitiveservices.azure.com)
var endpoint = "https://bakeoff-foundry.cognitiveservices.azure.com/";

// Current model deployment
var deploymentName = "gpt-4o";

Console.WriteLine("=== Legacy Program (gpt-4o) ===");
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
