# ColdStock Pro - Système de Gestion des Chambres Froides

## Description
ColdStock Pro est un système de gestion des chambres froides développé en ASP.NET MVC avec C#. Il permet de gérer les produits stockés, les clients, les transactions d'entrée/sortie et les rapports.

## Fonctionnalités
- **Authentification sécurisée** avec hachage SHA256 des mots de passe
- **Dashboard** avec statistiques en temps réel
- **Gestion de l'infrastructure** (chambres froides, frégons, zones)
- **Gestion des produits** et prix de stockage
- **Gestion des clients** avec informations complètes
- **Transactions** (bons d'entrée et de sortie)
- **Rapports et statistiques**
- **Interface moderne** basée sur AdminLTE

## Prérequis
- Visual Studio 2019 ou plus récent
- SQL Server 2014 ou plus récent
- .NET Framework 4.7.2

## Installation

### 1. Base de données
1. Créez une base de données SQL Server nommée `FrozenInventoryDB`
2. Exécutez le script de création des tables fourni dans la documentation
3. Exécutez le script `App_Data/InsertTestUser.sql` pour créer un utilisateur de test

### 2. Configuration de la connexion
La chaîne de connexion est configurée dans `Web.config` :
```xml
<connectionStrings>
    <add name="FrozenInventoryDB" 
         connectionString="Data Source=DESKTOP-9C0PAU8;Initial Catalog=FrozenInventoryDB;Integrated Security=True;MultipleActiveResultSets=True" 
         providerName="System.Data.SqlClient" />
</connectionStrings>
```

**Modifiez le nom du serveur (`DESKTOP-9C0PAU8`) selon votre configuration.**

### 3. Packages NuGet
Les packages suivants sont requis :
- EntityFramework 6.4.4
- Microsoft.AspNet.Mvc 5.2.7
- Bootstrap 3.4.1
- jQuery 3.4.1

### 4. Compilation et exécution
1. Ouvrez le projet dans Visual Studio
2. Restaurez les packages NuGet
3. Compilez le projet
4. Exécutez l'application

## Utilisation

### Connexion
- **URL de connexion** : `http://localhost:port/Account/Login`
- **Utilisateur de test** : `admin`
- **Mot de passe** : `admin123`

### Navigation
Le système dispose d'un menu latéral avec les sections suivantes :
- **Tableau de bord** : Vue d'ensemble avec statistiques
- **Infrastructure** : Gestion des chambres froides
- **Produits** : Gestion des produits stockés
- **Clients** : Gestion des clients
- **Documents** : Factures et paiements
- **Transactions** : Bons d'entrée et de sortie
- **Rapports** : Statistiques et analyses

## Structure du projet

```
FrozenInventorySystem/
├── Controllers/          # Contrôleurs MVC
├── Models/              # Modèles Entity Framework
├── Views/               # Vues Razor
├── Content/             # Fichiers statiques (CSS, JS, images)
├── Scripts/             # Scripts JavaScript
├── App_Data/            # Données et scripts SQL
├── Filters/             # Filtres d'authentification
└── Web.config           # Configuration de l'application
```

## Sécurité
- Authentification par formulaire avec hachage SHA256
- Sessions sécurisées
- Protection CSRF avec tokens anti-falsification
- Filtres d'authentification sur tous les contrôleurs

## Développement
Pour ajouter de nouvelles fonctionnalités :
1. Créez les modèles Entity Framework dans `Models/`
2. Ajoutez les contrôleurs dans `Controllers/`
3. Créez les vues correspondantes dans `Views/`
4. Mettez à jour le menu dans `Views/Shared/_Layout.cshtml`

## Support
Pour toute question ou problème, consultez la documentation ou contactez l'équipe de développement.

## Licence
Ce projet est développé pour un usage interne.
