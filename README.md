# ImmoGest

ImmoGest est une application académique de gestion immobilière écrite en C# avec .NET 10. Elle permet de gérer les biens, les propriétaires, les locataires, les contrats de location et les paiements depuis une application Console ou une API REST.

Les données sont enregistrées dans des listes en mémoire. Elles disparaissent quand l’application s’arrête. La Console et l’API partagent le même code métier, mais leurs processus gardent chacun leurs propres données.

## Prérequis

- SDK .NET 10
- Un terminal ou un éditeur C# comme Visual Studio Code

Pour vérifier l’installation de .NET :

```bash
dotnet --version
```

## Projets de la solution

- `ImmoGest.Core` contient le modèle métier, les repositories, les services et les exceptions.
- `ImmoGest.Api` expose les fonctions par HTTP avec ASP.NET Core.
- `ImmoGest.Console` propose des menus pour utiliser les mêmes services métier.
- `ImmoGest.Tests` contient les tests des modèles, repositories, services et routes HTTP.

## Architecture du code

```text
ImmoGest.sln
├── ImmoGest.Core
│   ├── Models/                 Objets du domaine : BienImmobilier, ContratLocation…
│   ├── Enums/                  Statuts des biens et des contrats
│   ├── Repositories/           Interfaces d'accès aux données
│   │   └── Implementations/    Repositories qui utilisent des List<T>
│   ├── Services/               Interfaces et règles métier
│   │   └── Implementations/   Création, validation et gestion des entités
│   ├── Exceptions/             Erreurs métier
├── ImmoGest.Api
│   ├── Controllers/            Routes et réponses HTTP
│   ├── DTOs/                   Données reçues et retournées par l'API
│   ├── Mappings/               Conversion entre modèles et DTO
│   └── Program.cs              Démarrage de l'API
├── ImmoGest.Console
│   ├── Controllers/            Appels aux services depuis les menus
│   ├── Views/                  Menus, saisie et affichage
│   └── Program.cs              Démarrage de la Console
└── ImmoGest.Tests
    ├── Models/
    ├── Repositories/
    ├── Services/
    └── Integration/
```

Le chemin d’une opération est le suivant :

```text
Utilisateur → contrôleur (API ou Console) → service → repository → liste en mémoire
                                      ↘ modèles métier ↗
```

Les services appliquent les règles métier. Les repositories manipulent les listes. Les contrôleurs ne changent pas directement les données. L’API utilise des DTO pour échanger les identifiants des entités liées; dans le modèle métier, les liens sont des références directes aux objets.

## Restaurer, compiler et lancer les tests

Depuis le dossier qui contient `ImmoGest.sln` :

```bash
dotnet restore ImmoGest.sln
dotnet build ImmoGest.sln
dotnet test ImmoGest.sln
```

## Démarrer l’API

Depuis la racine du dépôt :

```bash
dotnet run --project ImmoGest.Api/ImmoGest.Api.csproj -- --urls http://localhost:5080
```

L’API écoute alors à l’adresse `http://localhost:5080`. Les routes disponibles sont :

| Fonction | Routes principales |
| --- | --- |
| Biens | `/api/biens` |
| Propriétaires | `/api/proprietaires` |
| Locataires | `/api/locataires` |
| Contrats | `/api/contrats` |
| Paiements | `/api/paiements` |
| Statistiques | `/api/statistiques` |

Exemple : consulter les biens dans un navigateur ou avec `curl` :

```bash
curl http://localhost:5080/api/biens
```

Pour créer un propriétaire :

```bash
curl -X POST "http://localhost:5080/api/proprietaires" -H "Content-Type: application/json" -d '{"nom":"Doe","prenom":"Jane","telephone":"600000000","email":"jane@example.com"}'
```

Les actions POST et PUT reçoivent leurs données au format JSON dans le body (`FromBody`). Les réponses contiennent les modèles métier : les objets liés (propriétaire, bien, locataire, contrat) sont inclus dans la réponse.

La réponse contient l’identifiant du propriétaire. Utilise cet identifiant dans `proprietaireId` pour créer un bien :

```bash
curl -X POST "http://localhost:5080/api/biens" -H "Content-Type: application/json" -d '{"type":"Maison","adresse":"Akwa","description":"Maison","loyer":100000,"proprietaireId":1,"nombreEtages":1,"avecJardin":true}'
```

Pour créer un contrat, envoie `POST /api/contrats` avec le body JSON `{"bienId":1,"locataireId":1,"dateDebut":"2026-12-01","dateFin":"2027-12-01","loyer":100000}`.
Pour enregistrer un paiement, envoie `POST /api/paiements` avec le body JSON `{"contratId":1,"montant":100000,"datePaiement":"2026-12-10"}`.
Les modifications PUT envoient également les champs modifiés dans un body JSON, avec l’identifiant dans la route.

Pour filtrer les biens, utilise les paramètres de requête. Par exemple :

```bash
curl "http://localhost:5080/api/biens?type=Maison&statut=Disponible"
```

Les erreurs métier sont traduites en réponses HTTP par les contrôleurs. Aucun middleware de gestion des erreurs n’est installé dans cette version. Swagger n’est pas configuré; les routes peuvent être utilisées avec `curl` ou Postman.

Pour arrêter l’API, retourne au terminal et appuie sur `Ctrl+C`.

## Démarrer la Console

Ouvre un terminal à la racine du dépôt (le dossier contenant `ImmoGest.sln`), puis lance :

```bash
dotnet run --project ImmoGest.Console/ImmoGest.Console.csproj
```

Le menu principal s’affiche dans le terminal. Choisis une rubrique, puis une opération. Pour quitter, choisis `0`.

## Démarrer les deux applications

La Console et l’API sont deux applications distinctes. Pour les utiliser en même temps, démarre l’API dans un terminal et la Console dans un second terminal, avec les commandes ci-dessus. Elles ne partagent pas leurs données : chaque application garde ses propres listes en mémoire, qui sont effacées quand elle s’arrête.

Pour arrêter chaque application, place-toi dans son terminal et appuie sur `Ctrl+C` (dans la Console, tu peux aussi choisir `0`).

## Plan et progression

Le détail des étapes, des décisions de conception et de leur état se trouve dans [PLAN_DEVELOPPEMENT.md](PLAN_DEVELOPPEMENT.md).

## Version Console simplifiée et données de départ

Le fichier `Program.cs` crée une `Application` et appelle `Demarrer()`.
La préparation des repositories, services et vues se trouve dans `Application.cs`.
Les vues appellent les services sans contrôleurs intermédiaires ; `MenuController`
ouvre simplement la rubrique choisie. Les saisies numériques utilisent `TryParse`
et les dates se saisissent au format `jj/mm/aaaa`.

Les constructeurs des repositories ajoutent automatiquement :

- 4 propriétaires ;
- 6 appartements (identifiants 1 à 6) ;
- 5 maisons (identifiants 7 à 11) ;
- 5 locataires ;
- 4 contrats actifs (biens 1, 2, 7 et 8, locataires 1 à 4) ;
- 4 paiements, un loyer par contrat, soit 385 000 FCFA au total.

Les contrats commencent le premier jour du mois de démarrage et durent un an.
Les biens liés à ces contrats sont occupés : 4 occupés et 7 disponibles.
Les nouveaux identifiants suivent les données existantes (bien 12, propriétaire 5,
locataire 6, contrat 5, paiement 5).
Ces données sont chargées aussi dans l’API, qui utilise les mêmes repositories.
Chaque application conserve sa propre copie en mémoire et les données sont
réinitialisées à chaque démarrage.
Les statistiques sont calculées à partir de ces données.
