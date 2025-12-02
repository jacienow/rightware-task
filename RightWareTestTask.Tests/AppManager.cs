using FlaUI.Core.AutomationElements;
using FlaUI.UIA3;
using RightWareTestTask.Tests.Extensions;
using System.Diagnostics;
using Application = FlaUI.Core.Application;
namespace RightWareTestTask.Tests
{
    public class AppManager : IDisposable
    {
        public Application? App { get; private set; }
        public UIA3Automation? Automation { get; private set; }
        public Window? MainWindow { get; private set; }

        public void StartApplication(string appPath)
        {
            Automation = new UIA3Automation();

            var workingDir = Path.GetDirectoryName(appPath);

            var process = new ProcessStartInfo
            {
                FileName = appPath,
                WorkingDirectory = workingDir,
                UseShellExecute = false
            };

            App = Application.Launch(process);
            MainWindow = App.GetMainWindowOrThrow(Automation);
            MainWindow.SetForeground();
        }

        public void Dispose()
        {
            Automation?.Dispose();
            App?.Close();
            GC.SuppressFinalize(this);
        }
    }
}
