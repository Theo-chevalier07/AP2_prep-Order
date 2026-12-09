using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace AP2_prepOrder
{
    public partial class ZoneMDI : UserControl
    {
        private int _utilisateurId;
        private string _role = string.Empty;

        private int _decalageX = 30;
        private int _decalageY = 30;

        private Border? _fenetreEnDeplacement;
        private Point _pointClicDansFenetre;

        public ZoneMDI()
        {
            InitializeComponent();
        }

        public void InitialiserSession(int utilisateurId, string nomComplet, string role)
        {
            _utilisateurId = utilisateurId;
            _role = role;

            TxtNomUtilisateur.Text = nomComplet;
            TxtRoleUtilisateur.Text = role;

            ConfigurerAffichageSelonRole();
        }

        private void ConfigurerAffichageSelonRole()
        {
            MasquerTousLesBoutons();
            BtnActualiser.Visibility = Visibility.Visible;
            BtnDeconnexion.Visibility = Visibility.Visible;

            if (_role == "Responsable")
            {
                BtnImporterCsv.Visibility = Visibility.Visible;
                BtnCommandes.Visibility = Visibility.Visible;
                BtnAssigner.Visibility = Visibility.Visible;
                BtnSuivi.Visibility = Visibility.Visible;
                BtnUtilisateurs.Visibility = Visibility.Visible;
            }
            else if (_role == "Preparateur")
            {
                BtnMesPreparations.Visibility = Visibility.Visible;
                BtnDetailPreparation.Visibility = Visibility.Visible;
                BtnNotifierCariste.Visibility = Visibility.Visible;
            }
            else if (_role == "Cariste")
            {
                BtnDemandesReappro.Visibility = Visibility.Visible;
                BtnConfirmerStockage.Visibility = Visibility.Visible;
                BtnStockageHauteur.Visibility = Visibility.Visible;
            }
        }

        private void MasquerTousLesBoutons()
        {
            BtnImporterCsv.Visibility = Visibility.Collapsed;
            BtnCommandes.Visibility = Visibility.Collapsed;
            BtnAssigner.Visibility = Visibility.Collapsed;
            BtnSuivi.Visibility = Visibility.Collapsed;
            BtnUtilisateurs.Visibility = Visibility.Collapsed;

            BtnMesPreparations.Visibility = Visibility.Collapsed;
            BtnDetailPreparation.Visibility = Visibility.Collapsed;
            BtnNotifierCariste.Visibility = Visibility.Collapsed;

            BtnDemandesReappro.Visibility = Visibility.Collapsed;
            BtnConfirmerStockage.Visibility = Visibility.Collapsed;
            BtnStockageHauteur.Visibility = Visibility.Collapsed;
            BtnActualiser.Visibility = Visibility.Collapsed;
        }

        public void OuvrirFenetreMdi(string titre, UIElement contenu, double largeur = 720, double hauteur = 440)
        {
            Border fenetre = new Border
            {
                Width = largeur,
                Height = hauteur,
                Background = Brushes.White,
                BorderBrush = new SolidColorBrush(Color.FromRgb(180, 180, 180)),
                BorderThickness = new Thickness(1)
            };

            DockPanel conteneurPrincipal = new DockPanel();

            Border barreTitre = new Border
            {
                Background = new SolidColorBrush(Color.FromRgb(235, 235, 230)),
                Padding = new Thickness(10, 6, 6, 6),
                Cursor = Cursors.SizeAll,
                Tag = fenetre
            };
            DockPanel.SetDock(barreTitre, Dock.Top);

            DockPanel zoneTitre = new DockPanel();

            Button btnFermer = new Button
            {
                Content = "✕",
                Width = 24,
                Height = 22,
                Background = Brushes.Transparent,
                BorderThickness = new Thickness(0),
                Cursor = Cursors.Hand,
                Tag = fenetre
            };
            DockPanel.SetDock(btnFermer, Dock.Right);
            btnFermer.Click += BtnFermerFenetre_Click;

            TextBlock txtTitre = new TextBlock
            {
                Text = titre,
                FontWeight = FontWeights.SemiBold,
                VerticalAlignment = VerticalAlignment.Center
            };

            zoneTitre.Children.Add(btnFermer);
            zoneTitre.Children.Add(txtTitre);
            barreTitre.Child = zoneTitre;

            barreTitre.MouseLeftButtonDown += BarreTitre_MouseLeftButtonDown;
            barreTitre.MouseMove += BarreTitre_MouseMove;
            barreTitre.MouseLeftButtonUp += BarreTitre_MouseLeftButtonUp;

            conteneurPrincipal.Children.Add(barreTitre);
            conteneurPrincipal.Children.Add(contenu);
            fenetre.Child = conteneurPrincipal;

            Canvas.SetLeft(fenetre, _decalageX);
            Canvas.SetTop(fenetre, _decalageY);
            MettreAJourDecalageCascade();

            CanvaMDI.Children.Add(fenetre);
        }

        private void MettreAJourDecalageCascade()
        {
            _decalageX += 25;
            _decalageY += 25;

            if (_decalageX > 180 || _decalageY > 150)
            {
                _decalageX = 30;
                _decalageY = 30;
            }
        }

        private void BtnFermerFenetre_Click(object sender, RoutedEventArgs e)
        {
            Button? bouton = sender as Button;
            Border? fenetre = bouton?.Tag as Border;

            if (fenetre != null)
            {
                CanvaMDI.Children.Remove(fenetre);
            }
        }

        private void BarreTitre_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            Border? barreTitre = sender as Border;
            Border? fenetre = barreTitre?.Tag as Border;

            if (barreTitre != null && fenetre != null)
            {
                _fenetreEnDeplacement = fenetre;
                _pointClicDansFenetre = e.GetPosition(fenetre);
                barreTitre.CaptureMouse();

                CanvaMDI.Children.Remove(fenetre);
                CanvaMDI.Children.Add(fenetre);
            }
        }

        private void BarreTitre_MouseMove(object sender, MouseEventArgs e)
        {
            if (_fenetreEnDeplacement != null && e.LeftButton == MouseButtonState.Pressed)
            {
                Point positionSouris = e.GetPosition(CanvaMDI);
                Canvas.SetLeft(_fenetreEnDeplacement, positionSouris.X - _pointClicDansFenetre.X);
                Canvas.SetTop(_fenetreEnDeplacement, positionSouris.Y - _pointClicDansFenetre.Y);
            }
        }

        private void BarreTitre_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            Border? barreTitre = sender as Border;
            barreTitre?.ReleaseMouseCapture();
            _fenetreEnDeplacement = null;
        }

        private void BtnImporterCsv_Click(object sender, RoutedEventArgs e)
        {
            OuvrirFenetreMdi("Importer un fichier CSV", new TextBlock { Text = "Écran : Import CSV", Margin = new Thickness(15) });
        }

        private void BtnCommandes_Click(object sender, RoutedEventArgs e)
        {
            OuvrirFenetreMdi("Commandes importées", new TextBlock { Text = "Écran : Liste et détail des commandes", Margin = new Thickness(15) });
        }

        private void BtnAssigner_Click(object sender, RoutedEventArgs e)
        {
            OuvrirFenetreMdi("Assigner les préparateurs", new TextBlock { Text = "Écran : Assignation des préparations", Margin = new Thickness(15) });
        }

        private void BtnSuivi_Click(object sender, RoutedEventArgs e)
        {
            OuvrirFenetreMdi("Suivi des commandes en cours", new TextBlock { Text = "Écran : Suivi des commandes", Margin = new Thickness(15) });
        }

        private void BtnUtilisateurs_Click(object sender, RoutedEventArgs e)
        {
            OuvrirFenetreMdi("Gestion des utilisateurs", new TextBlock { Text = "Écran : Gestion des utilisateurs", Margin = new Thickness(15) });
        }

        private void BtnMesPreparations_Click(object sender, RoutedEventArgs e)
        {
            if (_utilisateurId <= 0)
            {
                MessageBox.Show("Utilisateur non connecté.");
                return;
            }

            UtilisateurConnecte utilisateur = new UtilisateurConnecte(
                _utilisateurId,
                TxtNomUtilisateur.Text,
                _role,
                string.Empty
            );

            MesPreparations vueMesPreparations = new MesPreparations(utilisateur);
            OuvrirFenetreMdi("Mes préparations", vueMesPreparations, 1120, 620);
        }

        private void BtnDetailPreparation_Click(object sender, RoutedEventArgs e)
        {
            OuvrirFenetreMdi("Détails de la préparation", new TextBlock { Text = "Écran : Produits à prélever et consignes", Margin = new Thickness(15) });
        }

        private void BtnNotifierCariste_Click(object sender, RoutedEventArgs e)
        {
            OuvrirFenetreMdi("Notifier le cariste", new TextBlock { Text = "Écran : Problème picking / réapprovisionnement", Margin = new Thickness(15) });
        }

        private void BtnDemandesReappro_Click(object sender, RoutedEventArgs e)
        {
            OuvrirFenetreMdi("Liste des demandes de réapprovisionnement", new TextBlock { Text = "Écran : Demandes de réapprovisionnement", Margin = new Thickness(15) });
        }

        private void BtnConfirmerStockage_Click(object sender, RoutedEventArgs e)
        {
            OuvrirFenetreMdi("Confirmer le stockage", new TextBlock { Text = "Écran : Confirmation du déplacement", Margin = new Thickness(15) });
        }

        private void BtnStockageHauteur_Click(object sender, RoutedEventArgs e)
        {
            OuvrirFenetreMdi("Stockage hauteur", new TextBlock { Text = "Écran : Stockage en hauteur", Margin = new Thickness(15) });
        }

        private void BtnActualiser_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Données actualisées.", "Actualisation");
        }

        private void BtnDeconnexion_Click(object sender, RoutedEventArgs e)
        {
            CanvaMDI.Children.Clear();
            _utilisateurId = 0;
            _role = string.Empty;
            TxtNomUtilisateur.Text = "Utilisateur déconnecté";
            TxtRoleUtilisateur.Text = "Aucun rôle";
            MasquerTousLesBoutons();

            Connexion PageConnexion = new Connexion();
            if (Window.GetWindow(this) is Window fenetreParente)
            {
                fenetreParente.WindowState = WindowState.Maximized;
                fenetreParente.Content = PageConnexion;
            }
            else if (Parent is Panel panelParent)
            {
                panelParent.Children.Clear();
                panelParent.Children.Add(PageConnexion);
            }
            else if (Parent is ContentControl contentControlParent)
            {
                contentControlParent.Content = PageConnexion;
            }
        }
    }
}