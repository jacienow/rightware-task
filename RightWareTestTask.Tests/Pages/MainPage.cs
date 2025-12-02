using FlaUI.Core.AutomationElements;
using FlaUI.Core.Input;
using RightWareTestTask.Tests.Exceptions;
using RightWareTestTask.Tests.Utils;

namespace RightWareTestTask.Tests.Pages
{
    public class MainPage
    {
        private readonly Window _window;
        private readonly string _toggleLockedPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "toggle_locked.png");
        private readonly string _toggleUnlockedPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "toggle_unlocked.png");

        public MainPage(Window window)
        {
            _window = window;
        }

        public void LockToggle()
        {
            _window.SetForeground();

            using (var screenshot = _window.Capture())
            {
                var unlockedToggleLocation = ImgFinder.FindTemplate(screenshot, _toggleUnlockedPath);

                if (unlockedToggleLocation.HasValue)
                {
                    // Determine place to perform a click action.
                    var screenX = _window.BoundingRectangle.X + unlockedToggleLocation.Value.X;
                    var screenY = _window.BoundingRectangle.Y + unlockedToggleLocation.Value.Y;

                    Mouse.Click(new Point(screenX, screenY));
                }
                else
                {
                    var lockedToggleLocation = ImgFinder.FindTemplate(screenshot, _toggleLockedPath);
                    if (lockedToggleLocation.HasValue)
                    {
                        Console.WriteLine("Toggle is already in locked state.");
                    }
                    else
                    {
                        throw new ImgMatchNotFoundException("None of the toggles were found on the screen.");
                    }
                }
            }
        }

        public bool IsToggleLocked()
        {
            // Use Retry in order to avoid test flakiness due to animations.
            var result = FlaUI.Core.Tools.Retry.WhileFalse(() =>
            {
                using (var screenshot = _window.Capture())
                {
                    return ImgFinder.FindTemplate(screenshot, _toggleLockedPath).HasValue;
                }
            }, timeout: TimeSpan.FromSeconds(1), interval: TimeSpan.FromMilliseconds(200));

            return result.Result;
        }
    }
}
