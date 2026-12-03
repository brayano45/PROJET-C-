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

- `ImmoGest.Core` contient le modèle métier, les repositories, les services, les exceptions et l’enregistrement des dépendances.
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
│   └── DependencyInjection/    Enregistrement des repositories et services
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
curl -X POST http://localhost:5080/api/proprietaires \
  -H "Content-Type: application/json" \
  -d '{"nom":"Doe","prenom":"Jane","telephone":"600000000","email":"jane@example.com"}'
```

La réponse contient l’identifiant du propriétaire. Utilise cet identifiant dans le champ `proprietaireId` pour créer un bien. Pour créer une maison, le corps de la requête `/api/biens` peut ressembler à ceci :

```json
{
  "type": "Maison",
  "adresse": "Akwa",
  "description": "Maison avec jardin",
  "loyer": 100000,
  "proprietaireId": 1,
  "nombreEtages": 1,
  "avecJardin": true
}
```

Pour filtrer les biens, utilise les paramètres de requête. Par exemple :

```bash
curl "http://localhost:5080/api/biens?type=Maison&statut=Disponible"
```

Les erreurs métier sont traduites en réponses HTTP par les contrôleurs. Aucun middleware de gestion des erreurs n’est installé dans cette version. Swagger n’est pas configuré; les routes peuvent être utilisées avec `curl` ou Postman.

Pour arrêter l’API, retourne au terminal et appuie sur `Ctrl+C`.

## Démarrer la Console

Dans un autre terminal, depuis la racine du dépôt :

```bash
dotnet run --project ImmoGest.Console/ImmoGest.Console.csproj
```

Choisis une rubrique dans le menu principal, puis une opération dans le menu correspondant. Pour créer un bien, il faut d’abord créer son propriétaire. Pour créer un contrat, il faut déjà avoir le bien et le locataire.

Pour quitter, choisis `0`. Les données saisies dans la Console sont indépendantes de celles de l’API et sont perdues à l’arrêt du programme.

## Plan et progression

Le détail des étapes, des décisions de conception et de leur état se trouve dans [PLAN_DEVELOPPEMENT.md](PLAN_DEVELOPPEMENT.md).
