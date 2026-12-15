using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace AP2_prepOrder
{
    public partial class SignalerProbleme : UserControl
    {
        private PreparationRepository _repo = new PreparationRepository();
        private Preparation _preparation;
        private LigneCommande? _ligne;
        private UtilisateurConnecte _utilisateur;

        private Action? _surRetour;
        private Action? _surFermer;

        public SignalerProbleme(Preparation preparation, LigneCommande? ligne, UtilisateurConnecte utilisateur)
        {
            InitializeComponent();
            _preparation = preparation;
            _ligne = ligne;
            _utilisateur = utilisateur;

            rbProduitManquant.Checked += TypeProbleme_Changed;
            rbProduitManquant.Unchecked += TypeProbleme_Changed;
            rbProduitEndommage.Checked += TypeProbleme_Changed;
            rbProduitEndommage.Unchecked += TypeProbleme_Changed;
            rbAutre.Checked += TypeProbleme_Changed;
            rbAutre.Unchecked += TypeProbleme_Changed;

            dgPalettesReserve.LoadingRow += dgPalettesReserve_LoadingRow;
            dgDemandesJour.LoadingRow += dgDemandesJour_LoadingRow;

            InitialiserAffichage();
            ChargerDonnees();
        }

        public Action? GetSurRetour()
        {
            return _surRetour;
        }

        public void SetSurRetour(Action? action)
        {
            _surRetour = action;
        }

        public Action? GetSurFermer()
        {
            return _surFermer;
        }

        public void SetSurFermer(Action? action)
        {
            _surFermer = action;
        }

        private void InitialiserAffichage()
        {
            string statut = _preparation.GetStatut();
            lblStatutActuel.Text = "✓  " + statut;

            if (statut == "Terminée")
            {
                bdEtapeTerminee.Background = new SolidColorBrush(Color.FromRgb(22, 101, 52));
                btnTerminerPrep.IsEnabled = false;
            }
            else
            {
                btnTerminerPrep.IsEnabled = true;
            }

            List<LigneCommande> lignes = _repo.GetLignesPreparation(_preparation.GetId());
            int lignesRestantes = 0;
            int i = 0;

            while (i < lignes.Count)
            {
                if (lignes[i].EstPrelevee() == false)
                {
                    lignesRestantes = lignesRestantes + 1;
                }

                i = i + 1;
            }

            lblLignesRestantes.Text = "(" + lignesRestantes + " ligne(s) restante(s))";

            cbProduitConcerne.Items.Clear();
            int j = 0;
            int indexSelection = 0;

            while (j < lignes.Count)
            {
                LigneCommande ligneCourante = lignes[j];
                ComboBoxItem item = new ComboBoxItem();
                item.Content = ligneCourante.GetProduit() + " · " + ligneCourante.GetEmplacement();
                item.Tag = ligneCourante;
                cbProduitConcerne.Items.Add(item);

                if (_ligne != null && ligneCourante.GetProduitId() == _ligne.GetProduitId())
                {
                    indexSelection = j;
                }

                j = j + 1;
            }

            if (cbProduitConcerne.Items.Count > 0)
            {
                cbProduitConcerne.SelectedIndex = indexSelection;
            }

            MettreAJourProduitReappro();
            MettreAJourContoursTypeProbleme();
        }

        private void ChargerDonnees()
        {
            MettreAJourProduitReappro();

            dgPalettesReserve.ItemsSource = new List<string>();
            dgDemandesJour.ItemsSource = new List<string>();
        }

        private void MettreAJourProduitReappro()
        {
            string nomProduit = "-";

            if (cbProduitConcerne.SelectedItem is ComboBoxItem item && item.Tag is LigneCommande ligneSelectionnee)
            {
                nomProduit = ligneSelectionnee.GetProduit();
            }
            else if (_ligne != null)
            {
                nomProduit = _ligne.GetProduit();
            }

            txtProduitReappro.Text = nomProduit;
            lblTitreReserve.Text = "Palettes disponibles en réserve · " + nomProduit;
        }

        private void TypeProbleme_Changed(object sender, RoutedEventArgs e)
        {
            MettreAJourContoursTypeProbleme();
        }

        private void MettreAJourContoursTypeProbleme()
        {
            if (rbProduitManquant != null)
            {
                AppliquerStyleCarteProbleme(bdProduitManquant, rbProduitManquant.IsChecked == true);
            }

            if (rbProduitEndommage != null)
            {
                AppliquerStyleCarteProbleme(bdProduitEndommage, rbProduitEndommage.IsChecked == true);
            }

            if (rbAutre != null)
            {
                AppliquerStyleCarteProbleme(bdAutre, rbAutre.IsChecked == true);
            }
        }

        private void AppliquerStyleCarteProbleme(Border carte, bool estSelectionne)
        {
            if (estSelectionne)
            {
                carte.Background = new SolidColorBrush(Color.FromRgb(254, 242, 242));
                carte.BorderBrush = new SolidColorBrush(Color.FromRgb(200, 30, 30));
                carte.BorderThickness = new Thickness(1.5);
            }
            else
            {
                carte.Background = Brushes.White;
                carte.BorderBrush = new SolidColorBrush(Color.FromRgb(209, 213, 219));
                carte.BorderThickness = new Thickness(1);
            }
        }

        private string GetTypeProblemeSelectionne()
        {
            string typeProbleme = "Produit manquant";

            if (rbProduitEndommage.IsChecked == true)
            {
                typeProbleme = "Produit endommagé";
            }
            else if (rbAutre.IsChecked == true)
            {
                typeProbleme = "Autre";
            }

            return typeProbleme;
        }

        private void cbProduitConcerne_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cbProduitConcerne.SelectedItem is ComboBoxItem item && item.Tag is LigneCommande ligneSelectionnee)
            {
                _ligne = ligneSelectionnee;
            }

            MettreAJourProduitReappro();
        }

        private void btnEnvoyerSignalement_Click(object sender, RoutedEventArgs e)
        {
            string typeProbleme = GetTypeProblemeSelectionne();
            string commentaire = txtCommentaire.Text.Trim();
            int produitId = 0;

            if (_ligne != null)
            {
                produitId = _ligne.GetProduitId();
            }

            string motifComplet = typeProbleme;
            if (!string.IsNullOrWhiteSpace(commentaire))
            {
                motifComplet = typeProbleme + " - " + commentaire;
            }

            string message = _repo.SignalerProblemePicking(_preparation.GetId(), produitId, motifComplet);

            if (!string.IsNullOrWhiteSpace(message))
            {
                MessageBox.Show(message);
            }

            _preparation.SetStatut("Problème signalé");
            lblStatutActuel.Text = "✓  Problème signalé";

            if (_surRetour != null)
            {
                _surRetour.Invoke();
            }
        }

        private void btnNotifierCariste_Click(object sender, RoutedEventArgs e)
        {
            int produitId = 0;

            if (_ligne != null)
            {
                produitId = _ligne.GetProduitId();
            }

            string message = _repo.SignalerProblemePicking(_preparation.GetId(), produitId, _utilisateur.Id);

            if (!string.IsNullOrWhiteSpace(message))
            {
                MessageBox.Show(message);
            }

            ChargerDonnees();
        }

        private void btnTerminerPrep_Click(object sender, RoutedEventArgs e)
        {
            string message = _repo.TerminerPreparation(_preparation.GetId());

            if (!string.IsNullOrWhiteSpace(message))
            {
                MessageBox.Show(message);
            }

            if (message.ToLower().Contains("terminee") || message.ToLower().Contains("terminée"))
            {
                _preparation.SetStatut("Terminée");
                InitialiserAffichage();

                if (_surRetour != null)
                {
                    _surRetour.Invoke();
                }
            }
        }

        private void btnAnnuler_Click(object sender, RoutedEventArgs e)
        {
            if (_surFermer != null)
            {
                _surFermer.Invoke();
            }
            else if (_surRetour != null)
            {
                _surRetour.Invoke();
            }
        }

        private void dgPalettesReserve_LoadingRow(object? sender, DataGridRowEventArgs e)
        {
            e.Row.Background = Brushes.White;
        }

        private void dgDemandesJour_LoadingRow(object? sender, DataGridRowEventArgs e)
        {
            e.Row.Background = Brushes.White;
        }
    }
}