using System.Net;
using System.Net.Http.Json;
using System.Reflection.Metadata;
using System.Text;
using System.Text.Json;
using System.Text.Unicode;
using System;
Console.OutputEncoding = Encoding.UTF8;
Console.WriteLine("Enable debug data? Y/N");
bool debug = false;
switch(Console.ReadLine())
{
    default:
        debug = false;
        break;
    case "Y":
        debug = true;
        break;

}
Console.WriteLine("Type in your prompt..");
string? input = Console.ReadLine();
string ollamaAddress = "http://localhost:11434";
HttpClient client = new HttpClient();
Console.WriteLine(await finalResponse(input, debug));

Console.ReadLine();
async Task<ResponseData> parseResponse(string _input)
{
    var response = await client.PostAsJsonAsync(ollamaAddress + "/api/chat", prompt(_content:_input));
JsonElement data = await response.Content.ReadFromJsonAsync<JsonElement>();
ResponseData r = new ResponseData();
r.content = data.GetProperty("message").GetProperty("content").GetString();
r.eval_count = data.GetProperty("eval_count").ToString();
string e_dur = data.GetProperty("eval_duration").ToString();
r.eval_dur = long.Parse(e_dur);
r.load_duration = data.GetProperty("load_duration").ToString();
return r;
}
object prompt(string _model = "ornith-1.5:9b", string _role = "user", string _content = "Name a fun fact about cats", bool _stream = false)
{
 var v = new { model = _model, messages = new[] { new { role = _role, content = _content}}, stream = _stream };   
 return v;
}
async Task<string> finalResponse(string _input, bool debug)
{
    ResponseData r = await parseResponse(_input);
if(debug)
    {
        return r.content + "\n" + "Tokens used: " + r.eval_count + "\nDuration: " + r.eval_dur / 1000000000.0 + "s" + "\nModel load duration: " + r.load_duration;
    }    
    else
    {
        return r.content;
    }

}
struct ResponseData
{
    public string? eval_count;
    public string? content;
    public string? load_duration;
    public long eval_dur;
} 
