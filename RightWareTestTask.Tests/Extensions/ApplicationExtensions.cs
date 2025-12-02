using FlaUI.Core.AutomationElements;
using FlaUI.UIA3;
using RightWareTestTask.Tests.Exceptions;
using Application = FlaUI.Core.Application;
namespace RightWareTestTask.Tests.Extensions
{
    public static class ApplicationExtensions
    {
        public static Window GetMainWindowOrThrow(this Application app, UIA3Automation automation)
        {
            ArgumentNullException.ThrowIfNull(app);
            try
            {
                var mainWindow = app.GetMainWindow(automation, TimeSpan.FromSeconds(5));
                mainWindow.WaitUntilEnabled();
                return mainWindow;
            }
            catch (Exception)
            {
                throw new AppLaunchFailedException("Application did not launch correctly.");
            }
        }

    }
}
