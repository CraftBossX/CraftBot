using System.Net;
using System.Net.Http.Json;
using System.Reflection.Metadata;
using System.Text;
using System.Text.Json;
using System.Text.Unicode;
using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.VisualBasic;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Net.Mime;
using System.Security.Cryptography;
class Processing
{
    List<MessageData> conversation = new List<MessageData>();
    List<MessageData> conversationSummary = new List<MessageData>();
    static Prompts prompts = Prompts.Load();
    string SystemPrompt = prompts.system;
    string SummarizePrompt = prompts.summarize;
    HttpClient client = new HttpClient();
    Chats chat = new Chats();
    string conversationId;
    string chatName = "";
    public Processing(string id)

    {
        conversationId = id;
        conversation = LoadConversation(id);
        if (conversation.Count == 0)
            conversation.Add(new MessageData { role = "system", content = SystemPrompt });
        else
            chatName = conversation[0].chat_name ?? "";
    }
    string ollamaAddress = "http://localhost:11434";
    public async Task<string> ReadInput(string input, bool debug, string conversationId)
    {
        if (chatName == "")
        {
            conversationSummary.Clear();
            conversationSummary.Add(new MessageData { role = "system", content = SummarizePrompt });
            conversationSummary.Add(new MessageData { role = "user", content = input });
            chatName = (await FinalResponse(input, false, true)).content ?? "Chat";

            MessageData first = conversation[0];
            first.chat_name = chatName;
            conversation[0] = first;
        }
        bool toolInUse = true;
        ResponseData final = new ResponseData();


        conversation.Add(new MessageData { role = "user", content = input });

        while (toolInUse == true)

        {
            final = await FinalResponse(input, debug);
        
            conversation.Add(new MessageData() { role = "assistant", content = final.content, tool_calls = final.tool_calls });       
            if (final.file_path != null)
            {
                Console.WriteLine(final.content + "\n");
                Tools t = new Tools();
                    Console.WriteLine($"CraftBot wants to read {final.file_path}.. Agree?");
                    if (Console.ReadLine() == "Y")
                {
                    string c = t.ReadFile(final.file_path);
                    conversation.Add(new MessageData() { role = "tool", content = c, tool_name = "read_file" });
                }
                else
                {
                    conversation.Add(new MessageData() { role = "tool", content = "Tool use was refused by the user.", tool_name = "read_file" });

                }

            }
            else
            {
                toolInUse = false;
            }
        }
        chat.SaveChat(conversation, chatName, conversationId);
        return final.content + "\n";
    }
    async Task<ResponseData> parseResponse(string _input, bool isSystem = false)
    {
        var response = await client.PostAsJsonAsync(ollamaAddress + "/api/chat", prompt(isSystem: isSystem));
        JsonElement data = await response.Content.ReadFromJsonAsync<JsonElement>();
  //      Console.WriteLine(JsonSerializer.Serialize(data, new JsonSerializerOptions{WriteIndented = true}));

        ResponseData r = new ResponseData();
        r.content = data.GetProperty("message").GetProperty("content").GetString();
        r.eval_count = data.GetProperty("eval_count").ToString();
        if (data.GetProperty("message").TryGetProperty("tool_calls", out JsonElement calls))
        {
            r.file_path = calls[0].GetProperty("function").GetProperty("arguments").GetProperty("path").GetString();
           r.tool_calls = calls;
        }
        string e_dur = data.GetProperty("eval_duration").ToString();
        r.eval_dur = long.Parse(e_dur);
        r.load_duration = data.GetProperty("load_duration").ToString();
        return r;
    }
    object prompt(string _model = "ornith-1.5:9b", bool _stream = false, bool isSystem = false)
    {
        Tools t = new Tools();
        string[] required = { "path" };
        List<object> tools = new List<object>();
        var v = new object();
        if (isSystem)
        {
            v = new { model = _model, messages = conversationSummary, stream = false };
        }
        else
        {
            tools.Add(t.AddTool("read_file", "Reads a file's content from a chosen path", required));
            v = new { model = _model, messages = conversation, stream = _stream, tools = tools };

        }

        return v;
    }

    public async Task<ResponseData> FinalResponse(string _input, bool debug, bool isSystem = false)
    {
        ResponseData r = await parseResponse(_input, isSystem);
        if (debug)
        {
            Console.WriteLine("\n" + "Tokens used: " + r.eval_count + "\nDuration: " + String.Format("{0:F2}s", r.eval_dur / 1000000000.0) + "\nModel load duration: " + r.load_duration);
        }
        return r;

    }
    public List<MessageData> LoadConversation(string conversationId)
    {
        if (!File.Exists($"chats\\conversation_{conversationId}.json"))
        {
            return new List<MessageData>();
        }
        else
        {

            string text = File.ReadAllText($"chats\\conversation_{conversationId}.json");
            List<MessageData> data = JsonSerializer.Deserialize<List<MessageData>>(text)!;
            foreach (MessageData d in data)
            {

                if (d.role != "system" && d.role != "tool") Console.WriteLine(d.content + "\n\n");
            }
            return data;
        }

    }
    public struct ResponseData
    {
        public string? eval_count;
        public string? content;
        public string? load_duration;
        public long eval_dur;
        public string? file_path;
        public JsonElement? tool_calls;
    }
    public struct MessageData
    {
        public string role { get; set; }
        public string content { get; set; }
        public string? tool_name { get; set; }
        public string? chat_name { get; set; }
        public JsonElement? tool_calls {get; set;}
    }
}