namespace CraftBotUi;
using Microsoft.Web.WebView2.WinForms;
public partial class Form1 : Form
{
    public Form1()
    {
         InitializeComponent();
        var obj = new WebView2();
        obj.CreationProperties = new CoreWebView2CreationProperties
{
    UserDataFolder = Path.Combine(AppContext.BaseDirectory, "webview-data")
};
        obj.Dock = DockStyle.Fill;
        Controls.Add(obj);
     obj.CoreWebView2InitializationCompleted += (s, e) =>
{
    if (!e.IsSuccess) MessageBox.Show(e.InitializationException.Message);
};  
        obj.Source = new Uri(Path.Combine(AppContext.BaseDirectory, "wwwroot\\index.html"));
   
        
    }
}
