using System.Net;
using System.Net.Http.Json;
using System.Reflection.Metadata;
using System.Text;
using System.Text.Json;
using System.Text.Unicode;
using System;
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
conversation.Add(new MessageData{role = "user", content = input});
string final = await FinalResponse(input, debug);
conversation.Add(new MessageData() { role = "assistant", content = final});
return final + "\n";
    }
async Task<ResponseData> parseResponse(string _input)
{
    var response = await client.PostAsJsonAsync(ollamaAddress + "/api/chat", prompt());
JsonElement data = await response.Content.ReadFromJsonAsync<JsonElement>();
ResponseData r = new ResponseData();
r.content = data.GetProperty("message").GetProperty("content").GetString();
r.eval_count = data.GetProperty("eval_count").ToString();
string e_dur = data.GetProperty("eval_duration").ToString();
r.eval_dur = long.Parse(e_dur);
r.load_duration = data.GetProperty("load_duration").ToString();
return r;
}
object prompt(string _model = "ornith-1.5:9b", bool _stream = false)
{
 var v = new { model = _model, messages = conversation, stream = _stream };   
 return v;
}
public async Task<string> FinalResponse(string _input, bool debug)
{
    ResponseData r = await parseResponse(_input);
if(debug)
    {
       Console.WriteLine("\n" + "Tokens used: " + r.eval_count + "\nDuration: " + String.Format("{0:F2}s",r.eval_dur / 1000000000.0) + "\nModel load duration: " + r.load_duration);
    }    
     return r.content;

}
public struct ResponseData
{
    public string? eval_count;
    public string? content;
    public string? load_duration;
    public long eval_dur;
} 
public struct MessageData
{
    public string role {get; set;}
    public string content {get; set;}
}
}