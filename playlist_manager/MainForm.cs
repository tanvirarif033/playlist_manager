using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace PlaylistManager
{
    public partial class MainForm : Form
    {
        private List<Playlist> playlists = new List<Playlist>();
        private Playlist currentPlaylist = null;

        public MainForm()
        {
            InitializeComponent();
            InitializeUI();
        }

        private void InitializeUI()
        {
            // Set up list views
            playlistListView.View = View.Details;
            playlistListView.Columns.Add("Playlists", 200);

            songsListView.View = View.Details;
            songsListView.Columns.Add("Title", 150);
            songsListView.Columns.Add("Artist", 120);
            songsListView.Columns.Add("Duration", 80);
            songsListView.Columns.Add("File Path", 250);

            // Set up buttons
            btnNewPlaylist.Click += (s, e) => CreateNewPlaylist();
            btnAddSongs.Click += (s, e) => AddSongsToPlaylist();
            btnRemoveSong.Click += (s, e) => RemoveSelectedSong();
            btnSavePlaylist.Click += (s, e) => SavePlaylist();
            btnLoadPlaylist.Click += (s, e) => LoadPlaylist();
            btnShuffle.Click += (s, e) => ShufflePlaylist();
            btnSort.Click += (s, e) => SortPlaylist();

            // Search functionality
            txtSearch.TextChanged += (s, e) => FilterSongs();

            // Playlist selection
            playlistListView.SelectedIndexChanged += (s, e) => LoadSelectedPlaylist();
        }

        private void CreateNewPlaylist()
        {
            string playlistName = ShowInputDialog("Enter playlist name:", "New Playlist");
            if (!string.IsNullOrWhiteSpace(playlistName))
            {
                var playlist = new Playlist(playlistName);
                playlists.Add(playlist);
                UpdatePlaylistList();
            }
        }

        private string ShowInputDialog(string text, string caption)
        {
            Form prompt = new Form()
            {
                Width = 300,
                Height = 150,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                Text = caption,
                StartPosition = FormStartPosition.CenterScreen
            };

            Label textLabel = new Label() { Left = 20, Top = 20, Text = text, AutoSize = true };
            TextBox textBox = new TextBox() { Left = 20, Top = 50, Width = 260 };
            Button confirmation = new Button() { Text = "OK", Left = 110, Width = 100, Top = 80, DialogResult = DialogResult.OK };

            confirmation.Click += (sender, e) => { prompt.Close(); };

            prompt.Controls.Add(textBox);
            prompt.Controls.Add(confirmation);
            prompt.Controls.Add(textLabel);
            prompt.AcceptButton = confirmation;

            return prompt.ShowDialog() == DialogResult.OK ? textBox.Text : "";
        }

        private void AddSongsToPlaylist()
        {
            if (currentPlaylist == null)
            {
                MessageBox.Show("Please select or create a playlist first.");
                return;
            }

            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "Audio Files|*.mp3;*.wav;*.aac;*.wma;*.m4a;*.flac",
                Multiselect = true
            };

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                foreach (string filePath in openFileDialog.FileNames)
                {
                    try
                    {
                        var song = new Song(filePath);
                        currentPlaylist.AddSong(song);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error loading file {filePath}: {ex.Message}");
                    }
                }
                UpdateSongsList();
            }
        }

        private void RemoveSelectedSong()
        {
            if (currentPlaylist == null || songsListView.SelectedItems.Count == 0) return;

            foreach (ListViewItem item in songsListView.SelectedItems)
            {
                currentPlaylist.RemoveSong(item.Tag as Song);
            }
            UpdateSongsList();
        }

        private void SavePlaylist()
        {
            if (currentPlaylist == null)
            {
                MessageBox.Show("No playlist selected.");
                return;
            }

            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "Playlist Files|*.json",
                DefaultExt = "json",
                FileName = $"{currentPlaylist.Name}.json"
            };

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string json = JsonConvert.SerializeObject(currentPlaylist, Newtonsoft.Json.Formatting.Indented);
                    File.WriteAllText(saveFileDialog.FileName, json);
                    MessageBox.Show("Playlist saved successfully!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error saving playlist: {ex.Message}");
                }
            }
        }

        private void LoadPlaylist()
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "Playlist Files|*.json",
                Multiselect = false
            };

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string json = File.ReadAllText(openFileDialog.FileName);
                    var playlist = JsonConvert.DeserializeObject<Playlist>(json);

                    // Check if we already have a playlist with this name
                    var existing = playlists.FirstOrDefault(p => p.Name == playlist.Name);
                    if (existing != null)
                    {
                        if (MessageBox.Show($"A playlist named '{playlist.Name}' already exists. Replace it?",
                            "Duplicate Playlist", MessageBoxButtons.YesNo) == DialogResult.No)
                        {
                            return;
                        }
                        playlists.Remove(existing);
                    }

                    playlists.Add(playlist);
                    UpdatePlaylistList();

                    // Select the loaded playlist
                    foreach (ListViewItem item in playlistListView.Items)
                    {
                        if (item.Text == playlist.Name)
                        {
                            item.Selected = true;
                            break;
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error loading playlist: {ex.Message}");
                }
            }
        }

        private void ShufflePlaylist()
        {
            if (currentPlaylist == null) return;
            currentPlaylist.Shuffle();
            UpdateSongsList();
        }

        private void SortPlaylist()
        {
            if (currentPlaylist == null) return;
            currentPlaylist.Sort();
            UpdateSongsList();
        }

        private void FilterSongs()
        {
            if (currentPlaylist == null) return;

            string searchTerm = txtSearch.Text.ToLower();
            songsListView.Items.Clear();

            foreach (var song in currentPlaylist.Songs.Where(s =>
                s.Title.ToLower().Contains(searchTerm) ||
                s.Artist.ToLower().Contains(searchTerm)))
            {
                var item = new ListViewItem(song.Title);
                item.SubItems.Add(song.Artist);
                item.SubItems.Add(song.Duration.ToString(@"mm\:ss"));
                item.SubItems.Add(song.FilePath);
                item.Tag = song;
                songsListView.Items.Add(item);
            }
        }

        private void LoadSelectedPlaylist()
        {
            if (playlistListView.SelectedItems.Count == 0)
            {
                currentPlaylist = null;
                songsListView.Items.Clear();
                return;
            }

            string playlistName = playlistListView.SelectedItems[0].Text;
            currentPlaylist = playlists.FirstOrDefault(p => p.Name == playlistName);
            UpdateSongsList();
        }

        private void UpdatePlaylistList()
        {
            playlistListView.Items.Clear();
            foreach (var playlist in playlists)
            {
                playlistListView.Items.Add(playlist.Name);
            }
        }

        private void UpdateSongsList()
        {
            songsListView.Items.Clear();
            if (currentPlaylist == null) return;

            foreach (var song in currentPlaylist.Songs)
            {
                var item = new ListViewItem(song.Title);
                item.SubItems.Add(song.Artist);
                item.SubItems.Add(song.Duration.ToString(@"mm\:ss"));
                item.SubItems.Add(song.FilePath);
                item.Tag = song;
                songsListView.Items.Add(item);
            }

            lblPlaylistInfo.Text = $"{currentPlaylist.Name} - {currentPlaylist.Songs.Count} songs";
        }
    }
}