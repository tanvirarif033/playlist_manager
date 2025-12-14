using System;
using System.Collections.Generic;
using System.Linq;

namespace PlaylistManager
{
    public class Playlist
    {
        public string Name { get; set; }
        public List<Song> Songs { get; private set; }

        public Playlist(string name)
        {
            Name = name;
            Songs = new List<Song>();
        }

        public void AddSong(Song song)
        {
            if (!Songs.Contains(song))
            {
                Songs.Add(song);
            }
        }

        public void RemoveSong(Song song)
        {
            Songs.Remove(song);
        }

        public void Shuffle()
        {
            Random rng = new Random();
            int n = Songs.Count;
            while (n > 1)
            {
                n--;
                int k = rng.Next(n + 1);
                Song value = Songs[k];
                Songs[k] = Songs[n];
                Songs[n] = value;
            }
        }

        public void Sort()
        {
            Songs = Songs.OrderBy(s => s.Title).ToList();
        }
    }
}