using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace AP2_prepOrder
{
    public partial class DetailPreparation : UserControl
    {
        private PreparationRepository _repo = new PreparationRepository();
        private Preparation _preparation;
        private UtilisateurConnecte _utilisateur;

        private LigneCommande? _ligneActive;
        private Action? _surRetour;
        private Action<Preparation, LigneCommande?>? _surSignalerProbleme;

        public DetailPreparation(Preparation preparation, UtilisateurConnecte utilisateur)
        {
            InitializeComponent();
            _preparation = preparation;
            _utilisateur = utilisateur;

            lblNumeroPrep.Text = _preparation.GetNumero();
            lblCommandePrep.Text = "Commande " + _preparation.GetCommande();
            lblMagasinPrep.Text = _preparation.GetMagasin();
            lblZonePrep.Text = _preparation.GetZone();
            MettreAJourBadgeStatut();

            dgLignes.LoadingRow += dgLignes_LoadingRow;
            ChargerLignes();
        }

        public Action? GetSurRetour()
        {
            return _surRetour;
        }

        public void SetSurRetour(Action? action)
        {
            _surRetour = action;
        }

        public Action<Preparation, LigneCommande?>? GetSurSignalerProbleme()
        {
            return _surSignalerProbleme;
        }

        public void SetSurSignalerProbleme(Action<Preparation, LigneCommande?>? action)
        {
            _surSignalerProbleme = action;
        }

        private void MettreAJourBadgeStatut()
        {
            string statut = _preparation.GetStatut();
            lblStatutPrep.Text = "• " + statut;

            if (statut == "En cours")
            {
                bdStatutPrep.Background = new SolidColorBrush(Color.FromRgb(236, 253, 243));
                lblStatutPrep.Foreground = new SolidColorBrush(Color.FromRgb(2, 122, 72));
            }
            else if (statut == "Problème signalé")
            {
                bdStatutPrep.Background = new SolidColorBrush(Color.FromRgb(254, 243, 199));
                lblStatutPrep.Foreground = new SolidColorBrush(Color.FromRgb(180, 83, 9));
            }
            else if (statut == "Terminée")
            {
                bdStatutPrep.Background = new SolidColorBrush(Color.FromRgb(242, 244, 247));
                lblStatutPrep.Foreground = new SolidColorBrush(Color.FromRgb(71, 84, 103));
            }
            else
            {
                bdStatutPrep.Background = new SolidColorBrush(Color.FromRgb(239, 246, 255));
                lblStatutPrep.Foreground = new SolidColorBrush(Color.FromRgb(29, 78, 216));
            }
        }

        public void ChargerLignes()
        {
            List<LigneCommande> lignes = _repo.GetLignesPreparation(_preparation.GetId());
            List<LigneDetailAffichage> lignesAffichage = new List<LigneDetailAffichage>();

            int nbPrelevees = 0;
            int totalArticles = 0;
            int indexActive = -1;

            int i = 0;
            // Repère la première ligne non prélevée pour la sélectionner par défaut
            while (i < lignes.Count)
            {
                LigneCommande ligne = lignes[i];
                totalArticles = totalArticles + ligne.GetQuantiteAPrelever();

                if (ligne.EstPrelevee())
                {
                    nbPrelevees = nbPrelevees + 1;
                }
                else if (indexActive == -1)
                {
                    indexActive = i;
                }

                i = i + 1;
            }

            if (indexActive == -1 && lignes.Count > 0)
            {
                indexActive = lignes.Count - 1;
            }

            if (indexActive >= 0 && indexActive < lignes.Count)
            {
                _ligneActive = lignes[indexActive];
            }
            else
            {
                _ligneActive = null;
            }

            bool statutAutorise = (_preparation.GetStatut() == "En cours") || (_preparation.GetStatut() == "Problème signalé");
            int j = 0;
            while (j < lignes.Count)
            {
                bool estActive = statutAutorise && (lignes[j].EstPrelevee() == false);
                lignesAffichage.Add(new LigneDetailAffichage(lignes[j], estActive));
                j = j + 1;
            }

            dgLignes.ItemsSource = lignesAffichage;

            lblResumeCompteurs.Text = lignes.Count + " lignes · " + totalArticles + " articles";
            lblAvancementTexte.Text = "Avancement : " + nbPrelevees + " lignes sur " + lignes.Count;

            if (lignes.Count > 0)
            {
                pbAvancement.Maximum = lignes.Count;
            }
            else
            {
                pbAvancement.Maximum = 1;
            }

            pbAvancement.Value = nbPrelevees;
            // Active le bouton Terminer uniquement si toutes les lignes ont été prélevées
            if (statutAutorise && lignes.Count > 0 && nbPrelevees >= lignes.Count)
            {
                btnTerminerPreparation.IsEnabled = true;
            }
            else
            {
                btnTerminerPreparation.IsEnabled = false;
            }

            MettreAJourBadgeStatut();
            MettreAJourBarreStock();
        }

        private void dgLignes_LoadingRow(object? sender, DataGridRowEventArgs e)
        {
            if (e.Row.Item is LigneDetailAffichage item)
            {
                if (item.GetEstLigneActive())
                {
                    e.Row.Background = new SolidColorBrush(Color.FromRgb(255, 251, 235));
                }
                else
                {
                    e.Row.Background = Brushes.White;
                }

                Dispatcher.BeginInvoke(
                    new Action(delegate
                    {
                        RemplirLigneDataGrid(e.Row, item);
                    }),
                    System.Windows.Threading.DispatcherPriority.Loaded
                );
            }
            else
            {
                e.Row.Background = Brushes.White;
            }
        }

        private void RemplirLigneDataGrid(DataGridRow row, LigneDetailAffichage item)
        {
            if (dgLignes.Columns.Count >= 7)
            {
                TextBlock? tbOrdre = TrouverPremierEnfant<TextBlock>(dgLignes.Columns[0].GetCellContent(row));
                if (tbOrdre != null)
                {
                    tbOrdre.Text = item.GetOrdrePicking().ToString();
                }

                TextBlock? tbProduit = TrouverPremierEnfant<TextBlock>(dgLignes.Columns[1].GetCellContent(row));
                if (tbProduit != null)
                {
                    tbProduit.Text = item.GetProduit();
                }

                TextBlock? tbEmplacement = TrouverPremierEnfant<TextBlock>(dgLignes.Columns[2].GetCellContent(row));
                if (tbEmplacement != null)
                {
                    tbEmplacement.Text = item.GetEmplacement();
                }

                TextBlock? tbQtePrelever = TrouverPremierEnfant<TextBlock>(dgLignes.Columns[3].GetCellContent(row));
                if (tbQtePrelever != null)
                {
                    tbQtePrelever.Text = item.GetQuantiteAPrelever().ToString();
                }

                DependencyObject? contenuPreleve = dgLignes.Columns[4].GetCellContent(row);
                TextBlock? tbQtePrelevee = TrouverPremierEnfant<TextBlock>(contenuPreleve);
                TextBox? txtSaisie = TrouverPremierEnfant<TextBox>(contenuPreleve);

                if (tbQtePrelevee != null)
                {
                    tbQtePrelevee.Text = item.GetQuantitePrelevee().ToString();
                    tbQtePrelevee.Visibility = item.GetAfficherTextePreleve();
                }

                if (txtSaisie != null)
                {
                    txtSaisie.Tag = item;
                    txtSaisie.Text = item.GetSaisieQuantite();
                    txtSaisie.Visibility = item.GetAfficherChampSaisie();
                }

                DependencyObject? contenuEtat = dgLignes.Columns[5].GetCellContent(row);
                Border? bdEtat = TrouverPremierEnfant<Border>(contenuEtat);
                TextBlock? tbEtat = TrouverPremierEnfant<TextBlock>(contenuEtat);

                if (bdEtat != null)
                {
                    bdEtat.Background = item.GetCouleurFondEtat();
                }

                if (tbEtat != null)
                {
                    tbEtat.Text = item.GetEtatBadge();
                    tbEtat.Foreground = item.GetCouleurTexteEtat();
                }

                Button? btnValider = TrouverPremierEnfant<Button>(dgLignes.Columns[6].GetCellContent(row));
                if (btnValider != null)
                {
                    btnValider.Tag = item;
                    btnValider.Visibility = item.GetAfficherBoutonValider();
                }
            }
        }

        private T? TrouverPremierEnfant<T>(DependencyObject? parent) where T : DependencyObject
        {
            T? resultat = null;

            if (parent != null)
            {
                if (parent is T elementDirect)
                {
                    resultat = elementDirect;
                }
                else
                {
                    int count = VisualTreeHelper.GetChildrenCount(parent);
                    int i = 0;

                    while (i < count && resultat == null)
                    {
                        DependencyObject enfant = VisualTreeHelper.GetChild(parent, i);
                        resultat = TrouverPremierEnfant<T>(enfant);
                        i = i + 1;
                    }
                }
            }

            return resultat;
        }

        private void txtSaisieQuantite_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (sender is TextBox txt && txt.Tag is LigneDetailAffichage item)
            {
                item.SetSaisieQuantite(txt.Text);
            }
        }

        private void dgLignes_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgLignes.SelectedItem is LigneDetailAffichage item)
            {
                _ligneActive = item.GetSource();
                MettreAJourBarreStock();
            }
        }

        private void MettreAJourBarreStock()
        {
            if (_ligneActive != null)
            {
                lblStockEtRegle.Text = "Stock restant au picking pour " + _ligneActive.GetProduit() + " : " + _ligneActive.GetStockPickingRestant() + " · le bouton « Terminer » s'active quand toutes les lignes sont prélevées.";
            }
            else
            {
                lblStockEtRegle.Text = "Stock restant au picking : - · le bouton « Terminer » s'active quand toutes les lignes sont prélevées.";
            }
        }


        private void btnValiderLigne_Click(object sender, RoutedEventArgs e)
        {
            Button? btn = sender as Button;
            LigneDetailAffichage? item = btn?.Tag as LigneDetailAffichage;
            // Vérifie que la quantité saisie est un nombre valide compris entre 1 et la quantité demandée
            if (item == null)
            {
                MessageBox.Show("Aucune ligne sélectionnée.");
            }
            else
            {
                LigneCommande ligne = item.GetSource();
                int qtePrelevee = 0;
                bool saisieValide = int.TryParse(item.GetSaisieQuantite().Trim(), out qtePrelevee);

                if (saisieValide == false)
                {
                    MessageBox.Show("Veuillez saisir une quantité valide.");
                }
                else if (qtePrelevee <= 0 || ligne.QuantiteValide(qtePrelevee) == false)
                {
                    MessageBox.Show("La quantité prélevée doit être comprise entre 1 et " + ligne.GetQuantiteAPrelever() + ".");
                }
                else
                {
                    string message = _repo.ValiderPrelevementLigne(
                        ligne.GetPreparationId(),
                        ligne.GetProduitId(),
                        qtePrelevee
                    );

                    if (!string.IsNullOrWhiteSpace(message))
                    {
                        MessageBox.Show(message);
                    }

                    ChargerLignes();
                }
            }
        }

        private void btnSignalerProbleme_Click(object sender, RoutedEventArgs e)
        {
            if (_surSignalerProbleme != null)
            {
                _surSignalerProbleme.Invoke(_preparation, _ligneActive);
            }
            else
            {
                // Ouvre l'écran de signalement en lui transmettant la préparation et la ligne concernée
            }
        }

        private void btnTerminerPreparation_Click(object sender, RoutedEventArgs e)
        {
            string message = _repo.TerminerPreparation(_preparation.GetId());

            if (!string.IsNullOrWhiteSpace(message))
            {
                MessageBox.Show(message);
            }

            if (message.ToLower().Contains("terminee") || message.ToLower().Contains("terminée"))
            {
                _preparation.SetStatut("Terminée");
                MettreAJourBadgeStatut();
                if (_surRetour != null)
                {
                    _surRetour.Invoke();
                }
                else
                {
                    ChargerLignes();
                }
            }
            else
            {
                ChargerLignes();
            }
        }

        private class LigneDetailAffichage
        {
            private LigneCommande _source;
            private bool _estLigneActive;
            private string _saisieQuantite;

            public LigneDetailAffichage(LigneCommande source, bool estLigneActive)
            {
                _source = source;
                _estLigneActive = estLigneActive;
                _saisieQuantite = source.GetQuantiteAPrelever().ToString();
            }

            public LigneCommande GetSource()
            {
                return _source;
            }

            public bool GetEstLigneActive()
            {
                return _estLigneActive;
            }

            public int GetOrdrePicking()
            {
                return _source.GetOrdrePicking();
            }

            public string GetProduit()
            {
                return _source.GetProduit();
            }

            public string GetEmplacement()
            {
                return _source.GetEmplacement();
            }

            public int GetQuantiteAPrelever()
            {
                return _source.GetQuantiteAPrelever();
            }

            public int GetQuantitePrelevee()
            {
                return _source.GetQuantitePrelevee();
            }

            public string GetSaisieQuantite()
            {
                return _saisieQuantite;
            }

            public void SetSaisieQuantite(string valeur)
            {
                _saisieQuantite = valeur;
            }

            public Visibility GetAfficherChampSaisie()
            {
                Visibility visibilite = Visibility.Collapsed;

                if (_estLigneActive)
                {
                    visibilite = Visibility.Visible;
                }

                return visibilite;
            }

            public Visibility GetAfficherTextePreleve()
            {
                Visibility visibilite = Visibility.Visible;

                if (_estLigneActive)
                {
                    visibilite = Visibility.Collapsed;
                }

                return visibilite;
            }

            public Visibility GetAfficherBoutonValider()
            {
                Visibility visibilite = Visibility.Collapsed;

                if (_estLigneActive)
                {
                    visibilite = Visibility.Visible;
                }

                return visibilite;
            }

            public string GetEtatBadge()
            {
                string etat = "• À prélever";

                if (_source.EstPrelevee())
                {
                    etat = "• Prélevé";
                }

                return etat;
            }

            public Brush GetCouleurFondEtat()
            {
                Brush couleur = new SolidColorBrush(Color.FromRgb(242, 244, 247));

                if (_source.EstPrelevee())
                {
                    couleur = new SolidColorBrush(Color.FromRgb(220, 252, 231));
                }

                return couleur;
            }

            public Brush GetCouleurTexteEtat()
            {
                Brush couleur = new SolidColorBrush(Color.FromRgb(71, 84, 103));

                if (_source.EstPrelevee())
                {
                    couleur = new SolidColorBrush(Color.FromRgb(21, 128, 61));
                }

                return couleur;
            }
        }
    }
}