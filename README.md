# MonApp — WPF + SQLite

Application WPF (MVVM) sur SQLite, générée à partir du schéma de la base
(8 tables : `employee`, `authorization_to_work`, `events`, `team_schedule`,
`authorizations`, `list_events`, `Travaille`, `occupied_workstation`).

## Structure

```
MonApp.sln
├── src/
│   ├── MonApp.Core/            # Modèles, dépôts, accès SQLite (testable, sans UI)
│   │   ├── Models/             # 8 entités (INotifyPropertyChanged via CommunityToolkit)
│   │   ├── Repositories/       # 8 interfaces + 8 implémentations Dapper
│   │   └── Database/           # DbConnectionFactory, DatabaseInitializer, Schema.sql (embarqué)
│   └── MonApp/                 # WPF : App (DI), MainWindow, Views, ViewModels
└── tests/
    └── MonApp.Core.Tests/      # xUnit sur SQLite :memory:
```

## Prérequis

- .NET 8 SDK (Windows pour lancer l'application WPF)

## Commandes

```bash
dotnet build MonApp.sln          # compiler
dotnet test                      # lancer les tests
dotnet run --project src/MonApp  # lancer l'application
```

## Base de données

- Emplacement en production : `%APPDATA%\MonApp\app.db`
- Créée/mise à jour automatiquement au démarrage depuis `Schema.sql`
  (`CREATE TABLE IF NOT EXISTS`, embarqué comme ressource dans MonApp.Core)
- Les tests utilisent une base `:memory:` partagée (`cache=shared`), recréée à chaque test

## Notes de conversion du schéma d'origine

| D'origine | Généré | Raison |
|---|---|---|
| `id INT` + `PRIMARY KEY(id)` | `id INTEGER PRIMARY KEY` | En SQLite, seul `INTEGER PRIMARY KEY` fait de la colonne un alias du rowid (auto-incrément) ; `INT PRIMARY KEY` accepterait des clés `NULL` |
| Colonnes de clés primaires composites sans `NOT NULL` | `NOT NULL` ajouté | Même quirk SQLite sur les clés primaires |
| `LOGICAL` | conservé, mappé en `bool` C# | SQLite stocke en `INTEGER` (0/1) |
| `DATE` | `DateTime` C# | Stocké en TEXT ISO 8601 par Microsoft.Data.Sqlite |
| `date_origin`, `start_date`, `end_date` (VARCHAR) | `string` C# | Fidèle au schéma déclaré |

`PRAGMA foreign_keys = ON` est exécutée à chaque ouverture de connexion
(SQLite désactive les clés étrangères par défaut).

## Écrans

Un écran de démonstration complet est fourni : `Views/EmployeesView.xaml` +
`ViewModels/EmployeesViewModel.cs` (liste, ajout, modification, suppression des
employés). Dupliquer ce couple Vue/ViewModel pour les autres tables
(`AuthorizationToWork`, `Event`, `TeamSchedule`, `Authorizations`, `ListEvents`,
`Travaille`, `OccupiedWorkstation`) et enregistrer les dépôts correspondants
dans `App.xaml.cs`.
