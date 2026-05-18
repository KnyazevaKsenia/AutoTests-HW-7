using FlaUI.Core;
using FlaUI.Core.Input;
using FlaUI.Core.WindowsAPI;
using FlaUI.UIA3;
using NUnit.Framework;

namespace WordPad_Test
{
    public class WordPadTests : TestBase
    {
        [Test]
        public void WordPad_ShouldCreateAndSaveDocument()
        {
            string wordPadPath = GetWordPadPath();

            string text = "WordPad automation test";
            string filePath = Path.Combine(
                Path.GetTempPath(),
                $"wordpad_test_{Guid.NewGuid():N}.rtf"
            );

            using Application app = Application.Launch(wordPadPath);
            using UIA3Automation automation = new UIA3Automation();

            var window = app.GetMainWindow(automation);
            window.Focus();

            Keyboard.Type(text);

            Keyboard.TypeSimultaneously(
                VirtualKeyShort.CONTROL,
                VirtualKeyShort.KEY_S
            );

            Thread.Sleep(1000);

            Keyboard.Type(filePath);
            Keyboard.Press(VirtualKeyShort.ENTER);

            Thread.Sleep(2000);

            window.Close();

            Assert.That(File.Exists(filePath), Is.True, "Файл не был создан.");

            string savedContent = File.ReadAllText(filePath);
            Assert.That(savedContent, Does.Contain(text), "Файл не содержит введённый текст.");
        }
    }
}