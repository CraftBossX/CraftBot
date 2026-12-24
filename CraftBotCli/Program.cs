
using System.Text;
using System;
using System.Net.Http.Json;
using System.Reflection.Metadata;
using System.Text;
using System.Text.Json;
using System.Xml.Serialization;

Console.OutputEncoding = Encoding.UTF8;
Console.WriteLine("Enable debug data? Y/N");
bool debug = false;
switch (Console.ReadLine())
{
    default:
        debug = false;
        break;
    case "Y":
        debug = true;
        break;

}


var c = new Chats();
string? input = "";
bool endProgram = false;
  Directory.CreateDirectory("chats");
while (!endProgram)
{

    var directories = Directory.GetFiles("chats");
   
        Console.WriteLine("Welcome!\n Pick a chat (or create a new one with 0, -1 and type a number to delete): \n");
        int i = 1;
      
        foreach (var directory in directories)
        {
            string text = File.ReadAllText(directory);
            List<Processing.MessageData> data = JsonSerializer.Deserialize<List<Processing.MessageData>>(text)!;
            bool printed = false;
            foreach (Processing.MessageData d in data)
            {
                if (printed) break;
                Console.WriteLine(i + " - " + d.chat_name + "\n");
                printed = true;
            }
            i++;
           
        }
        string? ch = Console.ReadLine();
        int.TryParse(ch, out int choice);
        if (choice > 0 && choice <= directories.Length)
        {
           string id = Path.GetFileNameWithoutExtension(directories[choice - 1]).Replace("conversation_", "");
await Conversation(id);
        }
        else if(choice == -1)
        {
        Console.WriteLine("Which? \n");
        string? choice2 = Console.ReadLine();
        
        int.TryParse(choice2, out int choice3);
        
        if(choice3 > 0 && choice3 <= directories.Length)
        File.Delete(directories[choice3 - 1]);
        else
        Console.WriteLine("Action not allowed");
        }
        else
        {
            await Conversation(Guid.NewGuid().ToString());
        }
    
    async Task Conversation(string conversationId)
    {
      
       var p = new Processing(conversationId);
        input = "";
        Console.WriteLine("Type in your prompt.. Type in \"End\" to end a chat.");

        while (input != "End")
        {

            input = Console.ReadLine();
            if(input == "End") break;
            Console.WriteLine(await p.ReadInput(input, debug, conversationId));
        }


    }
}