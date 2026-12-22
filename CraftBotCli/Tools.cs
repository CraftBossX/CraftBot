using System.Reflection.Metadata.Ecma335;
using System.Net;
using System.Net.Http.Json;
using System.Reflection.Metadata;
using System.Text;
using System.Text.Json;
using System.Text.Unicode;
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Microsoft.VisualBasic;
using System.Security.Authentication;
class Tools
{

   public object AddTool(string _name, string _description, string[] _required)
    {
           return new {type = "function", function = new { name = _name, description = _description, parameters = new { type = "object", properties = new{ path = new {type = "string", description = "Path to read the file from"}}, required = _required }}};
    }
    public string ReadFile(string path)
    {
       if(!File.Exists(path))
        {
            return "Specified file doesn't exist.";
        }
        else
        {
           return File.ReadAllText(path);
        }
    }
    
}

