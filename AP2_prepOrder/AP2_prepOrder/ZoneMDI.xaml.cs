using System;
using System.Collections.Generic;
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
        private PreparationRepository _repo = new PreparationRepository();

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
            else
            {
                BtnActualiser.Visibility = Visibility.Visible;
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

        private UtilisateurConnecte? GetUtilisateurActif()
        {
            UtilisateurConnecte? utilisateur = null;

            if (_utilisateurId <= 0)
            {
                MessageBox.Show("Utilisateur non connecté.");
                utilisateur = null;
            }
            else
            {
                utilisateur = new UtilisateurConnecte(_utilisateurId, TxtNomUtilisateur.Text, _role, string.Empty);
            }

            return utilisateur;
        }

        private MesPreparations CreerVueMesPreparations(UtilisateurConnecte utilisateur)
        {
            MesPreparations vuePreparations = new MesPreparations(utilisateur);
            vuePreparations.SetSurOuvertureDetail(new Action<Preparation>(delegate (Preparation prepSelectionnee)
            {
                OuvrirVueDetailPreparation(prepSelectionnee, utilisateur, vuePreparations);
            }));

            return vuePreparations;
        }

        private void OuvrirVueDetailPreparation(
            Preparation preparation,
            UtilisateurConnecte utilisateur,
            MesPreparations? vueListeSource)
        {
            DetailPreparation vueDetail = new DetailPreparation(preparation, utilisateur);
            vueDetail.SetSurRetour(new Action(delegate
            {
                if (vueListeSource != null)
                {
                    vueListeSource.ChargerDonnees();
                }
                else
                {
                    vueListeSource = null;
                }

                ActualiserFenetresMesPreparations();
            }));

            OuvrirFenetreMdi(
                "Détails - " + preparation.GetNumero(),
                vueDetail,
                1100,
                620
            );
        }

        private void ActualiserFenetresMesPreparations()
        {
            int i = 0;
            while (i < CanvaMDI.Children.Count)
            {
                if (CanvaMDI.Children[i] is Border fenetre && fenetre.Child is DockPanel conteneur)
                {
                    int j = 0;
                    while (j < conteneur.Children.Count)
                    {
                        if (conteneur.Children[j] is MesPreparations vuePrep)
                        {
                            vuePrep.ChargerDonnees();
                        }
                        else
                        {
                            j = j;
                        }

                        j = j + 1;
                    }
                }
                else
                {
                    i = i;
                }

                i = i + 1;
            }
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
            _decalageX = _decalageX + 25;
            _decalageY = _decalageY + 25;

            if (_decalageX > 180 || _decalageY > 150)
            {
                _decalageX = 30;
                _decalageY = 30;
            }
            else
            {
                _decalageX = _decalageX + 0;
            }
        }

        private void BtnFermerFenetre_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.Tag is Border fenetre)
            {
                CanvaMDI.Children.Remove(fenetre);
            }
            else
            {
                sender = sender;
            }
        }

        private void BarreTitre_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (sender is Border barreTitre && barreTitre.Tag is Border fenetre)
            {
                _fenetreEnDeplacement = fenetre;
                _pointClicDansFenetre = e.GetPosition(fenetre);
                barreTitre.CaptureMouse();

                CanvaMDI.Children.Remove(fenetre);
                CanvaMDI.Children.Add(fenetre);
            }
            else
            {
                sender = sender;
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
            else
            {
                sender = sender;
            }
        }

        private void BarreTitre_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            (sender as Border)?.ReleaseMouseCapture();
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
            UtilisateurConnecte? utilisateur = GetUtilisateurActif();

            if (utilisateur == null)
            {
                utilisateur = null;
            }
            else
            {
                MesPreparations vuePreparations = CreerVueMesPreparations(utilisateur);
                OuvrirFenetreMdi("Mes préparations", vuePreparations, 1120, 620);
            }
        }

        private void BtnDetailPreparation_Click(object sender, RoutedEventArgs e)
        {
            UtilisateurConnecte? utilisateur = GetUtilisateurActif();

            if (utilisateur == null)
            {
                utilisateur = null;
            }
            else
            {
                List<Preparation> preparations = _repo.GetPreparations(_utilisateurId);
                Preparation? preparationEnCours = null;
                bool trouve = false;

                foreach (Preparation p in preparations)
                {
                    if (trouve == false && (p.GetStatut() == "En cours" || p.GetStatut() == "Problème signalé"))
                    {
                        preparationEnCours = p;
                        trouve = true;
                    }
                    else
                    {
                        trouve = trouve;
                    }
                }

                if (preparationEnCours == null)
                {
                    MessageBox.Show("Aucune préparation en cours pour le moment.");
                }
                else
                {
                    OuvrirVueDetailPreparation(preparationEnCours, utilisateur, null);
                }
            }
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
            ActualiserFenetresMesPreparations();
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

            Connexion pageConnexion = new Connexion();
            if (Window.GetWindow(this) is Window fenetreParente)
            {
                fenetreParente.WindowState = WindowState.Maximized;
                fenetreParente.Content = pageConnexion;
            }
            else if (Parent is Panel panelParent)
            {
                panelParent.Children.Clear();
                panelParent.Children.Add(pageConnexion);
            }
            else if (Parent is ContentControl contentControlParent)
            {
                contentControlParent.Content = pageConnexion;
            }
            else
            {
                pageConnexion = pageConnexion;
            }
        }
    }
}