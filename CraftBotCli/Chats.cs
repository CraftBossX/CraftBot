using System.Text.Json;

class Chats
{
    public Chats()
    {
        
    }
    public void SaveChat(List<Processing.MessageData> conversation, string chatName, string chatId)
    {
       
        string s = JsonSerializer.Serialize(conversation);
        File.WriteAllText($"chats\\conversation_{chatId}.json", s);
        
    }
}