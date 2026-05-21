

using System;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Hosting;

public class ChatApp(IChatClient ai, IHostApplicationLifetime lifetime): BackgroundService
{

    private static bool exitRequested = false;
    List<ChatMessage> history = new List<ChatMessage>();
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {


        Console.CancelKeyPress += (sender, e) =>
        {
            Console.WriteLine("Exit requested...");
            exitRequested = true;
            e.Cancel = true; // Prevent the process from terminating immediately
            lifetime.StopApplication(); // Signal the host to stop the application
        };



        Console.WriteLine("You are AI assistant that tries to answer the user's query");
        ChatMessage systemMessage = new ChatMessage(ChatRole.System, "You are AI assistant that tries to answer the user's query");
        history.Add(systemMessage);
        ChatResponse response = await ai.GetResponseAsync(history, cancellationToken: stoppingToken);
        Console.WriteLine("AI: " + response.Text);
        while(stoppingToken.IsCancellationRequested == false && exitRequested == false)
        {
            Console.Write("Prompt > ");
            string? userInput = Console.ReadLine();
            if(string.IsNullOrEmpty(userInput))
            {
                continue;
            }
            history.Add(new ChatMessage(ChatRole.User, userInput));
            response = await ai.GetResponseAsync(history, cancellationToken: stoppingToken);
            history.AddMessages(response);
            foreach(var message in response.Messages)
            {
                Console.WriteLine($"{message.Role}: {message.Text}");
            }
        }


    }    
}