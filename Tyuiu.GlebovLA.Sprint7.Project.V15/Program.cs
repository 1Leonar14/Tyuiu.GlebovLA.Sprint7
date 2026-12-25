using System.Globalization;
namespace Tyuiu.GlebovLA.Sprint7.Project.V15;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("ru-RU");
        ApplicationConfiguration.Initialize();
        Application.Run(new FormMain_GLA());
    }
}
