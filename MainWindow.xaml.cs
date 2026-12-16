using Microsoft.Win32;
using prakt10.Models;
using System.Collections.ObjectModel;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;

namespace prakt10
{

    public partial class MainWindow : Window
    {
        ObservableCollection<BackupProfile> profiles = new ObservableCollection<BackupProfile>();

        public MainWindow()
        {
            InitializeComponent();
            lvProfiles.ItemsSource = profiles;
        }

        void BrowseSource(object sender, RoutedEventArgs e)
        {
            var d = new OpenFolderDialog();
            if (d.ShowDialog() == true)
                txtSource.Text = d.FolderName;
        }

        void BrowseTarget(object sender, RoutedEventArgs e)
        {
            var d = new OpenFolderDialog();
            if (d.ShowDialog() == true)
                txtTarget.Text = d.FolderName;
        }

        void AddProfile(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtSource.Text) || string.IsNullOrWhiteSpace(txtTarget.Text))
            {
                MessageBox.Show("Заполните все поля");
                return;
            }

            profiles.Add(new BackupProfile
            {
                Name = txtName.Text,
                Source = txtSource.Text,
                Target = txtTarget.Text
            });
            txtStatus.Text = "Профиль добавлен";
        }

        void Duplicate(object sender, RoutedEventArgs e)
        {
            var p = lvProfiles.SelectedItem as BackupProfile;
            if (p == null)
            { 
                MessageBox.Show("Выберите профиль"); 
                return; 
            }
            profiles.Add(p.Clone());
            txtStatus.Text = "Создана копия";
        }

        void Backup(object sender, RoutedEventArgs e)
        {
            var p = lvProfiles.SelectedItem as BackupProfile;
            if (p == null) 
            { 
                MessageBox.Show("Выберите профиль"); 
                return; 
            }

            if (!Directory.Exists(p.Source))
            {
                MessageBox.Show("Папка не найдена");
                return;
            }

            if (!Directory.Exists(p.Target))
                Directory.CreateDirectory(p.Target);

            int count = 0;
            foreach (string file in Directory.GetFiles(p.Source))
            {
                string dest = Path.Combine(p.Target, Path.GetFileName(file));
                File.Copy(file, dest, true);
                count++;
                Logger.Ins.Log("Скопирован " + Path.GetFileName(file));
            }

            Logger.Ins.Log("Готово файлов " + count);
            txtStatus.Text = "Скопировано файлов " + count;
        }

    }
}