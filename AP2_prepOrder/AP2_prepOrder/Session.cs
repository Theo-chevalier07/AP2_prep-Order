using System;
using System.Collections.Generic;
using System.Text;

namespace AP2_prepOrder
{
    internal class Session
    {

        // Utilisateur actuellement connecté (null si personne)
        public static UtilisateurConnecte? Utilisateur { get; private set; }

        public static bool EstConnecte => Utilisateur != null;

        public static string NomComplet => Utilisateur is null ? "" : $"{Utilisateur.Prenom} {Utilisateur.Nom}";

        public static void Connecter(UtilisateurConnecte utilisateur) => Utilisateur = utilisateur;

        public static void Deconnecter() => Utilisateur = null;

    }
}
