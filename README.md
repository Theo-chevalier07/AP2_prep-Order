# Prep'Order

Application client/serveur de gestion et de suivi des préparations de commandes développée pour la base logistique Intermarché d'Heudebouville.

## Démarrage

Ce projet est réalisé en **C# (WPF)** sous **Visual Studio** avec une base de données **SQL Server**. Toutes les requêtes SQL sont encapsulées dans des procédures stockées et automatisées via des triggers lorsque nécessaire.

## Fonctionnalités

L'application propose une authentification unique à l'ouverture, puis redirige l'utilisateur vers une fenêtre de type **MDI** selon son rôle :

* **Module Responsable** :
  * Importation de commandes via fichier CSV.
  * Découpage automatique des commandes par zone de stockage (`Sec`, `DPH`, `Liquide`).
  * Visualisation et assignation des préparateurs disponibles selon leur zone.
  * Tableau de bord de suivi de l'avancement des préparations.
  * Gestion des comptes utilisateurs, des rôles et des zones d'affectation.
* **Module Préparateur de commandes** :
  * Consultation des commandes assignées à sa zone uniquement (produits, quantités, emplacements).
  * Mise à jour du statut des préparations (`en cours`, `terminée`, signalement de problème).
  * Notification aux caristes en cas de rupture de stock en zone de picking.
* **Module Cariste** :
  * Consultation des demandes de palettes manquantes (produit, quantité, zone de destination).
  * Confirmation de la mise en place d'une palette en zone de picking.
  * Tableau de bord du stockage en hauteur (racks, allées, étages et emplacements au format `A04_E00_12`).

## Technologies utilisées

* **Visual Studio** (développement C# / WPF).
* **SQL Server** / **SSMS** (base de données, procédures stockées et triggers).
* **Git / GitHub** (gestion des versions).
* **Trello** & **Gantt** (suivi des tâches et planification).

### Installation locale

1. Vérifiez que vous disposez de **Visual Studio** (charge de travail *.NET Desktop Development*) et d'une instance **SQL Server** active.
2. Importez la base de données en exécutant le script SQL fourni (`script.sql puis procedure_supp.sql`) dans SQL Server Management Studio (SSMS) :
3. Ouvrez la solution `.sln` dans **Visual Studio**.
4. Vérifiez et adaptez la chaîne de connexion `ConnectionString` vers votre instance SQL Server dans la classe de gestion de la base de données (`BDD.cs`) ou le fichier de configuration.
5. Compilez et lancez l'application (`F5`).

### Identifiants de test

* **Compte Responsable** : `[smoreau]` / `[Test1234!]`
* **Compte Préparateur** : `[hmartin]` / `[Test1234]`
* **Compte Cariste** : `[jpetit]` / `[Test1234]`

## Crédits / Auteurs

*  [Théo Chevalier]
*  [Eliot Fontaine]
*  [Lilian Coutant]