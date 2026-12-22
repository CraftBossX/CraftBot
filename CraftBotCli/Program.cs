
using System.Text;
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

var p = new Processing();
Console.WriteLine("Type in your prompt.. Type in \"End\" to cancel");
string? input = "";
while(input != "End")
{
input = Console.ReadLine();
Console.WriteLine(await p.ReadInput(input, debug));
}
