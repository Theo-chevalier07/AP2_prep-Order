using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using Microsoft.Data.SqlClient;

namespace AP2_prepOrder
{
    /// <summary>
    /// Écran « Gestion du stockage en hauteur » : grille des racks (étages 1, 2, 3...),
    /// indicateurs, détail de l'emplacement sélectionné, alertes de stock bas
    /// et ajout d'une palette dans un emplacement vide.
    /// </summary>
    public partial class StockageHauteurControl : UserControl
    {
        private static readonly Brush RougeB = Figer(Color.FromRgb(0xC8, 0x10, 0x2E));
        private static readonly Brush GrisTexte = Figer(Color.FromRgb(0x6B, 0x72, 0x80));
        private static readonly Brush GrisBord = Figer(Color.FromRgb(0x9C, 0xA3, 0xAF));
        private static readonly Brush TexteFonce = Figer(Color.FromRgb(0x1F, 0x29, 0x37));

        private static readonly Brush PleinFond = Figer(Color.FromRgb(0x1E, 0x6B, 0x52));
        private static readonly Brush PartielFond = Figer(Color.FromRgb(0xCF, 0xE8, 0xDF));
        private static readonly Brush PartielBord = Figer(Color.FromRgb(0x9C, 0xCD, 0xB9));
        private static readonly Brush BasFond = Figer(Color.FromRgb(0xFD, 0xF1, 0xC7));
        private static readonly Brush BasBord = Figer(Color.FromRgb(0xE8, 0xB9, 0x31));
        private static readonly Brush BasTexte = Figer(Color.FromRgb(0x7A, 0x5B, 0x00));

        private static Brush Figer(Color c)
        {
            var b = new SolidColorBrush(c);
            b.Freeze();
            return b;
        }

        private readonly BDD _bdd = new BDD();

        private List<CaseHauteur> _cases = new List<CaseHauteur>();
        private List<ProduitListe> _produits = new List<ProduitListe>();
        private (int Etage, int Num)? _selection;

        private bool _initialise;   // listes (allées, zones, produits) remplies
        private bool _pret;         // construction terminée

        public StockageHauteurControl()
        {
            InitializeComponent();
            _pret = true;
            Loaded += async (_, _) =>
            {
                if (!_initialise) await Initialiser();
                await ChargerAsync();
            };
        }

        /// <summary>Recharge l'écran (bouton « Actualiser » du menu).</summary>
        public Task Rafraichir() => ChargerAsync();

        // ------------------------------------------------------------------
        // Initialisation et chargement
        // ------------------------------------------------------------------

        private async Task Initialiser()
        {
            try
            {
                _produits = await _bdd.RecupererProduits();
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Erreur base de données : {ex.Message}", "Prep'Order",
                                MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            cbAllee.ItemsSource = Enumerable.Range(1, 64).ToList();
            cbAllee.SelectedItem = 1;

            var zones = new List<string> { "Toutes les zones" };
            zones.AddRange(_produits.Select(p => p.Zone).Distinct());
            cbZone.ItemsSource = zones;
            cbZone.SelectedIndex = 0;

            cbProduitAjout.ItemsSource = _produits;

            _initialise = true;
        }

        private async Task ChargerAsync()
        {
            if (!_initialise || cbAllee.SelectedItem is not int allee) return;

            try
            {
                _cases = await _bdd.RecupererStockageHauteur(allee);
                Redessiner();
                await AfficherDetailAsync();
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Erreur base de données : {ex.Message}", "Prep'Order",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Redessiner()
        {
            MettreAJourIndicateurs();
            DessinerGrille();
            DessinerAlertes();
        }

        // ------------------------------------------------------------------
        // Indicateurs
        // ------------------------------------------------------------------

        private void MettreAJourIndicateurs()
        {
            int total = _cases.Count;
            int occupes = _cases.Count(c => c.Quantite > 0);
            int bas = _cases.Count(c => c.Etat == EtatCase.Bas);

            tbKpiOcc.Text = $"{occupes} / {total}";
            tbKpiVides.Text = (total - occupes).ToString();
            tbKpiBas.Text = bas.ToString();

            if (total == 0)
            {
                tbKpiTaux.Text = "–";
                tbKpiOccSous.Text = "Aucun emplacement en hauteur";
                return;
            }

            tbKpiTaux.Text = $"{Math.Round(100.0 * occupes / total)} %";

            int etageMin = _cases.Min(c => c.EtageNum);
            int etageMax = _cases.Max(c => c.EtageNum);
            string etages = etageMin == etageMax ? $"étage {etageMin}" : $"étages {etageMin} à {etageMax}";
            tbKpiOccSous.Text = $"Allée {_cases[0].AlleeNum} ; {etages}";
        }

        // ------------------------------------------------------------------
        // Grille des racks
        // ------------------------------------------------------------------

        private void DessinerGrille()
        {
            gridRack.Children.Clear();
            gridRack.RowDefinitions.Clear();
            gridRack.ColumnDefinitions.Clear();

            if (_cases.Count == 0)
            {
                gridRack.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
                gridRack.Children.Add(new TextBlock
                {
                    Text = "Aucun emplacement en hauteur dans cette allée.",
                    Foreground = GrisTexte,
                    Margin = new Thickness(8)
                });
                return;
            }

            List<int> nums = _cases.Select(c => c.Num).Distinct().OrderBy(n => n).ToList();
            List<int> etages = _cases.Select(c => c.EtageNum).Distinct().OrderByDescending(e => e).ToList();

            // Colonnes : libellé d'étage + une colonne par emplacement
            gridRack.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(64) });
            foreach (int _ in nums)
                gridRack.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star), MinWidth = 52 });

