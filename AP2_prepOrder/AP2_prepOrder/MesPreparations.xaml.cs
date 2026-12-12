using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace AP2_prepOrder
{
    public partial class MesPreparations : UserControl
    {
        private PreparationRepository _repo = new PreparationRepository();
        private UtilisateurConnecte _utilisateur;

        private List<Preparation> _toutesLesPreparations = new List<Preparation>();
        private Preparation? _preparationEnCours;
        private LigneCommande? _prochaineLigne;
        private Action<Preparation>? _surOuvertureDetail;

        public MesPreparations(UtilisateurConnecte utilisateur)
        {
            InitializeComponent();
            _utilisateur = utilisateur;

            if (cbFiltreStatut.Items.Count > 0)
            {
                cbFiltreStatut.SelectedIndex = 0;
            }
            else
            {
                cbFiltreStatut.SelectedIndex = -1;
            }

            dgPreparations.LoadingRow += dgPreparations_LoadingRow;
            ChargerDonnees();
        }

        public Action<Preparation>? GetSurOuvertureDetail()
        {
            return _surOuvertureDetail;
        }

        public void SetSurOuvertureDetail(Action<Preparation>? action)
        {
            _surOuvertureDetail = action;
        }

        public void ChargerDonnees()
        {
            _toutesLesPreparations = _repo.GetPreparations(_utilisateur.Id);
            _preparationEnCours = null;
            _prochaineLigne = null;

            int i = 0;
            while (i < _toutesLesPreparations.Count)
            {
                Preparation prep = _toutesLesPreparations[i];
                if (_preparationEnCours == null && (prep.GetStatut() == "En cours" || prep.GetStatut() == "Problème signalé"))
                {
                    _preparationEnCours = prep;
                }
                else
                {
                    _preparationEnCours = _preparationEnCours;
                }

                i = i + 1;
            }

            if (_preparationEnCours != null)
            {
                List<LigneCommande> lignes = _repo.GetLignesPreparation(_preparationEnCours.GetId());
                int j = 0;
                while (j < lignes.Count)
                {
                    if (_prochaineLigne == null && lignes[j].EstPrelevee() == false)
                    {
                        _prochaineLigne = lignes[j];
                    }
                    else
                    {
                        _prochaineLigne = _prochaineLigne;
                    }

                    j = j + 1;
                }
            }
            else
            {
                _prochaineLigne = null;
            }

            MettreAJourPanneauEnCours();
            AppliquerFiltres();
        }

        private void MettreAJourPanneauEnCours()
        {
            if (_preparationEnCours != null)
            {
                lblPrepEnCoursNumero.Text = _preparationEnCours.GetNumero();
                lblPrepEnCoursStatut.Text = "• " + _preparationEnCours.GetStatut();
                lblPrepEnCoursInfos.Text = "Commande " + _preparationEnCours.GetCommande() + " · " + _preparationEnCours.GetMagasin() + " · Zone " + _preparationEnCours.GetZone();
                lblPrepEnCoursAvancement.Text = "Avancement : " + _preparationEnCours.GetLignesTerminees() + " ligne(s) sur " + _preparationEnCours.GetTotalLignes();

                if (_preparationEnCours.GetTotalLignes() > 0)
                {
                    pbPrepEnCours.Maximum = _preparationEnCours.GetTotalLignes();
                }
                else
                {
                    pbPrepEnCours.Maximum = 1;
                }

                pbPrepEnCours.Value = _preparationEnCours.GetLignesTerminees();
                btnOuvrirDetailEnCours.IsEnabled = true;
                btnSignalerProbleme.IsEnabled = true;

                if (_prochaineLigne != null)
                {
                    int numeroLigne = _preparationEnCours.GetLignesTerminees() + 1;
                    lblProchaineLigne.Text = "Prochaine ligne à prélever (" + numeroLigne + " sur " + _preparationEnCours.GetTotalLignes() + ")";
                    lblProduitProchain.Text = _prochaineLigne.GetProduit();
                    lblEmplacementProchain.Text = _prochaineLigne.GetEmplacement();
                    lblQteAPrelever.Text = _prochaineLigne.GetQuantiteAPrelever() + " colis";
                    lblStockPicking.Text = _prochaineLigne.GetStockPickingRestant() + " colis";
                    btnSignalerProbleme.Content = "Signaler (" + _prochaineLigne.GetProduit() + ")";
                }
                else
                {
                    lblProchaineLigne.Text = "Toutes les lignes sont prélevées";
                    lblProduitProchain.Text = "Prêt à terminer";
                    lblEmplacementProchain.Text = "-";
                    lblQteAPrelever.Text = "-";
                    lblStockPicking.Text = "-";
                    btnSignalerProbleme.Content = "Signaler un problème";
                }
            }
            else
            {
                lblPrepEnCoursNumero.Text = "Aucune préparation en cours";
                lblPrepEnCoursStatut.Text = "• En attente";
                lblPrepEnCoursInfos.Text = "Sélectionnez une préparation pour démarrer.";
                lblPrepEnCoursAvancement.Text = "Avancement : 0 ligne sur 0";
                pbPrepEnCours.Maximum = 1;
                pbPrepEnCours.Value = 0;

                lblProchaineLigne.Text = "Prochaine ligne à prélever";
                lblProduitProchain.Text = "-";
                lblEmplacementProchain.Text = "-";
                lblQteAPrelever.Text = "-";
                lblStockPicking.Text = "-";
                btnSignalerProbleme.Content = "Signaler un problème";

                btnOuvrirDetailEnCours.IsEnabled = false;
                btnSignalerProbleme.IsEnabled = false;
            }
        }

        private void AppliquerFiltres()
        {
            string texteRecherche = txtRecherche.Text.Trim().ToLower();
            string statutFiltre = "Tous les statuts";

            if (cbFiltreStatut.SelectedItem is ComboBoxItem itemSelectionne && itemSelectionne.Content != null)
            {
                statutFiltre = itemSelectionne.Content.ToString() ?? "Tous les statuts";
            }
            else
            {
                statutFiltre = "Tous les statuts";
            }

            List<Preparation> filtrees = new List<Preparation>();
            int i = 0;

            while (i < _toutesLesPreparations.Count)
            {
                Preparation prep = _toutesLesPreparations[i];
                bool correspondStatut = false;

                if (statutFiltre == "Tous les statuts" || prep.GetStatut() == statutFiltre)
                {
                    correspondStatut = true;
                }
                else
                {
                    correspondStatut = false;
                }

                bool correspondRecherche = false;

                if (string.IsNullOrWhiteSpace(texteRecherche))
                {
                    correspondRecherche = true;
                }
                else if (prep.GetNumero().ToLower().Contains(texteRecherche) ||
                         prep.GetCommande().ToLower().Contains(texteRecherche) ||
                         prep.GetMagasin().ToLower().Contains(texteRecherche) ||
                         prep.GetZone().ToLower().Contains(texteRecherche))
                {
                    correspondRecherche = true;
                }
                else
                {
                    correspondRecherche = false;
                }

                if (correspondStatut && correspondRecherche)
                {
                    filtrees.Add(prep);
                }
                else
                {
                    filtrees = filtrees;
                }

                i = i + 1;
            }

            dgPreparations.ItemsSource = filtrees;
            lblCompteurPreparations.Text = "(" + filtrees.Count + " préparation(s))";
        }

        private void dgPreparations_LoadingRow(object? sender, DataGridRowEventArgs e)
        {
            if (e.Row.Item is Preparation prep)
            {
                Dispatcher.BeginInvoke(
                    new Action(delegate
                    {
                        RemplirLignePreparation(e.Row, prep);
                    }),
                    System.Windows.Threading.DispatcherPriority.Loaded
                );
            }
            else
            {
                e.Row.Background = Brushes.White;
            }
        }

        private void RemplirLignePreparation(DataGridRow row, Preparation prep)
        {
            if (dgPreparations.Columns.Count >= 7)
            {
                TextBlock? tbPrep = TrouverPremierEnfant<TextBlock>(dgPreparations.Columns[0].GetCellContent(row));
                if (tbPrep != null)
                {
                    tbPrep.Text = prep.GetNumero();
                }
                else
                {
                    tbPrep = null;
                }

                TextBlock? tbCmd = TrouverPremierEnfant<TextBlock>(dgPreparations.Columns[1].GetCellContent(row));
                if (tbCmd != null)
                {
                    tbCmd.Text = prep.GetCommande();
                }
                else
                {
                    tbCmd = null;
                }

                TextBlock? tbMag = TrouverPremierEnfant<TextBlock>(dgPreparations.Columns[2].GetCellContent(row));
                if (tbMag != null)
                {
                    tbMag.Text = prep.GetMagasin();
                }
                else
                {
                    tbMag = null;
                }

                TextBlock? tbZone = TrouverPremierEnfant<TextBlock>(dgPreparations.Columns[3].GetCellContent(row));
                if (tbZone != null)
                {
                    tbZone.Text = prep.GetZone();
                }
                else
                {
                    tbZone = null;
                }

                DependencyObject? contenuAvancement = dgPreparations.Columns[4].GetCellContent(row);
                TextBlock? tbAvancement = TrouverPremierEnfant<TextBlock>(contenuAvancement);
                ProgressBar? pbLigne = TrouverPremierEnfant<ProgressBar>(contenuAvancement);

                if (tbAvancement != null)
                {
                    tbAvancement.Text = prep.GetLignesTerminees() + " / " + prep.GetTotalLignes() + " lignes";
                }
                else
                {
                    tbAvancement = null;
                }

                if (pbLigne != null)
                {
                    if (prep.GetTotalLignes() > 0)
                    {
                        pbLigne.Maximum = prep.GetTotalLignes();
                    }
                    else
                    {
                        pbLigne.Maximum = 1;
                    }

                    pbLigne.Value = prep.GetLignesTerminees();
                }
                else
                {
                    pbLigne = null;
                }

                DependencyObject? contenuStatut = dgPreparations.Columns[5].GetCellContent(row);
                Border? bdStatut = TrouverPremierEnfant<Border>(contenuStatut);
                TextBlock? tbStatut = TrouverPremierEnfant<TextBlock>(contenuStatut);

                if (tbStatut != null)
                {
                    tbStatut.Text = "• " + prep.GetStatut();
                }
                else
                {
                    tbStatut = null;
                }

                if (bdStatut != null && tbStatut != null)
                {
                    if (prep.GetStatut() == "En cours")
                    {
                        bdStatut.Background = new SolidColorBrush(Color.FromRgb(236, 253, 243));
                        tbStatut.Foreground = new SolidColorBrush(Color.FromRgb(2, 122, 72));
                    }
                    else if (prep.GetStatut() == "Problème signalé")
                    {
                        bdStatut.Background = new SolidColorBrush(Color.FromRgb(254, 243, 199));
                        tbStatut.Foreground = new SolidColorBrush(Color.FromRgb(180, 83, 9));
                    }
                    else if (prep.GetStatut() == "Terminée")
                    {
                        bdStatut.Background = new SolidColorBrush(Color.FromRgb(242, 244, 247));
                        tbStatut.Foreground = new SolidColorBrush(Color.FromRgb(71, 84, 103));
                    }
                    else
                    {
                        bdStatut.Background = new SolidColorBrush(Color.FromRgb(239, 246, 255));
                        tbStatut.Foreground = new SolidColorBrush(Color.FromRgb(29, 78, 216));
                    }
                }
                else
                {
                    bdStatut = bdStatut;
                }

                Button? btnAction = TrouverPremierEnfant<Button>(dgPreparations.Columns[6].GetCellContent(row));
                if (btnAction != null)
                {
                    btnAction.Tag = prep;
                    if (prep.GetStatut() == "À préparer" || prep.GetStatut() == "Assignée")
                    {
                        btnAction.Content = "Démarrer";
                    }
                    else if (prep.GetStatut() == "Terminée")
                    {
                        btnAction.Content = "Consulter";
                    }
                    else
                    {
                        btnAction.Content = "Continuer";
                    }
                }
                else
                {
                    btnAction = null;
                }
            }
            else
            {
                row = row;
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
            else
            {
                resultat = null;
            }

            return resultat;
        }

        private void btnActionLigne_Click(object sender, RoutedEventArgs e)
        {
            Button? btn = sender as Button;
            Preparation? prep = btn?.Tag as Preparation;

            if (prep == null)
            {
                MessageBox.Show("Aucune préparation sélectionnée.");
            }
            else
            {
                if (prep.GetStatut() == "À préparer" || prep.GetStatut() == "Assignée")
                {
                    string message = _repo.DemarrerPreparation(prep.GetId(), _utilisateur.Id);
                    if (!string.IsNullOrWhiteSpace(message))
                    {
                        MessageBox.Show(message);
                    }
                    else
                    {
                        message = string.Empty;
                    }

                    prep.SetStatut("En cours");
                    ChargerDonnees();
                }
                else
                {
                    OuvrirDetail(prep);
                }
            }
        }

        private void dgPreparations_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (dgPreparations.SelectedItem is Preparation prep)
            {
                OuvrirDetail(prep);
            }
            else
            {
                e.Handled = false;
            }
        }

        private void btnOuvrirDetailEnCours_Click(object sender, RoutedEventArgs e)
        {
            if (_preparationEnCours != null)
            {
                OuvrirDetail(_preparationEnCours);
            }
            else
            {
                MessageBox.Show("Aucune préparation en cours.");
            }
        }

        private void btnSignalerProbleme_Click(object sender, RoutedEventArgs e)
        {
            if (_preparationEnCours == null || _prochaineLigne == null)
            {
                MessageBox.Show("Aucune ligne active à signaler.");
            }
            else
            {
                string message = _repo.SignalerProblemePicking(
                    _preparationEnCours.GetId(),
                    _prochaineLigne.GetProduitId(),
                    _utilisateur.Id
                );

                if (!string.IsNullOrWhiteSpace(message))
                {
                    MessageBox.Show(message);
                }
                else
                {
                    message = string.Empty;
                }

                ChargerDonnees();
            }
        }

        private void btnActualiser_Click(object sender, RoutedEventArgs e)
        {
            ChargerDonnees();
        }

        private void txtRecherche_TextChanged(object sender, TextChangedEventArgs e)
        {
            AppliquerFiltres();
        }

        private void cbFiltreStatut_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (IsLoaded)
            {
                AppliquerFiltres();
            }
            else
            {
                e.Handled = false;
            }
        }

        private void OuvrirDetail(Preparation prep)
        {
            if (_surOuvertureDetail != null)
            {
                _surOuvertureDetail.Invoke(prep);
            }
            else
            {
                MessageBox.Show("Navigation vers le détail non configurée.");
            }
        }
    }
}