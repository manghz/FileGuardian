using Microsoft.Win32;
using Ookii.Dialogs.Wpf;
using System;
using System.Diagnostics.Eventing.Reader;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace FileGuardian
{
    /// <summary>
    /// Ventana principal de la aplicación FileGuardia.
    /// Se encarga de gestionar la interfaz WPF y coordinar el monitor de integridad.
    /// </summary>
    public partial class MainWindow : Window
    {
        // Monitor de archivos del sistema
        private FileSystemWatcher watcher;
        //Objeto encargado de almacenar los hashes
        private StateManager state;
        //Inicializa la ventana principal 
        public MainWindow()
        {
            InitializeComponent();
            state = new StateManager("state.json");
            dgState.ItemsSource = state.FileHashes;
        }
        //Evento que abre un selector de carpetas y activa o desactiva el botón de "Iniciar"
        private void SelectFolder_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new VistaFolderBrowserDialog();
            bool? result = dialog.ShowDialog();

            if (result == true)    //el usuario seleccionó carpeta
            {
                txtFolder.Text = dialog.SelectedPath;
                btnStart.IsEnabled = true;
            }
            else                   //el usuario canceló o cerró con la X
            {
                txtFolder.Text = "";       
                btnStart.IsEnabled = false;
            }
        }

        //Botón principal que incia o detiene el monitoreo según el estado actual
        private void StartMonitor_Click(object sender, RoutedEventArgs e)
        {
            if (watcher == null)
            {
                StartMonitoring();
                btnStart.Content = "Detener";
                txtFolder.IsEnabled = false;
            }
            else
            {
                watcher.EnableRaisingEvents = false;
                watcher = null;
                btnStart.Content = "Iniciar";
                txtFolder.IsEnabled = true;
            }
        }

        //Inicia el FileSystemWatcher y construye el estado inicial de hashes

        private void StartMonitoring()
        {
            string folder = txtFolder.Text;
            if (!Directory.Exists(folder))
            {
                System.Windows.MessageBox.Show("La carpeta no existe.");
                return;
            }
            //Configuracion del watcher
            watcher = new FileSystemWatcher(folder);
            watcher.NotifyFilter = NotifyFilters.FileName | NotifyFilters.LastWrite;
            watcher.Created += OnCreated;
            watcher.Changed += OnChanged;
            watcher.Deleted += OnDeleted;

            //Genera un hash de todos los archivos
            foreach (var file in Directory.GetFiles(folder))
            {
                if (!state.FileHashes.ContainsKey(file))
                    state.FileHashes[file] = FileHasher.ComputeHash(file);
            }
            state.Save();

            dgState.ItemsSource = null;
            dgState.ItemsSource = state.FileHashes;

            watcher.EnableRaisingEvents = true;

            Log("Monitoreo iniciado.");
        }
        //Maneja eventos de creación de archivos.
        //Calcula hash y actualiza estado + UI
        private void OnCreated(object s, FileSystemEventArgs e)
        {
            Dispatcher.Invoke(() =>
            {
                string hash = FileHasher.ComputeHash(e.FullPath);
                state.FileHashes[e.FullPath] = hash;
                state.Save();
                dgState.ItemsSource = null;
                dgState.ItemsSource = state.FileHashes;

                Log($"[CREADO] {e.Name}");
            });
        }

        //Maneja eventos de modificacion de archivos y recalcula el hash, este lo guarda si el archivo aún existe
        private void OnChanged(object s, FileSystemEventArgs e)
        {
            Dispatcher.Invoke(() =>
            {
                if (!File.Exists(e.FullPath)) return;

                string newHash = FileHasher.ComputeHash(e.FullPath);
                state.FileHashes[e.FullPath] = newHash;
                state.Save();
                dgState.ItemsSource = null;
                dgState.ItemsSource = state.FileHashes;

                Log($"[MODIFICADO] {e.Name}");
            });
        }
        //Maneja eventos de eliminacion de archivos
        private void OnDeleted(object s, FileSystemEventArgs e)
        {
            Dispatcher.Invoke(() =>
            {
                state.FileHashes.Remove(e.FullPath);
                state.Save();

                dgState.ItemsSource = null;
                dgState.ItemsSource = state.FileHashes;

                Log($"[ELIMINADO] {e.Name}");
            });
        }
        //Registra mensajes en el ListBox de la UI y en el archivo log.txt
        private void Log(string message)
        {
            string line = $"{DateTime.Now:HH:mm:ss} - {message}";
            lstLog.Items.Add(line);
            File.AppendAllText("log.txt", line + Environment.NewLine);
        }
    }
}