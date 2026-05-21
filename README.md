# My AI Chat App

A .NET-based AI chat application powered by OpenAI's GPT-4o-mini model. The application includes both a basic interactive chat interface and an advanced web-based chat that can fetch, summarize, and discuss web content.

## Features

- **Interactive Chat Interface**: Real-time conversation with AI powered by OpenAI's GPT-4o-mini
- **Web Content Integration**: Fetches and processes web articles with HTML parsing
- **Automatic Summarization**: Uses AI to generate concise summaries of fetched content
- **Conversation History**: Maintains message history for context-aware responses
- **Graceful Shutdown**: Handles Ctrl+C for clean application termination
- **Dependency Injection**: Modern .NET dependency injection setup with hosted services

## Project Structure

```
My_AI_Chat_App/
├── ChatApp.cs                # Basic interactive chat implementation
├── WebChatApp.cs             # Advanced web-based chat implementation
├── WebChatApp.prompt.cs      # AI system prompts for summarization
├── Program.cs                # Application entry point and DI configuration
├── My_AI_Chat_App.csproj     # Project file with dependencies
└── bin/obj/                  # Build output and intermediate files
```

## Prerequisites

- **.NET 10.0** or higher
- **OpenAI API Key** (for GPT-4o-mini access)

## Installation

1. Clone the repository:
```bash
git clone <repository-url>
cd My_AI_Chat_App
```

2. Please change the secret key in Program.cs file.

3. Build the project:
```bash
dotnet build
```

## Usage

### Running the Application

```bash
dotnet run
```

### Basic Chat Mode (ChatApp)

The basic chat mode provides a simple Q&A interface:

```
You are AI assistant that tries to answer the user's query
AI: [Initial response]
Prompt > [Your question]
User: [Question]
Assistant: [Response]
Prompt > 
```

### Web Chat Mode (WebChatApp)

The web chat mode fetches and summarizes articles from the web:

1. Fetches content from a specified URL
2. Extracts text from paragraph tags
3. Summarizes the content in 4 sentences
4. Allows follow-up questions about the content

Example interaction:
```
[Article content summarized]
AI: [4-sentence summary]
Tokens used: in=1234, out=567
Prompt > [Your follow-up question]
```

## Technologies Used

- **Framework**: .NET 10.0
- **Language**: C#
- **AI/ML**:
  - Microsoft.Extensions.AI (v10.6.0)
  - Microsoft.Extensions.AI.OpenAI (v10.6.0)
  - OpenAI SDK (v2.10.0)
- **Web Scraping**: HtmlAgilityPack (v1.12.4)
- **Hosting**: Microsoft.Extensions.Hosting (v10.0.8)
- **Dependency Injection**: Microsoft.Extensions.DependencyInjection (v10.0.8)
- **Configuration**: Microsoft.Extensions.Configuration (v10.0.8)

## Configuration

The application uses:
- **Model**: `gpt-4o-mini`
- **OpenAI Endpoint**: `https://api.openai.com/v1/chat/completions`
- **User Secrets** for API key management (secure local storage)

## Switching Between Implementations

The application can run in two modes by modifying Program.cs:

**For Web Chat (current)**:
```csharp
host.Services.AddHostedService<WebChatApp>();
```

**For Basic Chat**:
```csharp
host.Services.AddHostedService<ChatApp>();
```

## Controls

- **Ctrl+C**: Gracefully exit the application
- **Empty input**: Skip and prompt again (basic chat only)

## Error Handling

The application handles:
- Network connectivity for web scraping
- Missing HTML elements gracefully
- Graceful application shutdown on user interrupt

## Future Enhancements

- [ ] Support multiple data sources beyond news articles
- [ ] Configurable summarization length
- [ ] Save conversation history to files
- [ ] Support for multiple AI models
- [ ] Chat persistence across sessions
- [ ] Advanced prompt customization options


## Author

[Subramanyam G]

## Support

For issues or questions, please open an issue in the repository.
