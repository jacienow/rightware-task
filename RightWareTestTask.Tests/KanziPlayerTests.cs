using Allure.Net.Commons;
using Allure.NUnit;
using NUnit.Framework.Interfaces;
using RightWareTestTask.Tests.Pages;
using System.Collections;

namespace RightWareTestTask.Tests
{
    [AllureNUnit]
    [FixtureLifeCycle(LifeCycle.InstancePerTestCase)]
    public class KanziPlayerTests
    {
        private readonly AppManager _appManager = new();

        [TearDown]
        public void Teardown()
        {
            // Attach screenshots both to test in VS and Allure in case test fails.
            if (TestContext.CurrentContext.Result.Outcome.Status == TestStatus.Failed)
            {
                var fileName = Guid.NewGuid();
                var screenshotDir = Path.Combine(TestContext.CurrentContext.WorkDirectory, "Screenshots");
                Directory.CreateDirectory(screenshotDir);
                var filePath = Path.Combine(screenshotDir, $"{fileName}.png");
                if (_appManager.MainWindow is not null)
                {
                    using (var image = _appManager.MainWindow.Capture())
                    {
                        image.Save(filePath);
                    }
                    TestContext.AddTestAttachment(filePath);
                    AllureApi.AddAttachment(filePath);
                }
            }
            _appManager?.Dispose();
        }

        [TestCaseSource(nameof(TestCases))]
        public async Task ShouldLockToggle_WhenClicked(string appPath)
        {
            // Arrange
            _appManager.StartApplication(appPath);
            var mainPage = new MainPage(_appManager.MainWindow!);

            // Act
            mainPage.LockToggle();

            // Assert
            var isLocked = mainPage.IsToggleLocked();
            Assert.That(isLocked, Is.True, "Expected toggle to be in locked state");
        }

        public static IEnumerable TestCases
        {
            get
            {
                var tcs = File.ReadAllLines("testCases.txt");
                return tcs;
            }
        }
    }
}