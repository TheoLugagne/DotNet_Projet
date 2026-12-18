# Labyrinth Runners

[![.NET CI](https://github.com/TheoLugagne/DotNet_Projet/actions/workflows/dotnet.yml/badge.svg)](https://github.com/TheoLugagne/DotNet_Projet/actions/workflows/dotnet.yml)

Projet ALTN71 (.Net et C#, EFREI). Des explorateurs (« crawlers ») pilotés par un client console
doivent sortir le plus vite possible d'un labyrinthe géré par un serveur, en ramassant des trésors
et en cartographiant le labyrinthe.

## Structure de la solution

| Projet | Rôle |
|---|---|
| `Labyrinth.Core` | Bibliothèque commune : labyrinthe, tuiles, crawlers, objets collectables, parseur ASCII |
| `Labyrinth.Client` | Client console qui crée et pilote les explorateurs |
| `Labyrinth.Server` | Serveur d'entraînement (API minimale ASP.Net) |
| `Labyrinth.Tests` | Tests unitaires NUnit |

Les réglages communs à tous les projets (net10.0, Nullable, avertissements traités comme erreurs)
sont dans `Directory.Build.props`.

## Prérequis

- [SDK .NET 10](https://dotnet.microsoft.com/download/dotnet/10.0)

## Compiler et tester

```bash
dotnet build Labyrinth.slnx
dotnet test Labyrinth.slnx
```

## Lancer le serveur d'entraînement

```bash
dotnet run --project Labyrinth.Server
```

Le serveur écoute sur `http://localhost:5000`. La route `GET /health` permet de vérifier qu'il répond.

## Lancer le client

```bash
# Démo locale (sans serveur) : exploration aléatoire d'un labyrinthe ASCII
dotnet run --project Labyrinth.Client

# Connexion à un serveur
dotnet run --project Labyrinth.Client -- --server http://localhost:5000 --appkey <clé>
# ou, en positionnel
dotnet run --project Labyrinth.Client -- http://localhost:5000 <clé>
```

Les exécutables du client pour Windows et Linux sont aussi disponibles dans les
[releases](https://github.com/TheoLugagne/DotNet_Projet/releases).

## Intégration continue

Le workflow `.github/workflows/dotnet.yml` s'exécute à chaque push et pull request sur `main` :

1. compilation de tous les projets de la solution en Release ;
2. lancement des tests avec couverture de code ;
3. archivage des artefacts : résultats de tests, client et serveur publiés.

Pousser un tag `v*` crée en plus une release GitHub avec le client en exécutable unique :

```bash
git tag v0.1.0
git push origin v0.1.0
```

## Équipe

- Théo Lugagne
- Dorian Police
- Antonin Das Neves
- Rayane El Younsi
