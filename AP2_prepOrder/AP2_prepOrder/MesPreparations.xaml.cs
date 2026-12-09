using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace AP2_prepOrder
{
    public partial class MesPreparations : UserControl
    {
        private readonly PreparationRepository _repo = new PreparationRepository();
        private readonly UtilisateurConnecte _utilisateur;

        private List<Preparation> _toutesLesPreparations = new List<Preparation>();
        private Preparation? _preparationEnCours;
        private LigneCommande? _prochaineLigne;

        public Action<Preparation>? SurOuverturePreparation { get; set; }

        public MesPreparations(UtilisateurConnecte utilisateur)
        {
            InitializeComponent();
            _utilisateur = utilisateur;
            dpDate.SelectedDate = DateTime.Today;
            ChargerDonnees();
        }

        public void ChargerDonnees()
        {
            _toutesLesPreparations = _repo.GetPreparations(_utilisateur.Id);
            MettreAJourKPI();
            MettreAJourPanneauEnCours();
            AppliquerFiltres();
        }

        private void MettreAJourKPI()
        {
            int total = _toutesLesPreparations.Count;
            int enCours = 0;
            int aDemarrer = 0;
            int totalLignes = 0;
            int lignesTerminees = 0;
            string numeroEnCours = "Aucune";

            foreach (Preparation p in _toutesLesPreparations)
            {
                totalLignes += p.GetTotalLignes();
                lignesTerminees += p.GetLignesTerminees();

                if (p.GetStatut() == "En cours")
                {
                    enCours++;
                    numeroEnCours = p.GetNumero();
                }
                else if (p.GetStatut() == "Assignée")
                {
                    aDemarrer++;
                }
            }

            int restantes = totalLignes - lignesTerminees;
            if (restantes < 0)
            {
                restantes = 0;
            }

            lblNbPreparations.Text = total.ToString();
            lblNbEnCours.Text = enCours.ToString();
            lblNumeroEnCours.Text = numeroEnCours;
            lblNbADemarrer.Text = aDemarrer.ToString();
            lblLignesRestantes.Text = restantes.ToString();
            lblTotalLignesInfo.Text = $"sur {totalLignes} lignes au total";
            lblBadgeTotal.Text = total.ToString();
        }

        private void MettreAJourPanneauEnCours()
        {
            _preparationEnCours = null;
            _prochaineLigne = null;

            foreach (Preparation p in _toutesLesPreparations)
            {
                if (p.GetStatut() == "En cours")
                {
                    _preparationEnCours = p;
                    break;
                }
            }

            if (_preparationEnCours == null)
            {
                lblTitreEnCours.Text = "Préparation en cours";
                lblProchaineLigne.Text = "Aucune préparation en cours";
                lblProduitProchain.Text = "-";
                lblEmplacementProchain.Text = "-";
                lblQteAPrelever.Text = "-";
                lblStockPicking.Text = "-";
                btnOuvrirDetail.IsEnabled = false;
                btnSignalerProbleme.IsEnabled = false;

                if (_toutesLesPreparations.Count > 0)
                {
                    string zone = _toutesLesPreparations[0].GetZone();
                    lblZoneAffectation.Text = zone;
                    txtInfoZone.Text = $"Seules les préparations de votre zone ({zone}) sont affichées.";
                }
                return;
            }

            btnOuvrirDetail.IsEnabled = true;
            btnSignalerProbleme.IsEnabled = true;

            string zoneActive = _preparationEnCours.GetZone();
            lblTitreEnCours.Text = $"Préparation en cours - {_preparationEnCours.GetNumero()}";
            lblZoneAffectation.Text = zoneActive;
            txtInfoZone.Text = $"Seules les préparations de votre zone ({zoneActive}) sont affichées.";

            List<LigneCommande> lignes = _repo.GetLignesPreparation(_preparationEnCours.GetId());
            foreach (LigneCommande l in lignes)
            {
                if (!l.EstPrelevee())
                {
                    _prochaineLigne = l;
                    break;
                }
            }

            if (_prochaineLigne != null)
            {
                int numeroLigne = _preparationEnCours.GetLignesTerminees() + 1;
                lblProchaineLigne.Text = $"Prochaine ligne à prélever ({numeroLigne} sur {_preparationEnCours.GetTotalLignes()})";
                lblProduitProchain.Text = _prochaineLigne.GetProduit();
                lblEmplacementProchain.Text = _prochaineLigne.GetEmplacement();
                lblQteAPrelever.Text = $"{_prochaineLigne.GetQuantiteAPrelever()} colis";
                lblStockPicking.Text = $"{_prochaineLigne.GetStockPickingRestant()} colis";
            }
            else
            {
                lblProchaineLigne.Text = "Toutes les lignes sont prélevées";
                lblProduitProchain.Text = "Prêt à terminer";
                lblEmplacementProchain.Text = "-";
                lblQteAPrelever.Text = "-";
                lblStockPicking.Text = "-";
            }
        }

        private void AppliquerFiltres()
        {
            if (dgPreparations == null)
            {
                return;
            }

            string recherche = txtRecherche.Text.Trim().ToLower();
            string statutChoisi = "Tous les statuts";

            if (cbStatut.SelectedItem is ComboBoxItem item && item.Content != null)
            {
                statutChoisi = item.Content.ToString() ?? "Tous les statuts";
            }

            List<LignePreparationAffichage> lignesAffichees = new List<LignePreparationAffichage>();

            foreach (Preparation p in _toutesLesPreparations)
            {
                bool correspondRecherche = string.IsNullOrEmpty(recherche)
                    || p.GetNumero().ToLower().Contains(recherche)
                    || p.GetMagasin().ToLower().Contains(recherche)
                    || p.GetCommande().ToLower().Contains(recherche);

                bool correspondStatut = statutChoisi == "Tous les statuts"
                    || p.GetStatut() == statutChoisi;

                if (correspondRecherche && correspondStatut)
                {
                    lignesAffichees.Add(new LignePreparationAffichage(p));
                }
            }

            dgPreparations.ItemsSource = lignesAffichees;
        }

        private void Filtres_Changed(object sender, EventArgs e)
        {
            AppliquerFiltres();
        }

        private void btnActualiser_Click(object sender, RoutedEventArgs e)
        {
            ChargerDonnees();
        }

        private void btnActionLigne_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is LignePreparationAffichage ligne)
            {
                Preparation prep = ligne.PreparationSource;

                if (prep.PeutDemarrer())
                {
                    string message = _repo.DemarrerPreparation(prep.GetId(), _utilisateur.Id);
                    if (!string.IsNullOrWhiteSpace(message))
                    {
                        MessageBox.Show(message);
                    }
                    ChargerDonnees();
                }
                else
                {
                    SurOuverturePreparation?.Invoke(prep);
                }
            }
        }

        private void btnOuvrirDetail_Click(object sender, RoutedEventArgs e)
        {
            if (_preparationEnCours != null)
            {
                SurOuverturePreparation?.Invoke(_preparationEnCours);
            }
        }

        private void btnSignalerProbleme_Click(object sender, RoutedEventArgs e)
        {
            if (_prochaineLigne == null)
            {
                MessageBox.Show("Aucune ligne sélectionnée.");
                return;
            }

            string message = _repo.SignalerProblemePicking(
                _prochaineLigne.GetPreparationId(),
                _prochaineLigne.GetProduitId(),

                "Problème signalé depuis le tableau de bord"
            );

            if (!string.IsNullOrWhiteSpace(message))
            {
                MessageBox.Show(message);
            }
            ChargerDonnees();
        }

        private class LignePreparationAffichage
        {
            public Preparation PreparationSource { get; }
            public string Numero => PreparationSource.GetNumero();
            public string Magasin => PreparationSource.GetMagasin();
            public string Commande => PreparationSource.GetCommande();
            public int TotalLignes => PreparationSource.GetTotalLignes();
            public int LignesTerminees
            {
                get => PreparationSource.GetLignesTerminees();
                set { }
            }
            public string AvancementTexte => $"{LignesTerminees}/{TotalLignes}";
            public string Statut => PreparationSource.GetStatut();
            public string TexteBoutonAction => PreparationSource.PeutDemarrer() ? "Démarrer" : "Ouvrir";

            public LignePreparationAffichage(Preparation preparation)
            {
                PreparationSource = preparation;
            }
        }
    }
}