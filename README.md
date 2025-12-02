# RightWare Task

## Tasks
- [x] Prepare framework
- [x] Create set of tests
- [x] Code documentation
- [x] Execution instructions
- [x] Test Report

## Key assumptions
* Since task was provided as .zip file with executables, and no licence info, I won't be providing those - only solution to the task.
* In order to not bother with appium server, as this would complicate env setup, FlaUi is used.
* The player that provided .exe files launch requires to be launched in working directory in order to **NOT** give black screen - because of that, we launch it as a process instead of launching .exe directly
* Provided application (embedded in some sort of player) does not expose any UI controls inspectable by FlaUi Inspector/Windows built-in inspector. Beacuse of that, we rely on image recongition with patterns in order to perform actions/assertions.

## Requirements
* .NET 8 SDK
* node.js LTS (for allure)
* Allure Report installed (`npm install -g allure`)

## Running the tests
### In Visual Studio
* Open solution
* Open `testCases.txt` file and replace values there with paths to .exe files to be tested.
* Restore and build solution 
* Run tests from Test Explorer pane

### Using `dotnet test`
* Open folder with test project
* Open `testCases.txt` file and replace values there with paths to .exe files to be tested.
* Run `dotnet build`
* Run `dotnet test`

## Generating/viewing test report
### Viewing demo test report
Sample report is pushed in this repo. In order to view it, open folder with tests project and run `allure open .\sample-allure-report\`

### Generating report after test run
After tests are finished, open `\bin\Debug\net8.0-windows`, and run:
* `allure generate` in order to generate report from allure data
* `allure open` to open generated report in default web browser.