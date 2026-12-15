using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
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
    /// Interaction logic for ListeDemandes.xaml
    /// </summary>
    public partial class ListeDemandes : UserControl
    {
        private readonly BDD BDD = new();
        public ListeDemandes()
        {
            InitializeComponent();
        }

        private async void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            // Récupération du nombre de demandes
            string nbDemandesOuvertes = await BDD.RecupererNbDemandesOuvertes();
            string nbDemandesTraitees = await BDD.RecupererNbDemandesTraitees();
            NbDemandesOuvertes.Text += nbDemandesOuvertes;
            NbDemandesTraitees.Text += nbDemandesTraitees;

            // Remplissage des list view
            List<Demande> listeDemandes = await BDD.RecupererDemandesOuvertes();
            lv_demandes.ItemsSource = listeDemandes;
            List<Demande> listeDemandesTraitees = await BDD.RecupererDemandesTraitees();
            lv_demandes_traitees.ItemsSource = listeDemandesTraitees;

            // Déactivation de la page de détail par défaut
            titreDemande.Visibility = Visibility.Hidden;
            detailDemande.Visibility = Visibility.Hidden;
        }

        private async void RendreDemande_Click(object sender, RoutedEventArgs e)
        {
            // Récupère le numéro de la demande à la fin du texte ("Détail de la demande n°2")
            Match match = Regex.Match(tbNumero.Text, @"\d+\s*$");
            if (!match.Success || !int.TryParse(match.Value, out int id))
            {
                MessageBox.Show("Aucune demande sélectionnée.");
                return;
            }

            try
            {
                // Cariste retiré de la demande
                int nbLignesModifiees = await BDD.RendreDemande(id);
                if (nbLignesModifiees == 0)
                {
                    MessageBox.Show("La demande n'a pas pu être rendue.");
                    return;
                }

                // Refresh de la list view des demandes ouvertes
                lv_demandes.ItemsSource = null;
                lv_demandes.ItemsSource = await BDD.RecupererDemandesOuvertes();
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Erreur base de données : {ex.Message}");
            }
        }

        private Demande? _demandeSelectionnee;
        private UtilisateurConnecte _utilisateur;   // l'utilisateur connecté (à adapter)

        private async void ListeBouton_Click(object sender, RoutedEventArgs e)
        {
            var ligne = ((Button)sender).DataContext as Demande;
            if (ligne == null) return;
            _demandeSelectionnee = ligne;

            tbNumero.Text = "Détail de la demande n°" + ligne.Numero;
            tbStatut.Text = ligne.Statut;
            tbNomProduit.Text = ligne.Produit;
            tbZone.Text = ligne.Zone;
            tbPreparateur.Text = ligne.Preparateur;
            tbCariste.Text = ligne.Cariste;

            // Texte du bouton selon le statut de la demande
            bool enAttente = ligne.Statut == "En attente";
            Confirmer.Content = enAttente ? "Prendre en charge" : "Confirmer le déplacement";

            // Seul le cariste qui a pris la demande peut confirmer le déplacement
            bool estMaDemande = ligne.Cariste == $"{_utilisateur.Prenom} {_utilisateur.Nom}";
            Confirmer.IsEnabled = enAttente || estMaDemande;

            // Préremplissage des emplacements (palette en hauteur + picking)
            var emp = await BDD.RecupererEmplacementsDemande(int.Parse(ligne.Numero.ToString()));
            tbHautAllee.Text = emp?.HautAllee?.ToString() ?? "";
            tbHautEtage.Text = emp?.HautEtage?.ToString() ?? "";
            tbHautNum.Text = emp?.HautNum?.ToString() ?? "";
            tbHautColis.Text = emp?.Colis.ToString() ?? "";
            tbPickAllee.Text = emp?.PickAllee?.ToString() ?? "";
            tbPickEtage.Text = emp?.PickEtage?.ToString() ?? "";
            tbPickNum.Text = emp?.PickNum?.ToString() ?? "";
            tbPickColis.Text = tbHautColis.Text;   // même nombre de colis des deux côtés

            titreDemande.Visibility = Visibility.Visible;
            detailDemande.Visibility = Visibility.Visible;
        }

        private async void Confirmer_Click(object sender, RoutedEventArgs e)
        {
            if (_demandeSelectionnee == null) return;
            int idDemande = int.Parse(_demandeSelectionnee.Numero.ToString());

            try
            {
                if (_demandeSelectionnee.Statut == "En attente")
                {
                    // Prise en charge
                    int nb = await BDD.PrendreEnChargeDemande(idDemande, _utilisateur.Id);
                    if (nb == 0)
                    {
                        MessageBox.Show("Cette demande vient d'être prise en charge par quelqu'un d'autre.");
                    }
                }
                else
                {
                    // Confirmation du déplacement
                    if (!int.TryParse(tbHautAllee.Text, out int hAllee) || !int.TryParse(tbHautEtage.Text, out int hEtage) ||
                        !int.TryParse(tbHautNum.Text, out int hNum) || !int.TryParse(tbPickAllee.Text, out int pAllee) ||
                        !int.TryParse(tbPickEtage.Text, out int pEtage) || !int.TryParse(tbPickNum.Text, out int pNum) ||
                        !int.TryParse(tbHautColis.Text, out int colis))
                    {
                        MessageBox.Show("Renseigne tous les emplacements et le nombre de colis (nombres entiers).");
                        return;
                    }

                    await BDD.ConfirmerDeplacement(idDemande, _utilisateur.Id, hAllee, hEtage, hNum, pAllee, pEtage, pNum, colis);
                }
            }
            catch (SqlException ex) when (ex.Number >= 50001 && ex.Number <= 50008)
            {
                MessageBox.Show(ex.Message);   // message prévu dans la procédure
                return;
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Erreur base de données : {ex.Message}");
                return;
            }

            // Rafraîchissement des listes et fermeture du détail
            lv_demandes.ItemsSource = await BDD.RecupererDemandesOuvertes();
            // lv_demandesTraitees.ItemsSource = await BDD.RecupererDemandesTraitees();   // ton ListView du bas
            // + recharge les compteurs "Ouvertes / Traitées aujourd'hui"
            detailDemande.Visibility = Visibility.Collapsed;
            titreDemande.Visibility = Visibility.Collapsed;
        }
    }
}