            // Lignes : en-tête + une ligne par étage (étage le plus haut en premier)
            gridRack.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            foreach (int _ in etages)
                gridRack.RowDefinitions.Add(new RowDefinition { Height = new GridLength(72) });

            // En-têtes de colonnes : 01, 02, 03...
            for (int i = 0; i < nums.Count; i++)
            {
                var entete = new TextBlock
                {
                    Text = nums[i].ToString("00"),
                    Foreground = GrisTexte,
                    FontWeight = FontWeights.SemiBold,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    Margin = new Thickness(0, 0, 0, 4)
                };
                Grid.SetRow(entete, 0);
                Grid.SetColumn(entete, i + 1);
                gridRack.Children.Add(entete);
            }

            // Libellés d'étages
            for (int i = 0; i < etages.Count; i++)
            {
                var libelle = new TextBlock
                {
                    Text = $"Étage {etages[i]}",
                    FontWeight = FontWeights.SemiBold,
                    VerticalAlignment = VerticalAlignment.Center
                };
                Grid.SetRow(libelle, i + 1);
                Grid.SetColumn(libelle, 0);
                gridRack.Children.Add(libelle);
            }

            // Cases
            foreach (CaseHauteur c in _cases)
            {
                FrameworkElement cellule = CreerCellule(c);
                Grid.SetRow(cellule, etages.IndexOf(c.EtageNum) + 1);
                Grid.SetColumn(cellule, nums.IndexOf(c.Num) + 1);
                gridRack.Children.Add(cellule);
            }
        }

        private bool CorrespondAuxFiltres(CaseHauteur c)
        {
            string recherche = tbRecherche.Text.Trim();
            bool okTexte = recherche.Length == 0
                           || (c.Produit?.Contains(recherche, StringComparison.OrdinalIgnoreCase) ?? false);

            string? zone = cbZone.SelectedIndex > 0 ? cbZone.SelectedItem as string : null;
            bool okZone = zone is null || c.Zone == zone;

            return okTexte && okZone;
        }

        private FrameworkElement CreerCellule(CaseHauteur c)
        {
            EtatCase etat = c.Etat;
            bool selectionnee = _selection is not null
                                && _selection.Value.Etage == c.EtageNum
                                && _selection.Value.Num == c.Num;

            Brush fond, bordure, texte;
            switch (etat)
            {
                case EtatCase.Plein:
                    fond = PleinFond; bordure = PleinFond; texte = Brushes.White; break;
                case EtatCase.Partiel:
                    fond = PartielFond; bordure = PartielBord; texte = TexteFonce; break;
                case EtatCase.Bas:
                    fond = BasFond; bordure = BasBord; texte = TexteFonce; break;
                default: // Vide
                    fond = Brushes.White; bordure = Brushes.Transparent; texte = GrisTexte; break;
            }

            var cadre = new Border
            {
                Margin = new Thickness(3),
                CornerRadius = new CornerRadius(5),
                Background = fond,
                BorderBrush = selectionnee ? RougeB : bordure,
                BorderThickness = new Thickness(selectionnee ? 2.5 : 1),
                Padding = new Thickness(5, 4, 5, 4),
                Cursor = Cursors.Hand,
                Opacity = CorrespondAuxFiltres(c) ? 1.0 : 0.3,
                ToolTip = c.Produit is null
                    ? $"{c.Code} · vide"
                    : $"{c.Code} · {c.Produit} · {c.Quantite} / {c.CapaciteMax} colis"
            };

            var contenu = new Grid();

            // Emplacement vide : bordure en pointillés
            if (etat == EtatCase.Vide)
            {
                contenu.Children.Add(new Rectangle
                {
                    Stroke = GrisBord,
                    StrokeThickness = 1,
                    StrokeDashArray = new DoubleCollection { 3, 3 },
                    RadiusX = 4,
                    RadiusY = 4,
                    IsHitTestVisible = false,
                    Margin = new Thickness(-4)
                });
            }

            var pile = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            pile.Children.Add(new TextBlock
            {
                Text = etat == EtatCase.Vide ? "Vide" : (c.Produit ?? "–"),
                FontSize = 11,
                FontWeight = FontWeights.SemiBold,
                Foreground = texte,
                TextWrapping = TextWrapping.Wrap,
                TextTrimming = TextTrimming.CharacterEllipsis,
                MaxHeight = 30,
                HorizontalAlignment = HorizontalAlignment.Left
            });
            pile.Children.Add(new TextBlock
            {
                Text = $"{c.Quantite} / {c.CapaciteMax}",
                FontSize = 10,
                Foreground = texte,
                Margin = new Thickness(0, 2, 0, 0)
            });
            if (etat == EtatCase.Bas)
            {
                pile.Children.Add(new TextBlock
                {
                    Text = "Bas",
                    FontSize = 10,
                    FontWeight = FontWeights.Bold,
                    Foreground = BasTexte
                });
            }
            contenu.Children.Add(pile);

            cadre.Child = contenu;
            cadre.MouseLeftButtonUp += async (_, _) => await SelectionnerAsync(c);
            return cadre;
        }

        // ------------------------------------------------------------------
        // Alertes de stock bas
        // ------------------------------------------------------------------

        private void DessinerAlertes()
        {
            List<CaseHauteur> bas = _cases
                .Where(c => c.Etat == EtatCase.Bas)
                .OrderBy(c => (double)c.Quantite / Math.Max(1, c.CapaciteMax))
                .ToList();

            tbAlertesCount.Text = bas.Count.ToString();
            spAlertes.Children.Clear();

            if (bas.Count == 0)
            {
                spAlertes.Children.Add(new TextBlock { Text = "Aucune alerte de stock bas.", Foreground = GrisTexte });
                return;
            }

            foreach (CaseHauteur c in bas)
            {
                var ligne = new Grid
                {
                    Margin = new Thickness(0, 0, 0, 10),
                    Background = Brushes.Transparent,
                    Cursor = Cursors.Hand
                };
                ligne.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                ligne.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

                var gauche = new StackPanel();
                gauche.Children.Add(new TextBlock { Text = c.Produit ?? "–", FontWeight = FontWeights.SemiBold });
                gauche.Children.Add(new TextBlock
                {
                    Text = $"Allée {c.AlleeNum} · Étage {c.EtageNum} · Empl. {c.Num:00}",
                    FontSize = 11,
                    Foreground = GrisTexte
                });

                var droite = new TextBlock
                {
                    Text = $"{c.Quantite} / {c.CapaciteMax}",
                    FontWeight = FontWeights.SemiBold,
                    VerticalAlignment = VerticalAlignment.Center
                };
                Grid.SetColumn(droite, 1);

                ligne.Children.Add(gauche);
                ligne.Children.Add(droite);
                ligne.MouseLeftButtonUp += async (_, _) => await SelectionnerAsync(c);
                spAlertes.Children.Add(ligne);
            }
        }

        // ------------------------------------------------------------------
        // Sélection et détail
        // ------------------------------------------------------------------

        private CaseHauteur? CaseSelectionnee() =>
            _selection is null
                ? null
                : _cases.FirstOrDefault(c => c.EtageNum == _selection.Value.Etage && c.Num == _selection.Value.Num);

        private async Task SelectionnerAsync(CaseHauteur c)
        {
            _selection = (c.EtageNum, c.Num);
            DessinerGrille();
            await AfficherDetailAsync();
        }

        private async Task AfficherDetailAsync()
        {
            CaseHauteur? c = CaseSelectionnee();

            if (c is null)
            {
                pnlAucuneSel.Visibility = Visibility.Visible;
                pnlDetail.Visibility = Visibility.Collapsed;
                return;
            }

            pnlAucuneSel.Visibility = Visibility.Collapsed;
            pnlDetail.Visibility = Visibility.Visible;
            chipDemande.Visibility = Visibility.Collapsed;

            // Emplacement vide : formulaire d'ajout
            if (c.Etat == EtatCase.Vide)
            {
                tbDetNom.Text = "Emplacement vide";
                pnlLignes.Visibility = Visibility.Collapsed;
                pnlAjout.Visibility = Visibility.Visible;
                tbAjoutInfo.Text = $"{c.Code} · capacité {c.CapaciteMax} colis";
                tbQteAjout.Text = c.CapaciteMax.ToString();
                return;
            }

            // Emplacement occupé : détail
            pnlAjout.Visibility = Visibility.Collapsed;
            pnlLignes.Visibility = Visibility.Visible;

            tbDetNom.Text = c.Produit ?? "–";
            tbDetCode.Text = c.Code;
            tbDetEmpl.Text = $"Allée {c.AlleeNum} · Étage {c.EtageNum} · Empl. {c.Num:00}";
            tbDetQte.Text = $"{c.Quantite} colis";
            tbDetCap.Text = $"{c.CapaciteMax} colis";
            tbDetZone.Text = c.Zone ?? "–";
            tbDetPicking.Text = "…";

            if (c.ProduitId is not int idProduit) return;

            try
            {
                InfosProduitHauteur? infos = await _bdd.RecupererInfosProduitHauteur(idProduit);

                // La sélection a pu changer pendant l'appel à la base
                if (_selection is null || _selection.Value.Etage != c.EtageNum || _selection.Value.Num != c.Num)
                    return;

                tbDetPicking.Text = infos?.PickingCode ?? "Non défini";

                if (infos?.DemandeId is int idDemande)
                {
                    tbChipDemande.Text = $"●  À déplacer pour la demande DR-{idDemande:0000}";
                    chipDemande.Visibility = Visibility.Visible;
                }
            }
            catch (SqlException)
            {
                tbDetPicking.Text = "Indisponible";
            }
        }

        // ------------------------------------------------------------------
        // Événements
        // ------------------------------------------------------------------

        private async void cbAllee_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!_pret || !_initialise) return;
            _selection = null;
            await ChargerAsync();
        }

        private void tbRecherche_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (!_pret) return;
            tbPlaceholder.Visibility = string.IsNullOrEmpty(tbRecherche.Text) ? Visibility.Visible : Visibility.Collapsed;
            DessinerGrille();
        }

        private void cbZone_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!_pret || !_initialise) return;
            DessinerGrille();
        }

        private async void btnActualiser_Click(object sender, RoutedEventArgs e)
        {
            await ChargerAsync();
        }

        /// <summary>Sélectionne le premier emplacement vide de l'allée pour y ajouter une palette.</summary>
        private async void btnAjouter_Click(object sender, RoutedEventArgs e)
        {
            CaseHauteur? courante = CaseSelectionnee();
            if (courante is null || courante.Etat != EtatCase.Vide)
            {
                CaseHauteur? vide = _cases
                    .Where(c => c.Etat == EtatCase.Vide)
                    .OrderBy(c => c.EtageNum).ThenBy(c => c.Num)
                    .FirstOrDefault();

                if (vide is null)
                {
                    MessageBox.Show("Aucun emplacement vide dans cette allée.", "Ajouter en hauteur",
                                    MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                await SelectionnerAsync(vide);
            }

            cbProduitAjout.Focus();
        }

        private async void btnAjouterConfirmer_Click(object sender, RoutedEventArgs e)
        {
            CaseHauteur? c = CaseSelectionnee();
            if (c is null || c.Etat != EtatCase.Vide) return;

            if (cbProduitAjout.SelectedItem is not ProduitListe produit)
            {
                MessageBox.Show("Choisis un produit.", "Ajouter en hauteur", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(tbQteAjout.Text.Trim(), out int quantite) || quantite <= 0 || quantite > c.CapaciteMax)
            {
                MessageBox.Show($"La quantité doit être comprise entre 1 et {c.CapaciteMax} colis.", "Ajouter en hauteur",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                await _bdd.AjouterEnHauteur(c.AlleeNum, c.EtageNum, c.Num, produit.Id, quantite);
            }
            catch (SqlException ex) when (ex.Number >= 50011 && ex.Number <= 50019)
            {
                MessageBox.Show(ex.Message, "Ajout impossible", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Erreur base de données : {ex.Message}", "Prep'Order",
                                MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // L'emplacement reste sélectionné et affiche maintenant la palette ajoutée
            await ChargerAsync();
        }
    }
}