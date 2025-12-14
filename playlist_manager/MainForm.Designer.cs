namespace PlaylistManager
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.playlistListView = new System.Windows.Forms.ListView();
            this.songsListView = new System.Windows.Forms.ListView();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnNewPlaylist = new System.Windows.Forms.Button();
            this.btnAddSongs = new System.Windows.Forms.Button();
            this.btnRemoveSong = new System.Windows.Forms.Button();
            this.btnSavePlaylist = new System.Windows.Forms.Button();
            this.btnLoadPlaylist = new System.Windows.Forms.Button();
            this.btnShuffle = new System.Windows.Forms.Button();
            this.btnSort = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.lblPlaylistInfo = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();

            // splitContainer1
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";

            // splitContainer1.Panel1
            this.splitContainer1.Panel1.Controls.Add(this.playlistListView);
            this.splitContainer1.Panel1.Controls.Add(this.panel1);

            // splitContainer1.Panel2
            this.splitContainer1.Panel2.Controls.Add(this.songsListView);
            this.splitContainer1.Panel2.Controls.Add(this.panel2);
            this.splitContainer1.Size = new System.Drawing.Size(984, 561);
            this.splitContainer1.SplitterDistance = 328;
            this.splitContainer1.TabIndex = 0;

            // playlistListView
            this.playlistListView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.playlistListView.FullRowSelect = true;
            this.playlistListView.HideSelection = false;
            this.playlistListView.Location = new System.Drawing.Point(0, 0);
            this.playlistListView.Name = "playlistListView";
            this.playlistListView.Size = new System.Drawing.Size(328, 511);
            this.playlistListView.TabIndex = 0;

            // songsListView
            this.songsListView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.songsListView.FullRowSelect = true;
            this.songsListView.HideSelection = false;
            this.songsListView.Location = new System.Drawing.Point(0, 50);
            this.songsListView.Name = "songsListView";
            this.songsListView.Size = new System.Drawing.Size(652, 511);
            this.songsListView.TabIndex = 0;

            // panel1
            this.panel1.Controls.Add(this.btnNewPlaylist);
            this.panel1.Controls.Add(this.btnLoadPlaylist);
            this.panel1.Controls.Add(this.btnSavePlaylist);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel1.Location = new System.Drawing.Point(0, 511);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(328, 50);
            this.panel1.TabIndex = 1;

            // btnNewPlaylist
            this.btnNewPlaylist.Location = new System.Drawing.Point(12, 14);
            this.btnNewPlaylist.Name = "btnNewPlaylist";
            this.btnNewPlaylist.Size = new System.Drawing.Size(90, 23);
            this.btnNewPlaylist.TabIndex = 0;
            this.btnNewPlaylist.Text = "New Playlist";
            this.btnNewPlaylist.UseVisualStyleBackColor = true;

            // btnAddSongs
            this.btnAddSongs.Location = new System.Drawing.Point(12, 14);
            this.btnAddSongs.Name = "btnAddSongs";
            this.btnAddSongs.Size = new System.Drawing.Size(90, 23);
            this.btnAddSongs.TabIndex = 1;
            this.btnAddSongs.Text = "Add Songs";
            this.btnAddSongs.UseVisualStyleBackColor = true;

            // btnRemoveSong
            this.btnRemoveSong.Location = new System.Drawing.Point(108, 14);
            this.btnRemoveSong.Name = "btnRemoveSong";
            this.btnRemoveSong.Size = new System.Drawing.Size(90, 23);
            this.btnRemoveSong.TabIndex = 2;
            this.btnRemoveSong.Text = "Remove Song";
            this.btnRemoveSong.UseVisualStyleBackColor = true;

            // btnSavePlaylist
            this.btnSavePlaylist.Location = new System.Drawing.Point(108, 14);
            this.btnSavePlaylist.Name = "btnSavePlaylist";
            this.btnSavePlaylist.Size = new System.Drawing.Size(90, 23);
            this.btnSavePlaylist.TabIndex = 1;
            this.btnSavePlaylist.Text = "Save Playlist";
            this.btnSavePlaylist.UseVisualStyleBackColor = true;

            // btnLoadPlaylist
            this.btnLoadPlaylist.Location = new System.Drawing.Point(204, 14);
            this.btnLoadPlaylist.Name = "btnLoadPlaylist";
            this.btnLoadPlaylist.Size = new System.Drawing.Size(90, 23);
            this.btnLoadPlaylist.TabIndex = 2;
            this.btnLoadPlaylist.Text = "Load Playlist";
            this.btnLoadPlaylist.UseVisualStyleBackColor = true;

            // btnShuffle
            this.btnShuffle.Location = new System.Drawing.Point(300, 14);
            this.btnShuffle.Name = "btnShuffle";
            this.btnShuffle.Size = new System.Drawing.Size(90, 23);
            this.btnShuffle.TabIndex = 3;
            this.btnShuffle.Text = "Shuffle";
            this.btnShuffle.UseVisualStyleBackColor = true;

            // btnSort
            this.btnSort.Location = new System.Drawing.Point(396, 14);
            this.btnSort.Name = "btnSort";
            this.btnSort.Size = new System.Drawing.Size(90, 23);
            this.btnSort.TabIndex = 4;
            this.btnSort.Text = "Sort";
            this.btnSort.UseVisualStyleBackColor = true;

            // panel2
            this.panel2.Controls.Add(this.lblPlaylistInfo);
            this.panel2.Controls.Add(this.label1);
            this.panel2.Controls.Add(this.txtSearch);
            this.panel2.Controls.Add(this.btnAddSongs);
            this.panel2.Controls.Add(this.btnRemoveSong);
            this.panel2.Controls.Add(this.btnShuffle);
            this.panel2.Controls.Add(this.btnSort);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(652, 50);
            this.panel2.TabIndex = 1;

            // txtSearch
            this.txtSearch.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSearch.Location = new System.Drawing.Point(492, 16);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(150, 20);
            this.txtSearch.TabIndex = 5;

            // label1
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(492, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(44, 13);
            this.label1.TabIndex = 6;
            this.label1.Text = "Search:";

            // lblPlaylistInfo
            this.lblPlaylistInfo.AutoSize = true;
            this.lblPlaylistInfo.Location = new System.Drawing.Point(12, 0);
            this.lblPlaylistInfo.Name = "lblPlaylistInfo";
            this.lblPlaylistInfo.Size = new System.Drawing.Size(0, 13);
            this.lblPlaylistInfo.TabIndex = 7;

            // MainForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(984, 561);
            this.Controls.Add(this.splitContainer1);
            this.Name = "MainForm";
            this.Text = "Playlist Manager";
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.ListView playlistListView;
        private System.Windows.Forms.ListView songsListView;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnNewPlaylist;
        private System.Windows.Forms.Button btnAddSongs;
        private System.Windows.Forms.Button btnRemoveSong;
        private System.Windows.Forms.Button btnSavePlaylist;
        private System.Windows.Forms.Button btnLoadPlaylist;
        private System.Windows.Forms.Button btnShuffle;
        private System.Windows.Forms.Button btnSort;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblPlaylistInfo;
    }
}