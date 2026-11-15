using AlbumsUI;
using MusicRentalWinForms;
using System.Diagnostics;
using System.IO;

namespace VibeHive
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnEvents_Click(object sender, EventArgs e)
        {
            EventsForm eventsForm = new EventsForm();
            eventsForm.Show();
        }

        private void btnAlbums_Click(object sender, EventArgs e)
        {
            var albumsForm = new AlbumsForm();
            albumsForm.Show();
        }

        private void btnMusic_Click(object sender, EventArgs e)
        {
            string musicAppPath = @"C:\Users\Jarod\source\repos\VibeHive\MusicRentalWinForms\bin\Debug\MusicRentalWinForms.exe";

            if (File.Exists(musicAppPath))
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = musicAppPath,
                    WorkingDirectory = Path.GetDirectoryName(musicAppPath)!,
                    UseShellExecute = true
                });
            }
            else
            {
                MessageBox.Show("Music Rental application not found!");
            }
        }
    }
}
