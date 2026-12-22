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
class Processing
{
List<MessageData> conversation = new List<MessageData>();
string SystemPrompt = "You are a helpful AI assistant.";
HttpClient client = new HttpClient();
  public Processing()
{
    conversation.Add(new MessageData { role = "system", content = SystemPrompt });
}
string ollamaAddress = "http://localhost:11434";
public async Task<string> ReadInput(string input, bool debug)
    {
        bool toolInUse = true;
        ResponseData final = new ResponseData();
conversation.Add(new MessageData{role = "user", content = input});

        while(toolInUse == true)

    {
final = await FinalResponse(input, debug);
conversation.Add(new MessageData() { role = "assistant", content = final.content});
if(final.file_path != null)
        {
            Tools t = new Tools();
            Console.WriteLine("A read_file tool use was requested. Agree?");
            if(Console.ReadLine() == "Y")
                {
                 string c = t.ReadFile(final.file_path);
            conversation.Add(new MessageData() { role = "tool", content = c, tool_name = "read_file"});
                }
            else
                {
                                conversation.Add(new MessageData() { role = "tool", content = "Tool use was refused by the user.", tool_name = "read_file"});

                }
           
        }
        else
            {
                toolInUse = false;
            }
    }
return final.content + "\n";
    }
async Task<ResponseData> parseResponse(string _input)
{
    var response = await client.PostAsJsonAsync(ollamaAddress + "/api/chat", prompt());
JsonElement data = await response.Content.ReadFromJsonAsync<JsonElement>();
 //   Console.WriteLine(JsonSerializer.Serialize(data, new JsonSerializerOptions{WriteIndented = true}));

ResponseData r = new ResponseData();
r.content = data.GetProperty("message").GetProperty("content").GetString();
r.eval_count = data.GetProperty("eval_count").ToString();
if(data.GetProperty("message").TryGetProperty("tool_calls", out JsonElement calls))
{
        r.file_path = calls[0].GetProperty("function").GetProperty("arguments").GetProperty("path").GetString();
        }
string e_dur = data.GetProperty("eval_duration").ToString();
r.eval_dur = long.Parse(e_dur);
r.load_duration = data.GetProperty("load_duration").ToString();
return r;
}
object prompt(string _model = "ornith-1.5:9b", bool _stream = false)
{
    Tools t = new Tools();
    string[] required = {"path"};
    List<object> tools = new List<object>();
    tools.Add(t.AddTool("read_file", "Reads a file's content from a chosen path", required));
 var v = new { model = _model, messages = conversation, stream = _stream, tools = tools };   
 return v;
}

public async Task<ResponseData> FinalResponse(string _input, bool debug)
{
    ResponseData r = await parseResponse(_input);
if(debug)
    {
       Console.WriteLine("\n" + "Tokens used: " + r.eval_count + "\nDuration: " + String.Format("{0:F2}s",r.eval_dur / 1000000000.0) + "\nModel load duration: " + r.load_duration);
    }    
     return r;

}
public struct ResponseData
{
    public string? eval_count;
    public string? content;
    public string? load_duration;
    public long eval_dur;
    public string? file_path;
} 
public struct MessageData
{
    public string role {get; set;}
    public string content {get; set;}
    public string? tool_name {get; set;}
}
}