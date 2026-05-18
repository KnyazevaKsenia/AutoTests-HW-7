using NUnit.Framework;

namespace WordPad_Test
{
    public class TestBase
    {
        protected string GetWordPadPath()
        {
            string[] possiblePaths =
            {
                Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),
                    @"Windows NT\Accessories\wordpad.exe"
                ),

                Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86),
                    @"Windows NT\Accessories\wordpad.exe"
                )
            };

            string? path = possiblePaths.FirstOrDefault(File.Exists);

            if (path == null)
            {
                Assert.Inconclusive("WordPad не найден на компьютере. Возможно, он удалён в вашей версии Windows.");
            }

            return path!;
        }
    }
}