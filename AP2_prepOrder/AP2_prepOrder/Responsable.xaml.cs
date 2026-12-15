using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Globalization;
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
using System.Windows.Shapes;

namespace AP2_prepOrder
{
    /// <summary>
    /// Interaction logic for Responsable.xaml
    /// </summary>
    public partial class Responsable : UserControl
    {
        private List<string[]> lesDonnees = new();
        public Responsable()
        {
            InitializeComponent();
        }

        private async void Parcourir_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog
            {
                Title = "Sélectionner un fichier CSV",
                Filter = "Fichiers CSV (*.csv)|*.csv",
                DefaultExt = ".csv",
                AddExtension = true,
                CheckFileExists = true,
                InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile)
            };
            if (dialog.ShowDialog() != true)
                return;

            FilePathTextBox.Text = dialog.FileName;
            lesDonnees = await Task.Run(() =>LireCsvEnListe(dialog.FileName, ','));

            LignesListView.ItemsSource = null;
            LignesListView.Items.Clear();
            foreach (string[] ligne in lesDonnees)
            {
                LignesListView.Items.Add(ligne);
            }
            ValidCountBadgeText.Text = $"{lesDonnees.Count} ligne(s) valide(s)";
            ValidateButton.IsEnabled = lesDonnees.Count > 0;
        }

            private static List<string[]> LireCsvEnListe(string cheminFichier, char separateur)
        {
            var lignes = new List<string[]>();

            using var reader = new StreamReader(cheminFichier, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);

            // Ignorer la première ligne (noms des colonnes)
            if (reader.ReadLine() == null)
                return lignes;

            string? ligne;
            while ((ligne = reader.ReadLine()) != null)
            {
                if (string.IsNullOrWhiteSpace(ligne))
                    continue;

                string[] colonnes = ligne.Split(separateur);
                if (colonnes.Length < 4)
                    continue;

                string cleProduit = colonnes[0].Trim();
                string nomProduit = colonnes[1].Trim();
                int.TryParse(colonnes[2].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int quantite);
                string zone = colonnes[3].Trim();

                lignes.Add(new[] { cleProduit, nomProduit, quantite.ToString(), zone });
            }

            return lignes;
        }

        private async void ValiderImport_Click(object sender, RoutedEventArgs e)
        {
            if (lesDonnees.Count == 0)
            {
                MessageBox.Show("Aucune ligne à importer.", "Import", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            ValidateButton.IsEnabled = false;

            try
            {
                var bdd = new BDD();
                int nbTraitees = await bdd.ImporterDonneesCsv(lesDonnees);

                MessageBox.Show($"{nbTraitees} ligne(s) traitée(s) via la procédure stockée.", "Succès", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                ValidateButton.IsEnabled = true;
                MessageBox.Show($"Erreur lors de l'import : {ex.Message}", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
