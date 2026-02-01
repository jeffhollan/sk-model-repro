# Azure OpenAI Migration - Before/After Comparison

This repo contains two simple programs showing the exact changes needed to migrate from gpt-4o to gpt-5-chat.

## Quick Summary

**Only 2 lines need to change:**

| What | Legacy (gpt-4o) | New (gpt-5-chat) |
|------|-----------------|------------------|
| Endpoint | `*.cognitiveservices.azure.com` | `*.openai.azure.com` |
| Deployment | `gpt-4o` | `gpt-5-chat` |
| SK Code | Same | Same |

## Side-by-Side Code Comparison

### Legacy (Current Production)

```csharp
var endpoint = "https://bakeoff-foundry.cognitiveservices.azure.com/";
var deploymentName = "gpt-4o";
```

### New (gpt-5-chat)

```csharp
var endpoint = "https://bakeoff-foundry.openai.azure.com/";  // CHANGED
var deploymentName = "gpt-5-chat";                           // CHANGED
```

## Directory Structure

```
repro/
├── LegacyProgram/
│   ├── LegacyProgram.csproj
│   └── Program.cs           # Current working code (gpt-4o, cognitiveservices endpoint)
│
├── NewProgram/
│   ├── NewProgram.csproj
│   └── Program.cs           # Updated code (gpt-5-chat, openai.azure.com endpoint)
│
└── README.md                # This file
```

## Running the Programs

```bash
# Test legacy setup (gpt-4o)
cd LegacyProgram
dotnet run

# Test new setup (gpt-5-chat)
cd NewProgram
dotnet run
```

## Key Takeaway

The Semantic Kernel code itself **does not change**. The same `AddAzureOpenAIChatCompletion()` call works for both models. You only need to update:

1. **Endpoint URL**: Change from `cognitiveservices.azure.com` to `openai.azure.com`
2. **Deployment name**: Change from `gpt-4o` to `gpt-5-chat`

That's it!
