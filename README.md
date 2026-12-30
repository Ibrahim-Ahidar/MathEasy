# MathEasy

Application Blazor Server (.NET 8) d'étude des mathématiques, avec une base de données SQL Server `MathEasyDB`.

## Logiciels requis

- SDK .NET 9.0.200 ou plus récent (.NET 10 conseillé), nécessaire pour le format `.slnx`, avec le runtime ASP.NET Core 8.0
- SQL Server (Express suffit) avec l'authentification Windows
- Git

Le support de .NET 8 a pris fin en novembre 2026 ; pour passer à .NET 10, remplacez `<TargetFramework>net8.0</TargetFramework>` par `net10.0` dans `MathEasy_EtudeDesFonctions/MathEasy_EtudeDesFonctions.csproj`.

## Installation

```
git clone <adresse-du-depot>
cd MathEasy
dotnet restore
dotnet tool restore
```

## Configuration de la base

La chaîne de connexion `MathEasyDB` se trouve dans `MathEasy_EtudeDesFonctions/appsettings.json` :

```
Server=.\SQLEXPRESS01;Database=MathEasyDB;Trusted_Connection=True;TrustServerCertificate=True
```

Adaptez le nom du serveur (`.\SQLEXPRESS01`) à votre installation. Dans le fichier JSON, la barre oblique inverse s'écrit `\\`.

## Commandes de migration

```
dotnet tool restore
dotnet ef database update --project MathEasy_EtudeDesFonctions
```

La base, les tables, les données de départ et les procédures stockées sont créées. Les migrations ne sont pas appliquées au démarrage de l'application.

Les requêtes de l'exercice 3 sont dans `Database/scripts-exercice3.sql`.

## Lancement

```
dotnet run --project MathEasy_EtudeDesFonctions
```

Ouvrez ensuite http://localhost:5023.
