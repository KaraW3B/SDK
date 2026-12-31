using KaraW3B.SDK.Tests.Mocks;
using NUnit.Framework;
using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using KaraW3B.SDK.Helpers;
using KaraW3B.SDK.Helpers.Models.Analyzes;
using KaraW3B.SDK.Interpreters;

namespace KaraW3B.SDK.Tests.Helpers
{
    [TestFixture]
    public class SongValidationHelperTest
    {

        [Test]
        public async Task TestNoSpacesErrors()
        {
            var song = new SongMock();

            var songTestFile =
                new FileInfo(Path.Combine(Directory.GetCurrentDirectory(), "TestFiles", "NoSpaces.txt"));
            Assert.That(songTestFile.Exists, Is.True, $"The test file {songTestFile.FullName} cannot be found");

            Assert.DoesNotThrowAsync((Func<Task>)(() => SongParser.ParseSongAsync(songTestFile, song, CancellationToken.None)), "The song parser throws an exception");

            var errors = await SongValidationHelper.CheckNotesErrorsAsync(song, song.Notes, CancellationToken.None);
            Assert.That(errors,
                Contains.Item(new NoteAnalyzeError("Song notes contain no space for player 1"))
                    .Using<NoteAnalyzeError, NoteAnalyzeError>((a, b) => a.Message == b.Message),
                "We should have an error message regarding missing spaces");
        }
    }
}
