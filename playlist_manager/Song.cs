using System;
using System.IO;
using TagLib;

namespace PlaylistManager
{
    public class Song
    {
        public string FilePath { get; set; }
        public string Title { get; set; }
        public string Artist { get; set; }
        public TimeSpan Duration { get; set; }

        public Song(string filePath)
        {
            FilePath = filePath;

            try
            {
                // Use TagLib to read metadata
                var file = TagLib.File.Create(filePath);
                Title = string.IsNullOrWhiteSpace(file.Tag.Title) ? Path.GetFileNameWithoutExtension(filePath) : file.Tag.Title;
                Artist = string.IsNullOrWhiteSpace(file.Tag.FirstPerformer) ? "Unknown Artist" : file.Tag.FirstPerformer;
                Duration = file.Properties.Duration;
            }
            catch
            {
                // Fallback if TagLib fails
                Title = Path.GetFileNameWithoutExtension(filePath);
                Artist = "Unknown Artist";
                Duration = TimeSpan.Zero;
            }
        }

        public override bool Equals(object obj)
        {
            return obj is Song song && FilePath.Equals(song.FilePath);
        }

        public override int GetHashCode()
        {
            return FilePath.GetHashCode();
        }
    }
}