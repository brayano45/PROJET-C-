# Suivi du projet dans ce dépôt

> Ce fichier est la référence de progression pour le développement d’ImmoGest. L’ordre défini dans le plan ci-dessous doit être respecté. Une étape n’est considérée comme terminée que lorsque ses critères de validation sont atteints et que l’étape est validée explicitement par l’équipe.

## Consignes de réalisation convenues

- Avancer dans l’ordre des étapes du plan, sans commencer une couche dont les prérequis ne sont pas validés.
- Utiliser une syntaxe C# standard, explicite et lisible, adaptée à une équipe qui débute en C#. Éviter les raccourcis et syntaxes avancées lorsqu’une écriture simple est possible.
- Documenter le code en français avec des commentaires naturels qui expliquent le rôle des éléments dans ImmoGest.
- Respecter les responsabilités des couches : le contrôleur délègue au service, le service applique les règles métier et délègue au repository; le Model ne dépend pas des couches applicatives.
- Pour chaque étape, suivre les fichiers, signatures, dépendances, règles et critères du plan. Ne pas introduire de fonctionnalités hors périmètre sans décision de l’équipe.
- Après une étape, vérifier ses critères et noter son état ici avant d’entamer la suivante.

## État réel au 29 novembre 2026

| Étape | Sujet | État dans le dépôt |
| --- | --- | --- |
| 1 | Initialisation et organisation de la solution .NET | **Validée par l’équipe**. |
| 2 | Couche Model | **Validée par l’équipe**. Les sept entités et les deux énumérations sont dans `ImmoGest.Core/Models` et `ImmoGest.Core/Enums`. Les entités utilisent des références directes entre objets; les identifiants restent aux frontières API et dans les opérations de recherche. |
| 3 | Interfaces Repository | **Réalisée et compilation vérifiée** : les cinq interfaces sont créées dans `ImmoGest.Core/Repositories`. |
| 4 | Implémentations Repository | **Réalisée et compilation vérifiée** : les cinq repositories utilisent des listes privées, retournent des `List<T>` et construisent les résultats filtrés avec des boucles simples. `ToList()`, les verrous, `FindIndex()` et `RemoveAll()` ne sont pas utilisés dans les implémentations. Pour `Rechercher`, `type` correspond à `Maison` ou `Appartement`, `adresse` cherche le texte indiqué, et les critères se combinent ou peuvent être omis. |
| 5 | Exceptions personnalisées | **Réalisée et compilation vérifiée** : les trois exceptions sont dans `ImmoGest.Core/Exceptions`. |
| 6 | Interfaces Service | **Réalisée et compilation vérifiée** : les six interfaces sont dans `ImmoGest.Core/Services`; `Statistiques` est un modèle de classe explicite. |
| 7 | Implémentations Service | **Réalisée et compilation vérifiée** : les six services appliquent les règles métier prévues et reçoivent leurs repositories par constructeur. |
| 8 | Injection des dépendances | **Réalisée** : les repositories sont enregistrés en Singleton et les services en Scoped. |
| 9 | DTO et mapping | **Réalisée** : les entrées et sorties HTTP utilisent des classes DTO et un mapping manuel. |
| 10 | Contrôleurs ASP.NET Core | **Réalisée** : les 27 routes prévues sont définies; les exceptions sont traduites dans la classe de base des contrôleurs. |
| 11 | Middleware de gestion des erreurs | **Reportée selon la consigne de l’équipe** : aucun middleware n’est utilisé. |
| 12 | Application Console | **Réalisée** : menu et opérations de gestion reliés aux services. |
| 13 | Tests et validation finale | **Réalisée** : tests de modèles, repositories, services et scénario HTTP complet. |

### Prochaine action dans l’ordre

Le plan est terminé pour cette version, à l’exception du middleware de gestion des erreurs qui reste reporté selon la consigne de l’équipe.

---

# **ImmoGest — Plan technique complet de développement**

L'objectif est de transformer votre cahier des charges en un **plan de développement directement exploitable**, dans lequel chaque classe, chaque interface, chaque méthode et chaque dépendance est définie avant de commencer l'implémentation.

On ne va donc pas développer ImmoGest fonctionnalité par fonctionnalité en mélangeant les couches. On va construire progressivement les fondations de l'application, respecter les dépendances architecturales et valider chaque couche avant de passer à la suivante.

Pour chaque étape, nous allons définir :

- Les fichiers à créer.
- Les classes et leurs attributs.
- Les constructeurs.
- Les signatures exactes des méthodes.
- Les interfaces et leurs implémentations.
- Les dépendances entre les composants.
- Les règles métier à implémenter.
- Les critères de validation avant de passer à l'étape suivante.

Les corps des méthodes resteront à développer par votre équipe. Le but est de savoir précisément **quoi programmer, dans quel ordre et avec quelles responsabilités**.

# **1. Objectif et contraintes techniques**

D'après le cahier des charges ImmoGest 2026-2027, l'application doit permettre la gestion des biens immobiliers, des propriétaires, des locataires, des contrats de location et des paiements, avec deux points d'entrée : une application console et une API REST ASP.NET Core.

Les deux doivent exploiter les mêmes composants métier.&#x20;

ImmoGest_2026-2027 (1).pdf



| Composant                  | Technologie retenue            |
| -------------------------- | ------------------------------ |
| Langage                    | C#                             |
| Plateforme                 | .NET                           |
| API                        | ASP.NET Core Web API           |
| Architecture               | MVC avec séparation en couches |
| Stockage                   | `List<T>` en mémoire           |
| Accès aux données          | Repository Pattern             |
| Logique métier             | Service Layer                  |
| Injection des dépendances  | Dependency Injection           |
| Recherches et statistiques | LINQ et expressions lambda     |
| Tests API                  | Swagger / Postman              |
| Versionnement              | Git et GitHub                  |

Nous n'allons utiliser ni Entity Framework, ni base de données, ni système d'authentification. Ces éléments ne font pas partie du périmètre académique défini.

## **1.1. Architecture cible**

Les modèles du domaine sont utilisés transversalement. Les contrôleurs ne manipulent jamais directement les collections.

C'est le principe de délégation présenté aux pages 11, 12 et 20 de votre cahier des charges.

# **2. Plan directeur de réalisation**

Voici l'ordre dans lequel je recommande de construire le projet.

## **12 / 13 étapes**

Suivi de réalisation du projet

# **92 %**

01

Initialisation de la solution

Projets .NET, dossiers et références

02

Couche Model

7 classes métier et 2 énumérations

03

Interfaces Repository

5 contrats d'accès aux données

04

Implémentations Repository

5 repositories en mémoire et LINQ

05

Exceptions personnalisées

3 types d'exceptions métier

06

Interfaces Service

6 contrats de services, statistiques incluses

07

Implémentations Service

Règles de gestion et orchestration métier

08

Injection des dépendances

Configuration et composition des composants

09

DTO et mapping

Contrats d'entrée et de sortie HTTP

10

Contrôleurs ASP.NET Core

Exposition des fonctionnalités REST

11

Gestion globale des erreurs HTTP

Conversion des exceptions en réponses HTTP

12

Application Console

Contrôleurs, vues et menus

13

Tests et validation finale

Règles métier, endpoints et scénarios complets

Je place les exceptions personnalisées **avant les implémentations des services**, puisque ces derniers en auront besoin pour appliquer les règles métier. Cela évite de revenir modifier tous les services après leur développement.

# **3. Étape 1 — Organisation de la solution .NET**

Puisque vous disposez déjà d'un dépôt GitHub, il faudra organiser la solution à l'intérieur de ce dépôt.

Je recommande de séparer le projet en quatre projets .NET.

&#x20;**ImmoGest/**

&#x20;ImmoGest.sln

&#x20;**ImmoGest.Core/**

Models/

Enums/

Repositories/

Repositories/Implementations/

Services/

Services/Implementations/

Exceptions/

DependencyInjection/

&#x20;**ImmoGest.Api/**

Controllers/

DTOs/

Mappings/

Controllers/ApiControllerBase.cs

&#x20;Program.cs

&#x20;**ImmoGest.Console/**

Controllers/

Views/

&#x20;Program.cs

&#x20;**ImmoGest.Tests/**

Models/

Repositories/

Services/

Integration/

&#x20;README.md

&#x20;.gitignore

## **3.1. Responsabilités des projets**

| Projet           | Type de projet .NET  | Responsabilité                      |
| ---------------- | -------------------- | ----------------------------------- |
| ImmoGest.Core    | Class Library        | Toute la logique métier             |
| ImmoGest.Api     | ASP.NET Core Web API | Communication HTTP                  |
| ImmoGest.Console | Console Application  | Interaction avec l'agent immobilier |
| ImmoGest.Tests   | xUnit                | Validation automatisée              |

## **3.2. Références entre les projets**

`ImmoGest.Core` ne doit dépendre ni de la console ni de l'API.

**Critère de validation :** la solution entière compile avec `dotnet build`.

# **4. Étape 2 — Création de toutes les classes Model**

Cette étape porte exclusivement sur la programmation orientée objet.

À la fin, toutes les entités du système doivent pouvoir être instanciées et manipulées, indépendamment des repositories et des services.

Le diagramme de classes et les tableaux 8 et 9 du cahier des charges constituent la référence de cette étape.&#x20;

ImmoGest_2026-2027 (1).pdf



## **4.1. Inventaire des classes à créer**

Classes métier

# **7**

Énumérations

# **2**

Classes abstraites

# **1**

Classes dérivées

# **2**

## **4.2. Les énumérations**

**Fichier :&#x20;**`Enums/StatutBien.cs`

```
public enum StatutBien
{
    Disponible,
    Occupe
}
```

**Fichier :&#x20;**`Enums/StatutContrat.cs`

```
public enum StatutContrat
{
    Actif,
    Resilie,
    Termine
}
```

## **4.3. Classe abstraite BienImmobilier**

« abstract »

**BienImmobilier**

\+ Id : int\
\+ Adresse : string\
\+ Description : string\
\+ Loyer : decimal\
\+ Statut : StatutBien\
\+ Proprietaire : Proprietaire

\+ EstDisponible() : bool\
\+ MarquerOccupe() : void\
\+ MarquerDisponible() : void\
\+ ModifierInformations(...) : void

**Fichier :&#x20;**`Models/BienImmobilier.cs`

Déclaration :

```
public abstract class BienImmobilier
```

Propriétés :

```
public int Id { get; }
public string Adresse { get; private set; }
public string Description { get; private set; }
public decimal Loyer { get; private set; }
public StatutBien Statut { get; private set; }
public Proprietaire Proprietaire { get; }
```

Signature du constructeur :

```
protected BienImmobilier(
    int id,
    string adresse,
    string description,
    decimal loyer,
    Proprietaire proprietaire
)
```

Signatures des méthodes :

```
public bool EstDisponible();

public void MarquerOccupe();

public void MarquerDisponible();

public void ModifierInformations(
    string adresse,
    string description,
    decimal loyer
);
```

| Méthode              | Responsabilité                                |
| -------------------- | --------------------------------------------- |
| Constructeur         | Initialiser le bien avec le statut Disponible |
| EstDisponible        | Vérifier le statut                            |
| MarquerOccupe        | Changer le statut en Occupe                   |
| MarquerDisponible    | Changer le statut en Disponible               |
| ModifierInformations | Modifier les informations générales           |

Les signatures sans corps présentées dans les classes concrètes sont des spécifications à implémenter, et non du code C# directement compilable.

## **4.4. Classe Maison**

**Fichier :&#x20;**`Models/Maison.cs`

```
public class Maison : BienImmobilier
```

Propriétés spécifiques :

```
public int NombreEtages { get; private set; }
public bool AvecJardin { get; private set; }
```

Constructeur :

```
public Maison(
    int id,
    string adresse,
    string description,
    decimal loyer,
    Proprietaire proprietaire,
    int nombreEtages,
    bool avecJardin
)
```

Méthode spécifique :

```
public void ModifierCaracteristiques(
    int nombreEtages,
    bool avecJardin
);
```

Le constructeur devra appeler le constructeur parent avec `base(...)`.

## **4.5. Classe Appartement**

**Fichier :&#x20;**`Models/Appartement.cs`

```
public class Appartement : BienImmobilier
```

Propriétés spécifiques :

```
public int Etage { get; private set; }
public bool AvecAscenseur { get; private set; }
```

Constructeur :

```
public Appartement(
    int id,
    string adresse,
    string description,
    decimal loyer,
    Proprietaire proprietaire,
    int etage,
    bool avecAscenseur
)
```

Méthode :

```
public void ModifierCaracteristiques(
    int etage,
    bool avecAscenseur
);
```

## **4.6. Classe Proprietaire**

**Fichier :&#x20;**`Models/Proprietaire.cs`

```
public class Proprietaire
```

Propriétés :

```
public int Id { get; }
public string Nom { get; private set; }
public string Prenom { get; private set; }
public string Telephone { get; private set; }
public string Email { get; private set; }
```

Constructeur :

```
public Proprietaire(
    int id,
    string nom,
    string prenom,
    string telephone,
    string email
)
```

Méthode :

```
public void ModifierCoordonnees(
    string nom,
    string prenom,
    string telephone,
    string email
);
```

## **4.7. Classe Locataire**

**Fichier :&#x20;**`Models/Locataire.cs`

```
public class Locataire
```

Propriétés :

```
public int Id { get; }
public string Nom { get; private set; }
public string Prenom { get; private set; }
public string Telephone { get; private set; }
public string Email { get; private set; }
```

Constructeur :

```
public Locataire(
    int id,
    string nom,
    string prenom,
    string telephone,
    string email
)
```

Méthode :

```
public void ModifierCoordonnees(
    string nom,
    string prenom,
    string telephone,
    string email
);
```

Même si les classes `Locataire` et `Proprietaire` partagent des attributs, nous allons conserver le diagramme UML initial sans introduire une nouvelle classe abstraite `Personne`.

## **4.8. Classe ContratLocation**

**Fichier :&#x20;**`Models/ContratLocation.cs`

```
public class ContratLocation
```

Propriétés :

```
public int Id { get; }
public BienImmobilier Bien { get; }
public Locataire Locataire { get; }
public DateTime DateDebut { get; }
public DateTime DateFin { get; }
public decimal Loyer { get; }
public StatutContrat Statut { get; private set; }
```

Constructeur :

```
public ContratLocation(
    int id,
    BienImmobilier bien,
    Locataire locataire,
    DateTime dateDebut,
    DateTime dateFin,
    decimal loyer
)
```

Méthodes :

```
public bool EstActif();

public void Resilier();

public void Terminer();
```

| Méthode      | Responsabilité                |
| ------------ | ----------------------------- |
| Constructeur | Initialiser un contrat Actif  |
| EstActif     | Vérifier le statut du contrat |
| Resilier     | Passer au statut Resilie      |
| Terminer     | Passer au statut Termine      |

La libération du bien ne sera pas réalisée directement dans cette classe. Elle relève du `ContratServiceImpl`.

## **4.9. Classe Paiement**

**Fichier :&#x20;**`Models/Paiement.cs`

```
public class Paiement
```

Propriétés :

```
public int Id { get; }
public ContratLocation Contrat { get; }
public decimal Montant { get; }
public DateTime DatePaiement { get; }
```

Constructeur :

```
public Paiement(
    int id,
    ContratLocation contrat,
    decimal montant,
    DateTime datePaiement
)
```

Méthode :

```
public bool EstMontantValide();
```

## **4.10. Vue globale des relations entre les objets**

Les liens entre les entités du Model sont des références directes aux objets : un `BienImmobilier` contient son `Proprietaire`, un `ContratLocation` contient son `BienImmobilier` et son `Locataire`, et un `Paiement` contient son `ContratLocation`. Les propriétés `BienId`, `LocataireId`, `ProprietaireId` et `ContratId` ne sont donc pas utilisées dans les entités métier. Les identifiants restent présents dans les DTO HTTP et dans les paramètres de recherche des repositories et services, où ils servent à retrouver les objets concernés. Le service résout ces identifiants avant de construire les entités.


## **4.11. Validation de l'étape Model**

Créer StatutBien.cs

Créer StatutContrat.cs

Créer BienImmobilier.cs

Créer Maison.cs

Créer Appartement.cs

Créer Proprietaire.cs

Créer Locataire.cs

Créer ContratLocation.cs

Créer Paiement.cs

Tester les constructeurs et les changements de statut

Vérifier la compilation

0/11 tâches terminées

**Commit Git suggéré :**

```
git commit -m "feat: implement domain models and enums"
```

# **5. Étape 3 — Création de toutes les interfaces Repository**

Le repository représente le contrat d'accès aux données.

À cette étape, il ne faut créer aucune collection et aucune implémentation. On définit uniquement les opérations disponibles.

Je recommande cinq interfaces distinctes, conformément au cahier des charges, plutôt qu'un repository générique qui introduirait une abstraction supplémentaire inutile pour ce projet.

## **5.1. IBienRepository**

**Fichier :&#x20;**`Repositories/IBienRepository.cs`

```
public interface IBienRepository
{
    int GenererId();

    void Ajouter(BienImmobilier bien);

    BienImmobilier? TrouverParId(int id);

    List<BienImmobilier> TrouverTous();

    List<BienImmobilier> Rechercher(
        string? type = null,
        string? adresse = null,
        StatutBien? statut = null
    );

    List<BienImmobilier>
        TrouverParProprietaire(int proprietaireId);

    bool Existe(int id);

    void Modifier(BienImmobilier bien);

    void Supprimer(int id);

    void MarquerOccupe(int id);

    void MarquerDisponible(int id);
}
```

## **5.2. IProprietaireRepository**

**Fichier :&#x20;**`Repositories/IProprietaireRepository.cs`

```
public interface IProprietaireRepository
{
    int GenererId();

    void Ajouter(Proprietaire proprietaire);

    Proprietaire? TrouverParId(int id);

    List<Proprietaire> TrouverTous();

    List<Proprietaire> RechercherParNom(
        string nom
    );

    bool Existe(int id);

    void Modifier(Proprietaire proprietaire);

    void Supprimer(int id);
}
```

## **5.3. ILocataireRepository**

**Fichier :&#x20;**`Repositories/ILocataireRepository.cs`

```
public interface ILocataireRepository
{
    int GenererId();

    void Ajouter(Locataire locataire);

    Locataire? TrouverParId(int id);

    List<Locataire> TrouverTous();

    List<Locataire> RechercherParNom(
        string nom
    );

    bool Existe(int id);

    void Modifier(Locataire locataire);

    void Supprimer(int id);
}
```

## **5.4. IContratRepository**

**Fichier :&#x20;**`Repositories/IContratRepository.cs`

```
public interface IContratRepository
{
    int GenererId();

    void Ajouter(ContratLocation contrat);

    ContratLocation? TrouverParId(int id);

    List<ContratLocation> TrouverTous();

    List<ContratLocation> TrouverParBien(
        int bienId
    );

    List<ContratLocation> TrouverParLocataire(
        int locataireId
    );

    bool Existe(int id);

    bool ExisteContratActifPourBien(int bienId);

    void Modifier(ContratLocation contrat);
}
```

Aucune méthode `Supprimer()` : les contrats historiques doivent être conservés.

## **5.5. IPaiementRepository**

**Fichier :&#x20;**`Repositories/IPaiementRepository.cs`

```
public interface IPaiementRepository
{
    int GenererId();

    void Ajouter(Paiement paiement);

    Paiement? TrouverParId(int id);

    List<Paiement> TrouverTous();

    List<Paiement> TrouverParContrat(
        int contratId
    );

    bool Existe(int id);
}
```

Aucune modification ni suppression de paiement n'est prévue par le cahier des charges.

## **5.6. Conventions communes aux repositories**

| Convention                                 | Justification                                                            |
| ------------------------------------------ | ------------------------------------------------------------------------ |
| `TrouverParId()` retourne un type nullable | L'élément peut ne pas exister                                            |
| `Existe()` retourne un booléen             | Vérification simple d'existence                                          |
| `List<T>`                         | Type de collection simple utilisé par les repositories |
| `GenererId()`                              | Produire des identifiants automatiquement                                |
| Méthodes synchrones                        | Le stockage en mémoire ne nécessite pas d'opérations d'E/S asynchrones   |
| Pas de dépendance entre repositories       | La coordination appartient aux services                                  |

Pour ce projet pédagogique, les repositories retournent directement des `List<T>`. Le code reste simple à comprendre; les appelants peuvent aussi modifier les listes reçues.

# **6. Étape 4 — Implémentation de tous les repositories**

Maintenant que les cinq contrats sont définis, nous pouvons implémenter les classes concrètes.

Chaque repository doit posséder sa propre collection privée et un compteur d'identifiants.

## **6.1. BienRepositoryImpl**

**Fichier :&#x20;**`Repositories/Implementations/BienRepositoryImpl.cs`

```
public class BienRepositoryImpl : IBienRepository
```

Attributs privés :

```
private List<BienImmobilier> _biens;
private int _dernierId;
```

Constructeur et signatures :

```
public BienRepositoryImpl();

public int GenererId();

public void Ajouter(BienImmobilier bien);

public BienImmobilier? TrouverParId(int id);

public List<BienImmobilier> TrouverTous();

public List<BienImmobilier> Rechercher(
    string? type = null,
    string? adresse = null,
    StatutBien? statut = null
);

public List<BienImmobilier>
    TrouverParProprietaire(int proprietaireId);

public bool Existe(int id);

public void Modifier(BienImmobilier bien);

public void Supprimer(int id);

public void MarquerOccupe(int id);

public void MarquerDisponible(int id);
```

### **Comportement attendu**

| Méthode                | Technique d'implémentation                   |
| ---------------------- | -------------------------------------------- |
| GenererId              | Incrémenter le compteur                      |
| Ajouter                | `List.Add()`                                 |
| TrouverParId           | `FirstOrDefault()`                           |
| TrouverTous            | Retourner la liste interne |
| Rechercher             | Parcourir les biens et garder ceux qui correspondent aux critères |
| TrouverParProprietaire | Parcourir les biens et comparer le propriétaire |
| Existe                 | `Any()`                                      |
| Modifier               | Parcourir la liste et remplacer le bien trouvé |
| Supprimer              | Parcourir la liste à l’envers et retirer le bien trouvé |
| MarquerOccupe          | Rechercher puis appeler la méthode du modèle |
| MarquerDisponible      | Rechercher puis appeler la méthode du modèle |

## **6.2. ProprietaireRepositoryImpl**

**Fichier :&#x20;**`Repositories/Implementations/ProprietaireRepositoryImpl.cs`

```
public class ProprietaireRepositoryImpl
    : IProprietaireRepository
```

Attributs :

```
private List<Proprietaire> _proprietaires;
private int _dernierId;
```

Constructeur et signatures :

```
public ProprietaireRepositoryImpl();

public int GenererId();

public void Ajouter(Proprietaire proprietaire);

public Proprietaire? TrouverParId(int id);

public List<Proprietaire> TrouverTous();

public List<Proprietaire> RechercherParNom(
    string nom
);

public bool Existe(int id);

public void Modifier(Proprietaire proprietaire);

public void Supprimer(int id);
```

## **6.3. LocataireRepositoryImpl**

**Fichier :&#x20;**`Repositories/Implementations/LocataireRepositoryImpl.cs`

```
public class LocataireRepositoryImpl
    : ILocataireRepository
```

Attributs :

```
private List<Locataire> _locataires;
private int _dernierId;
```

Constructeur et signatures :

```
public LocataireRepositoryImpl();

public int GenererId();

public void Ajouter(Locataire locataire);

public Locataire? TrouverParId(int id);

public List<Locataire> TrouverTous();

public List<Locataire> RechercherParNom(
    string nom
);

public bool Existe(int id);

public void Modifier(Locataire locataire);

public void Supprimer(int id);
```

## **6.4. ContratRepositoryImpl**

**Fichier :&#x20;**`Repositories/Implementations/ContratRepositoryImpl.cs`

```
public class ContratRepositoryImpl
    : IContratRepository
```

Attributs :

```
private List<ContratLocation> _contrats;
private int _dernierId;
```

Constructeur et signatures :

```
public ContratRepositoryImpl();

public int GenererId();

public void Ajouter(ContratLocation contrat);

public ContratLocation? TrouverParId(int id);

public List<ContratLocation> TrouverTous();

public List<ContratLocation> TrouverParBien(
    int bienId
);

public List<ContratLocation>
    TrouverParLocataire(int locataireId);

public bool Existe(int id);

public bool ExisteContratActifPourBien(int bienId);

public void Modifier(ContratLocation contrat);
```

La méthode `ExisteContratActifPourBien()` sera particulièrement importante pour empêcher qu'un bien possède simultanément plusieurs contrats actifs.

## **6.5. PaiementRepositoryImpl**

**Fichier :&#x20;**`Repositories/Implementations/PaiementRepositoryImpl.cs`

```
public class PaiementRepositoryImpl
    : IPaiementRepository
```

Attributs :

```
private List<Paiement> _paiements;
private int _dernierId;
```

Constructeur et signatures :

```
public PaiementRepositoryImpl();

public int GenererId();

public void Ajouter(Paiement paiement);

public Paiement? TrouverParId(int id);

public List<Paiement> TrouverTous();

public List<Paiement> TrouverParContrat(
    int contratId
);

public bool Existe(int id);
```

## **6.6. Expressions lambda à utiliser**

Votre cahier des charges exige au minimum quatre expressions lambda. Nous allons les intégrer naturellement aux repositories et aux services.

| Opérateur LINQ     | Utilisation                   |
| ------------------ | ----------------------------- |
| `FirstOrDefault()` | Rechercher par identifiant    |
| `Where()`          | Filtrer une collection        |
| `Any()`            | Vérifier l'existence          |
| `Count()`          | Calculer les statistiques     |
| `Sum()`            | Calculer les montants payés   |
| `FindIndex()`      | Localiser un objet à modifier |

Exemples de traitements attendus :

```
_biens.FirstOrDefault(b => b.Id == id);
```

```
_biens.Where(b => b.Statut == StatutBien.Disponible);
```

```
_contrats.Any(c =>
    c.Bien.Id == bienId &&
    c.Statut == StatutContrat.Actif
);
```

## **6.7. Validation de la couche Repository**

Les cinq interfaces Repository sont créées

Les cinq implémentations sont créées

Les identifiants sont générés par un compteur dans chaque repository

Les recherches par identifiant fonctionnent

Les filtres fonctionnent

Les modifications et suppressions autorisées fonctionnent

Les méthodes retournent des listes (`List<T>`) conformément au choix pédagogique

Les repositories ne contiennent aucune règle métier inter-entités

**Commit Git :**

```
git commit -m "feat: implement in-memory repositories"
```

# **7. Étape 5 — Création des exceptions personnalisées**

Le cahier des charges prévoit trois exceptions personnalisées.&#x20;

ImmoGest_2026-2027 (1).pdf



## **7.1. NotFoundException**

```
public class NotFoundException : Exception
{
    public NotFoundException(string message)
        : base(message)
    {
    }
}
```

## **7.2. ValidationException**

```
public class ValidationException : Exception
{
    public ValidationException(string message)
        : base(message)
    {
    }
}
```

## **7.3. BusinessRuleException**

```
public class BusinessRuleException : Exception
{
    public BusinessRuleException(string message)
        : base(message)
    {
    }
}
```

## **7.4. Cas d'utilisation des exceptions**

| Situation                | Exception             | HTTP |
| ------------------------ | --------------------- | ---- |
| Bien introuvable         | NotFoundException     | 404  |
| Propriétaire introuvable | NotFoundException     | 404  |
| Contrat inexistant       | NotFoundException     | 404  |
| Loyer négatif ou nul     | ValidationException   | 400  |
| Dates invalides          | ValidationException   | 400  |
| Bien déjà occupé         | BusinessRuleException | 400  |
| Contrat non actif        | BusinessRuleException | 400  |
| Suppression interdite    | BusinessRuleException | 400  |
| Erreur inattendue        | Exception             | 500  |

Nous conservons les codes HTTP du cahier des charges, même si certaines violations métier pourraient être représentées par un code 409 dans une API professionnelle.

# **8. Étape 6 — Création des interfaces Service**

Contrairement aux repositories, les services représentent les fonctionnalités métier offertes par l'application.

Par exemple :

- Un repository possède une méthode `Ajouter()`.
- Un service possède une méthode `CreerContrat()`, qui implique plusieurs vérifications, plusieurs repositories et plusieurs opérations.

## **8.1. IBienService**

```
public interface IBienService
{
    Maison AjouterMaison(
        string adresse,
        string description,
        decimal loyer,
        int proprietaireId,
        int nombreEtages,
        bool avecJardin
    );

    Appartement AjouterAppartement(
        string adresse,
        string description,
        decimal loyer,
        int proprietaireId,
        int etage,
        bool avecAscenseur
    );

    BienImmobilier ConsulterBien(int id);

    List<BienImmobilier> ListerBiens();

    List<BienImmobilier> RechercherBiens(
        string? type = null,
        string? adresse = null,
        StatutBien? statut = null
    );

    Maison ModifierMaison(
        int id,
        string adresse,
        string description,
        decimal loyer,
        int nombreEtages,
        bool avecJardin
    );

    Appartement ModifierAppartement(
        int id,
        string adresse,
        string description,
        decimal loyer,
        int etage,
        bool avecAscenseur
    );

    void SupprimerBien(int id);

    bool EstDisponible(int id);
}
```

**Décision de conception :** la création et la modification d'une maison sont séparées de celles d'un appartement. Cela permet de manipuler correctement les caractéristiques propres aux deux classes dérivées, tout en conservant une route HTTP commune.

## **8.2. IProprietaireService**

```
public interface IProprietaireService
{
    Proprietaire AjouterProprietaire(
        string nom,
        string prenom,
        string telephone,
        string email
    );

    Proprietaire ConsulterProprietaire(int id);

    List<Proprietaire> ListerProprietaires();

    List<Proprietaire> RechercherProprietaires(
        string nom
    );

    Proprietaire ModifierProprietaire(
        int id,
        string nom,
        string prenom,
        string telephone,
        string email
    );

    void SupprimerProprietaire(int id);

    List<BienImmobilier> ConsulterBiens(
        int proprietaireId
    );
}
```

## **8.3. ILocataireService**

```
public interface ILocataireService
{
    Locataire AjouterLocataire(
        string nom,
        string prenom,
        string telephone,
        string email
    );

    Locataire ConsulterLocataire(int id);

    List<Locataire> ListerLocataires();

    List<Locataire> RechercherLocataires(
        string nom
    );

    Locataire ModifierLocataire(
        int id,
        string nom,
        string prenom,
        string telephone,
        string email
    );

    void SupprimerLocataire(int id);

    List<ContratLocation> ConsulterContrats(
        int locataireId
    );
}
```

## **8.4. IContratService**

```
public interface IContratService
{
    ContratLocation CreerContrat(
        int bienId,
        int locataireId,
        DateTime dateDebut,
        DateTime dateFin,
        decimal loyer
    );

    ContratLocation ConsulterContrat(int id);

    List<ContratLocation> ListerContrats();

    ContratLocation ResilierContrat(int id);

    ContratLocation CloturerContrat(int id);
}
```

## **8.5. IPaiementService**

```
public interface IPaiementService
{
    Paiement EnregistrerPaiement(
        int contratId,
        decimal montant,
        DateTime datePaiement
    );

    Paiement ConsulterPaiement(int id);

    List<Paiement> ListerPaiements();

    List<Paiement> ConsulterPaiementsContrat(
        int contratId
    );

    decimal CalculerTotalContrat(int contratId);

    decimal CalculerTotalPaiements();
}
```

## **8.6. IStatistiqueService**

Le cahier des charges définit les statistiques, mais ne précise pas l'interface chargée de les fournir. Nous allons donc introduire un service dédié.

Il faut d'abord créer un objet de résultat dans `Models/Statistiques.cs`.

```
public class Statistiques
{
    public int NombreTotalBiens { get; private set; }
    public int NombreBiensDisponibles { get; private set; }
    public int NombreBiensOccupes { get; private set; }
    public int NombreProprietaires { get; private set; }
    public int NombreLocataires { get; private set; }
    public decimal MontantTotalPaiements { get; private set; }

    public Statistiques(int nombreTotalBiens, int nombreBiensDisponibles,
        int nombreBiensOccupes, int nombreProprietaires,
        int nombreLocataires, decimal montantTotalPaiements)
    {
        NombreTotalBiens = nombreTotalBiens;
        NombreBiensDisponibles = nombreBiensDisponibles;
        NombreBiensOccupes = nombreBiensOccupes;
        NombreProprietaires = nombreProprietaires;
        NombreLocataires = nombreLocataires;
        MontantTotalPaiements = montantTotalPaiements;
    }
}
```

Interface :

```
public interface IStatistiqueService
{
    Statistiques ConsulterStatistiques();
}
```

La classe `Statistiques` regroupe le résultat des calculs dans des propriétés simples.

# **9. Étape 7 — Implémentation des services métier**

C'est la couche la plus importante du projet. Elle centralise toutes les règles de gestion RG01 à RG13.

## **9.1. Matrice des dépendances**

Le tableau suivant indique les repositories que chaque service devra recevoir par son constructeur.

| **Service**         | Bien | Prop. | Loc. | Contrat | Paie. |
| ------------------- | ---- | ----- | ---- | ------- | ----- |
| BienService         |      |       | —    |         | —     |
| ProprietaireService |      |       | —    | —       | —     |
| LocataireService    | —    | —     |      |         | —     |
| ContratService      |      | —     |      |         | —     |
| PaiementService     | —    | —     | —    |         |       |
| StatistiqueService  | X    | X     | X    | —       | X     |

Un service ne doit jamais instancier lui-même ses repositories avec `new`. Il doit les recevoir par injection de dépendances.

## **9.2. BienServiceImpl**

```
public class BienServiceImpl : IBienService
```

Attributs :

```
private IBienRepository _bienRepository;

private IProprietaireRepository
    _proprietaireRepository;

private IContratRepository _contratRepository;
```

Constructeur :

```
public BienServiceImpl(
    IBienRepository bienRepository,
    IProprietaireRepository proprietaireRepository,
    IContratRepository contratRepository
)
```

Signatures publiques :

```
public Maison AjouterMaison(
    string adresse, string description,
    decimal loyer, int proprietaireId,
    int nombreEtages, bool avecJardin
);

public Appartement AjouterAppartement(
    string adresse, string description,
    decimal loyer, int proprietaireId,
    int etage, bool avecAscenseur
);

public BienImmobilier ConsulterBien(int id);

public List<BienImmobilier> ListerBiens();

public List<BienImmobilier> RechercherBiens(
    string? type = null,
    string? adresse = null,
    StatutBien? statut = null
);

public Maison ModifierMaison(
    int id, string adresse, string description,
    decimal loyer, int nombreEtages, bool avecJardin
);

public Appartement ModifierAppartement(
    int id, string adresse, string description,
    decimal loyer, int etage, bool avecAscenseur
);

public void SupprimerBien(int id);

public bool EstDisponible(int id);
```

Méthodes privées :

```
private void ValiderInformationsBien(
    string adresse,
    decimal loyer
);

private void VerifierProprietaire(int proprietaireId);

private void VerifierSuppressionAutorisee(int bienId);
```

### **Algorithmes métier à respecter**

**AjouterMaison() / AjouterAppartement()**

1. Vérifier les données générales et spécifiques.
2. Vérifier l'existence du propriétaire.
3. Générer un identifiant unique.
4. Instancier la classe Maison ou Appartement.
5. Enregistrer l'objet dans le repository.
6. Retourner le bien créé.

**SupprimerBien()**

1. Vérifier l'existence du bien.
2. Vérifier qu'il ne possède aucun contrat actif.
3. Vérifier qu'il ne possède aucun contrat historique.
4. Lever une exception si une référence existe.
5. Supprimer le bien dans le cas contraire.

| Règle | Application                             |
| ----- | --------------------------------------- |
| RG01  | Génération d'identifiant                |
| RG02  | Existence du propriétaire               |
| RG06  | Loyer strictement positif               |
| RG10  | Protection des biens sous contrat actif |
| RG13  | Conservation des références historiques |

Les méthodes de modification doivent également vérifier que le bien correspond au type demandé, puis modifier ses informations générales et ses caractéristiques spécifiques sans changer son identifiant, son propriétaire ou son statut.

## **9.3. ProprietaireServiceImpl**

```
public class ProprietaireServiceImpl
    : IProprietaireService
```

Attributs :

```
private IProprietaireRepository
    _proprietaireRepository;

private IBienRepository _bienRepository;
```

Constructeur :

```
public ProprietaireServiceImpl(
    IProprietaireRepository proprietaireRepository,
    IBienRepository bienRepository
)
```

Signatures publiques :

```
public Proprietaire AjouterProprietaire(
    string nom, string prenom,
    string telephone, string email
);

public Proprietaire ConsulterProprietaire(int id);

public List<Proprietaire> ListerProprietaires();

public List<Proprietaire> RechercherProprietaires(
    string nom
);

public Proprietaire ModifierProprietaire(
    int id, string nom, string prenom,
    string telephone, string email
);

public void SupprimerProprietaire(int id);

public List<BienImmobilier> ConsulterBiens(
    int proprietaireId
);
```

Méthodes privées :

```
private void ValiderCoordonnees(
    string nom,
    string prenom,
    string telephone,
    string email
);

private void VerifierSuppressionAutorisee(int id);
```

| Méthode                 | Responsabilité métier                            |
| ----------------------- | ------------------------------------------------ |
| AjouterProprietaire     | Valider, générer l'identifiant et enregistrer    |
| ConsulterProprietaire   | Rechercher ou lever NotFoundException            |
| ListerProprietaires     | Retourner tous les propriétaires                 |
| RechercherProprietaires | Rechercher par nom                               |
| ModifierProprietaire    | Vérifier l'existence, valider et modifier        |
| SupprimerProprietaire   | Refuser si un bien le référence                  |
| ConsulterBiens          | Vérifier le propriétaire et rechercher ses biens |

## **9.4. LocataireServiceImpl**

```
public class LocataireServiceImpl : ILocataireService
```

Attributs :

```
private ILocataireRepository _locataireRepository;

private IContratRepository _contratRepository;
```

Constructeur :

```
public LocataireServiceImpl(
    ILocataireRepository locataireRepository,
    IContratRepository contratRepository
)
```

Signatures publiques :

```
public Locataire AjouterLocataire(
    string nom, string prenom,
    string telephone, string email
);

public Locataire ConsulterLocataire(int id);

public List<Locataire> ListerLocataires();

public List<Locataire> RechercherLocataires(
    string nom
);

public Locataire ModifierLocataire(
    int id, string nom, string prenom,
    string telephone, string email
);

public void SupprimerLocataire(int id);

public List<ContratLocation> ConsulterContrats(
    int locataireId
);
```

Méthodes privées :

```
private void ValiderCoordonnees(
    string nom,
    string prenom,
    string telephone,
    string email
);

private void VerifierSuppressionAutorisee(int id);
```

Le locataire ne peut pas être supprimé lorsqu'il possède au moins un contrat, même lorsque tous ses contrats sont terminés.

## **9.5. ContratServiceImpl**

Composant métier critique

```
public class ContratServiceImpl : IContratService
```

Attributs :

```
private IContratRepository _contratRepository;

private IBienRepository _bienRepository;

private ILocataireRepository _locataireRepository;
```

Constructeur :

```
public ContratServiceImpl(
    IContratRepository contratRepository,
    IBienRepository bienRepository,
    ILocataireRepository locataireRepository
)
```

Signatures publiques :

```
public ContratLocation CreerContrat(
    int bienId,
    int locataireId,
    DateTime dateDebut,
    DateTime dateFin,
    decimal loyer
);

public ContratLocation ConsulterContrat(int id);

public List<ContratLocation> ListerContrats();

public ContratLocation ResilierContrat(int id);

public ContratLocation CloturerContrat(int id);
```

Méthodes privées :

```
private void ValiderDates(
    DateTime dateDebut,
    DateTime dateFin
);

private void ValiderLoyer(decimal loyer);

private BienImmobilier VerifierDisponibiliteBien(
    int bienId
);

private void VerifierLocataire(int locataireId);

private void VerifierContratActif(
    ContratLocation contrat
);

private void LibererBien(int bienId);
```

### **Algorithme de création d'un contrat**

Il s'agit de la traduction technique du diagramme de séquence de votre cahier des charges, page 21.

### **Algorithme de résiliation**

La méthode `ResilierContrat()` doit :

1. Rechercher le contrat.
2. Vérifier qu'il est actif.
3. Récupérer le bien associé.
4. Appeler `contrat.Resilier()`.
5. Enregistrer la modification du contrat.
6. Libérer le bien.
7. Retourner le contrat résilié.

La méthode `CloturerContrat()` suit le même principe, mais appelle `contrat.Terminer()`.

Cycle de vie du contratDans les deux transitions, le bien associé redevient disponible. Aucune réactivation n'est prévue.

## **9.6. PaiementServiceImpl**

```
public class PaiementServiceImpl : IPaiementService
```

Attributs :

```
private IPaiementRepository _paiementRepository;

private IContratRepository _contratRepository;
```

Constructeur :

```
public PaiementServiceImpl(
    IPaiementRepository paiementRepository,
    IContratRepository contratRepository
)
```

Signatures publiques :

```
public Paiement EnregistrerPaiement(
    int contratId,
    decimal montant,
    DateTime datePaiement
);

public Paiement ConsulterPaiement(int id);

public List<Paiement> ListerPaiements();

public List<Paiement> ConsulterPaiementsContrat(
    int contratId
);

public decimal CalculerTotalContrat(int contratId);

public decimal CalculerTotalPaiements();
```

Méthodes privées :

```
private ContratLocation VerifierContrat(int contratId);

private void VerifierContratActif(ContratLocation contrat);

private void ValiderMontant(decimal montant);
```

### **Algorithme d'enregistrement d'un paiement**

1. Rechercher le contrat dans IContratRepository.
2. Lever NotFoundException si le contrat n'existe pas.
3. Vérifier que le montant est strictement positif.
4. Vérifier que le contrat est actif.
5. Générer l'identifiant du paiement.
6. Instancier l'objet Paiement.
7. Enregistrer puis retourner le paiement.

La méthode `CalculerTotalContrat()` utilisera `TrouverParContrat()` et l'opérateur LINQ `Sum()`.

Il n'est pas demandé de gérer les échéances mensuelles, les pénalités, les impayés ou les transactions bancaires. Il ne faut donc pas introduire ces fonctionnalités.

## **9.7. StatistiqueServiceImpl**

```
public class StatistiqueServiceImpl : IStatistiqueService
```

Attributs :

```
private IBienRepository _bienRepository;

private IProprietaireRepository
    _proprietaireRepository;

private ILocataireRepository _locataireRepository;

private IPaiementRepository _paiementRepository;
```

Constructeur :

```
public StatistiqueServiceImpl(
    IBienRepository bienRepository,
    IProprietaireRepository proprietaireRepository,
    ILocataireRepository locataireRepository,
    IPaiementRepository paiementRepository
)
```

Méthode publique :

```
public Statistiques ConsulterStatistiques();
```

Méthodes privées :

```
private int CompterBiens();

private int CompterBiensDisponibles();

private int CompterBiensOccupes();

private int CompterProprietaires();

private int CompterLocataires();

private decimal CalculerTotalPaiements();
```

Exemple du résultat attendu :

Illustration — statistiques ImmoGest

Biens immobiliers

# **12**

Propriétaires

# **5**

Locataires

# **7**

Total des paiements

# **850 000 FCFA**

&#x20;Disponibles&#x20;

**5**



&#x20;Occupés&#x20;

**7**



# **10. Étape 8 — Injection des dépendances**

Maintenant que toutes les interfaces et leurs implémentations sont terminées, il faut les relier.

**Fichier :&#x20;**`DependencyInjection/ServiceCollectionExtensions.cs`

Classe :

```
public static class ServiceCollectionExtensions
```

Signature :

```
public static IServiceCollection AddImmoGest(
    this IServiceCollection services
);
```

Configuration à réaliser dans cette méthode :

```
services.AddSingleton<
    IBienRepository, BienRepositoryImpl>();

services.AddSingleton<
    IProprietaireRepository, ProprietaireRepositoryImpl>();

services.AddSingleton<
    ILocataireRepository, LocataireRepositoryImpl>();

services.AddSingleton<
    IContratRepository, ContratRepositoryImpl>();

services.AddSingleton<
    IPaiementRepository, PaiementRepositoryImpl>();

services.AddScoped<
    IBienService, BienServiceImpl>();

services.AddScoped<
    IProprietaireService, ProprietaireServiceImpl>();

services.AddScoped<
    ILocataireService, LocataireServiceImpl>();

services.AddScoped<
    IContratService, ContratServiceImpl>();

services.AddScoped<
    IPaiementService, PaiementServiceImpl>();

services.AddScoped<
    IStatistiqueService, StatistiqueServiceImpl>();
```

## **Pourquoi Singleton pour les repositories ?**

**Scoped Repository**

Les données sont perdues entre les requêtes.

**Singleton Repository**

Les données persistent pendant l'exécution.

Deux précautions importantes :

- Pour le périmètre académique retenu, les collections et les identifiants sont gérés simplement, sans verrou. La protection contre les accès concurrents pourra être ajoutée si le besoin est étudié ultérieurement.
- Si l'API et la console sont lancées dans deux processus différents, elles partagent le code métier, mais **pas les données en mémoire**. Pour partager réellement les données, la console devra consommer l'API HTTP, ou les deux points d'entrée devront fonctionner dans un même processus.

# **11. Étape 9 — Création des DTO**

Les DTO (Data Transfer Objects) servent à représenter les données reçues et retournées par l'API.

Les DTO peuvent transporter des identifiants (`BienId`, `LocataireId`, `ProprietaireId`, `ContratId`) pour désigner une ressource dans une requête ou une réponse HTTP. Le service retrouve les objets correspondants et transmet les références directes aux entités du Model. Ces identifiants de transport ne sont pas des propriétés de liaison dans les entités métier. Les DTO évitent aussi qu'un client HTTP puisse choisir lui-même l'identifiant ou le statut d'un bien lors de sa création.

## **11.1. DTO des biens**

```
public record CreerBienDto(
    string Type,
    string Adresse,
    string Description,
    decimal Loyer,
    int ProprietaireId,
    int? NombreEtages,
    bool? AvecJardin,
    int? Etage,
    bool? AvecAscenseur
);
```

```
public record ModifierBienDto(
    string Adresse,
    string Description,
    decimal Loyer,
    int? NombreEtages,
    bool? AvecJardin,
    int? Etage,
    bool? AvecAscenseur
);
```

```
public record BienResponseDto(
    int Id,
    string Type,
    string Adresse,
    string Description,
    decimal Loyer,
    StatutBien Statut,
    int ProprietaireId,
    int? NombreEtages,
    bool? AvecJardin,
    int? Etage,
    bool? AvecAscenseur
);
```

Le champ `Type` prendra les valeurs `Maison` ou `Appartement`.

## **11.2. DTO des propriétaires**

```
public record CreerProprietaireDto(
    string Nom,
    string Prenom,
    string Telephone,
    string Email
);

public record ModifierProprietaireDto(
    string Nom,
    string Prenom,
    string Telephone,
    string Email
);

public record ProprietaireResponseDto(
    int Id,
    string Nom,
    string Prenom,
    string Telephone,
    string Email
);
```

## **11.3. DTO des locataires**

```
public record CreerLocataireDto(
    string Nom,
    string Prenom,
    string Telephone,
    string Email
);

public record ModifierLocataireDto(
    string Nom,
    string Prenom,
    string Telephone,
    string Email
);

public record LocataireResponseDto(
    int Id,
    string Nom,
    string Prenom,
    string Telephone,
    string Email
);
```

## **11.4. DTO des contrats**

```
public record CreerContratDto(
    int BienId,
    int LocataireId,
    DateTime DateDebut,
    DateTime DateFin,
    decimal Loyer
);

public record ContratResponseDto(
    int Id,
    int BienId,
    int LocataireId,
    DateTime DateDebut,
    DateTime DateFin,
    decimal Loyer,
    StatutContrat Statut
);
```

## **11.5. DTO des paiements**

```
public record CreerPaiementDto(
    int ContratId,
    decimal Montant,
    DateTime DatePaiement
);

public record PaiementResponseDto(
    int Id,
    int ContratId,
    decimal Montant,
    DateTime DatePaiement
);

public record PaiementsContratResponseDto(
    int ContratId,
    List<PaiementResponseDto> Paiements,
    decimal Total
);
```

## **11.6. DTO des statistiques et erreurs**

```
public record StatistiquesResponseDto(
    int NombreTotalBiens,
    int NombreBiensDisponibles,
    int NombreBiensOccupes,
    int NombreProprietaires,
    int NombreLocataires,
    decimal MontantTotalPaiements
);

public record ErreurResponseDto(
    int Status,
    string Message
);
```

## **11.7. Classe de mapping**

**Fichier :&#x20;**`Mappings/DtoMapper.cs`

```
public static class DtoMapper
```

Signatures :

```
public static BienResponseDto ToDto(
    BienImmobilier bien
);

public static ProprietaireResponseDto ToDto(
    Proprietaire proprietaire
);

public static LocataireResponseDto ToDto(
    Locataire locataire
);

public static ContratResponseDto ToDto(
    ContratLocation contrat
);

public static PaiementResponseDto ToDto(
    Paiement paiement
);

public static StatistiquesResponseDto ToDto(
    Statistiques statistiques
);
```

Nous n'avons pas besoin d'AutoMapper pour un projet de cette taille. Un mapping manuel permettra également de pratiquer la surcharge de méthodes.

# **12. Étape 10 — Création des contrôleurs ASP.NET Core**

Les contrôleurs seront responsables de recevoir les requêtes, transmettre les données aux services, convertir les résultats en DTO et retourner les codes HTTP appropriés.

Le cahier des charges définit 28 cas d'utilisation et une table de routes REST couvrant les fonctionnalités du projet.&#x20;

ImmoGest_2026-2027 (1).pdf



## **12.1. BiensApiController**

```
[ApiController]
[Route("api/biens")]
public class BiensApiController : ControllerBase
```

Dépendance et constructeur :

```
private IBienService _bienService;

public BiensApiController(IBienService bienService)
```

Signatures des actions :

```
[HttpPost]
public ActionResult<BienResponseDto> Ajouter(
    CreerBienDto dto
);

[HttpGet]
public ActionResult<List<BienResponseDto>> Lister(
    [FromQuery] string? type = null,
    [FromQuery] string? adresse = null,
    [FromQuery] StatutBien? statut = null
);

[HttpGet("{id:int}")]
public ActionResult<BienResponseDto> Consulter(int id);

[HttpPut("{id:int}")]
public ActionResult<BienResponseDto> Modifier(
    int id,
    ModifierBienDto dto
);

[HttpDelete("{id:int}")]
public IActionResult Supprimer(int id);
```

La méthode `Ajouter()` sélectionnera le service de création approprié selon le type reçu. La méthode `Modifier()` déterminera le type du bien existant pour appeler la méthode de modification appropriée.

Les règles métier resteront dans les services.

## **12.2. ProprietairesApiController**

```
[ApiController]
[Route("api/proprietaires")]
public class ProprietairesApiController : ControllerBase
```

Constructeur :

```
public ProprietairesApiController(
    IProprietaireService proprietaireService
)
```

Actions :

```
[HttpPost]
public ActionResult<ProprietaireResponseDto> Ajouter(
    CreerProprietaireDto dto
);

[HttpGet]
public ActionResult<List<ProprietaireResponseDto>>
    Lister([FromQuery] string? nom = null);

[HttpGet("{id:int}")]
public ActionResult<ProprietaireResponseDto> Consulter(
    int id
);

[HttpPut("{id:int}")]
public ActionResult<ProprietaireResponseDto> Modifier(
    int id,
    ModifierProprietaireDto dto
);

[HttpDelete("{id:int}")]
public IActionResult Supprimer(int id);

[HttpGet("{id:int}/biens")]
public ActionResult<List<BienResponseDto>>
    ConsulterBiens(int id);
```

## **12.3. LocatairesApiController**

```
[ApiController]
[Route("api/locataires")]
public class LocatairesApiController : ControllerBase
```

Constructeur :

```
public LocatairesApiController(
    ILocataireService locataireService
)
```

Actions :

```
[HttpPost]
public ActionResult<LocataireResponseDto> Ajouter(
    CreerLocataireDto dto
);

[HttpGet]
public ActionResult<List<LocataireResponseDto>>
    Lister([FromQuery] string? nom = null);

[HttpGet("{id:int}")]
public ActionResult<LocataireResponseDto> Consulter(
    int id
);

[HttpPut("{id:int}")]
public ActionResult<LocataireResponseDto> Modifier(
    int id,
    ModifierLocataireDto dto
);

[HttpDelete("{id:int}")]
public IActionResult Supprimer(int id);

[HttpGet("{id:int}/contrats")]
public ActionResult<List<ContratResponseDto>>
    ConsulterContrats(int id);
```

## **12.4. ContratsApiController**

```
[ApiController]
[Route("api/contrats")]
public class ContratsApiController : ControllerBase
```

Constructeur :

```
public ContratsApiController(
    IContratService contratService,
    IPaiementService paiementService
)
```

Actions :

```
[HttpPost]
public ActionResult<ContratResponseDto> Creer(
    CreerContratDto dto
);

[HttpGet]
public ActionResult<List<ContratResponseDto>>
    Lister();

[HttpGet("{id:int}")]
public ActionResult<ContratResponseDto> Consulter(
    int id
);

[HttpPatch("{id:int}/resiliation")]
public ActionResult<ContratResponseDto> Resilier(int id);

[HttpPatch("{id:int}/cloture")]
public ActionResult<ContratResponseDto> Cloturer(int id);

[HttpGet("{id:int}/paiements")]
public ActionResult<PaiementsContratResponseDto>
    ConsulterPaiements(int id);
```

## **12.5. PaiementsApiController**

```
[ApiController]
[Route("api/paiements")]
public class PaiementsApiController : ControllerBase
```

Constructeur :

```
public PaiementsApiController(
    IPaiementService paiementService
)
```

Actions :

```
[HttpPost]
public ActionResult<PaiementResponseDto> Enregistrer(
    CreerPaiementDto dto
);

[HttpGet]
public ActionResult<List<PaiementResponseDto>>
    Lister();

[HttpGet("{id:int}")]
public ActionResult<PaiementResponseDto> Consulter(
    int id
);
```

## **12.6. StatistiquesApiController**

```
[ApiController]
[Route("api/statistiques")]
public class StatistiquesApiController : ControllerBase
```

Constructeur :

```
public StatistiquesApiController(
    IStatistiqueService statistiqueService
)
```

Action :

```
[HttpGet]
public ActionResult<StatistiquesResponseDto> Consulter();
```

## **12.7. Catalogue complet des endpoints**

# **27 / 27**

Endpoints définis dans les contrôleurs

Tous

**POST**

/api/biens

Ajouter un bien

201

**GET**

/api/biens

Lister et filtrer

200

**GET**

/api/biens/{id}

Consulter

200

**PUT**

/api/biens/{id}

Modifier

200

**DELETE**

/api/biens/{id}

Supprimer

204

**POST**

/api/proprietaires

Ajouter

201

**GET**

/api/proprietaires

Lister et rechercher

200

**GET**

/api/proprietaires/{id}

Consulter

200

**PUT**

/api/proprietaires/{id}

Modifier

200

**DELETE**

/api/proprietaires/{id}

Supprimer

204

**GET**

/api/proprietaires/{id}/biens

Consulter les biens

200

**POST**

/api/locataires

Ajouter

201

**GET**

/api/locataires

Lister et rechercher

200

**GET**

/api/locataires/{id}

Consulter

200

**PUT**

/api/locataires/{id}

Modifier

200

**DELETE**

/api/locataires/{id}

Supprimer

204

**GET**

/api/locataires/{id}/contrats

Consulter les contrats

200

**POST**

/api/contrats

Créer

201

**GET**

/api/contrats

Lister

200

**GET**

/api/contrats/{id}

Consulter

200

**PATCH**

/api/contrats/{id}/resiliation

Résilier

200

**PATCH**

/api/contrats/{id}/cloture

Clôturer

200

**GET**

/api/contrats/{id}/paiements

Paiements et total

200

**POST**

/api/paiements

Enregistrer

201

**GET**

/api/paiements

Lister

200

**GET**

/api/paiements/{id}

Consulter

200

**GET**

/api/statistiques

Statistiques

200

Le nombre de routes et méthodes HTTP distinctes est de 27, car la recherche des biens et leur consultation sous forme de liste utilisent le même endpoint GET avec des paramètres différents.

# **13. Étape 11 — Middleware de gestion des exceptions (reportée)**

Cette étape est reportée selon la consigne de l’équipe. Aucun middleware n’est installé dans l’API pour cette version.

Les contrôleurs traduisent directement les exceptions métier en réponses HTTP au moyen de `ApiControllerBase`. Les erreurs `NotFoundException` deviennent des réponses 404; `ValidationException` et `BusinessRuleException` deviennent des réponses 400. Les exceptions inattendues deviennent des réponses 500.

La configuration de l’API se limite donc à enregistrer les services et à mapper les contrôleurs.

# **14. Étape 12 — Réalisation de l'application Console**

Puisque la logique métier est déjà entièrement réalisée, la console ne devra rien réimplémenter.

## **14.1. Inventaire des contrôleurs et vues**

| Controller             | View             | Dépendance principale  |
| ---------------------- | ---------------- | ---------------------- |
| BienController         | BienView         | IBienService           |
| ProprietaireController | ProprietaireView | IProprietaireService   |
| LocataireController    | LocataireView    | ILocataireService      |
| ContratController      | ContratView      | IContratService        |
| PaiementController     | PaiementView     | IPaiementService       |
| StatistiqueController  | StatistiqueView  | IStatistiqueService    |
| MenuController         | MenuView         | Contrôleurs de modules |

## **14.2. BienController**

Constructeur :

```
public BienController(IBienService bienService)
```

Méthodes :

```
public Maison AjouterMaison(
    string adresse, string description,
    decimal loyer, int proprietaireId,
    int nombreEtages, bool avecJardin
);

public Appartement AjouterAppartement(
    string adresse, string description,
    decimal loyer, int proprietaireId,
    int etage, bool avecAscenseur
);

public BienImmobilier ConsulterBien(int id);

public List<BienImmobilier> ListerBiens();

public List<BienImmobilier> RechercherBiens(
    string? type = null,
    string? adresse = null,
    StatutBien? statut = null
);

public Maison ModifierMaison(
    int id, string adresse, string description,
    decimal loyer, int nombreEtages, bool avecJardin
);

public Appartement ModifierAppartement(
    int id, string adresse, string description,
    decimal loyer, int etage, bool avecAscenseur
);

public void SupprimerBien(int id);

public bool EstDisponible(int id);
```

## **14.3. ProprietaireController**

```
public ProprietaireController(
    IProprietaireService proprietaireService
);

public Proprietaire AjouterProprietaire(
    string nom, string prenom,
    string telephone, string email
);

public Proprietaire ConsulterProprietaire(int id);

public List<Proprietaire> ListerProprietaires();

public List<Proprietaire> RechercherProprietaires(
    string nom
);

public Proprietaire ModifierProprietaire(
    int id, string nom, string prenom,
    string telephone, string email
);

public void SupprimerProprietaire(int id);

public List<BienImmobilier> ConsulterBiens(
    int proprietaireId
);
```

## **14.4. LocataireController**

```
public LocataireController(
    ILocataireService locataireService
);

public Locataire AjouterLocataire(
    string nom, string prenom,
    string telephone, string email
);

public Locataire ConsulterLocataire(int id);

public List<Locataire> ListerLocataires();

public List<Locataire> RechercherLocataires(
    string nom
);

public Locataire ModifierLocataire(
    int id, string nom, string prenom,
    string telephone, string email
);

public void SupprimerLocataire(int id);

public List<ContratLocation> ConsulterContrats(
    int locataireId
);
```

## **14.5. ContratController**

```
public ContratController(IContratService contratService);

public ContratLocation CreerContrat(
    int bienId,
    int locataireId,
    DateTime dateDebut,
    DateTime dateFin,
    decimal loyer
);

public ContratLocation ConsulterContrat(int id);

public List<ContratLocation> ListerContrats();

public ContratLocation ResilierContrat(int id);

public ContratLocation CloturerContrat(int id);
```

## **14.6. PaiementController**

```
public PaiementController(
    IPaiementService paiementService
);

public Paiement EnregistrerPaiement(
    int contratId,
    decimal montant,
    DateTime datePaiement
);

public Paiement ConsulterPaiement(int id);

public List<Paiement> ListerPaiements();

public List<Paiement> ConsulterPaiementsContrat(
    int contratId
);

public decimal CalculerTotalContrat(int contratId);

public decimal CalculerTotalPaiements();
```

## **14.7. StatistiqueController**

```
public StatistiqueController(
    IStatistiqueService statistiqueService
);

public Statistiques ConsulterStatistiques();
```

## **14.8. Les classes View**

Chaque vue de module reçoit son contrôleur dans son constructeur.

| Classe           | Signature du constructeur                             |
| ---------------- | ----------------------------------------------------- |
| BienView         | `BienView(BienController controller)`                 |
| ProprietaireView | `ProprietaireView(ProprietaireController controller)` |
| LocataireView    | `LocataireView(LocataireController controller)`       |
| ContratView      | `ContratView(ContratController controller)`           |
| PaiementView     | `PaiementView(PaiementController controller)`         |
| StatistiqueView  | `StatistiqueView(StatistiqueController controller)`   |

**BienView**

```
public void AfficherMenu();
private void SaisirAjoutMaison();
private void SaisirAjoutAppartement();
private void SaisirModification();
private void SaisirSuppression();
private void SaisirRecherche();
private void SaisirConsultation();
private void AfficherTous();
private void AfficherBien(BienImmobilier bien);
private void AfficherListe(
    List<BienImmobilier> biens
);
```

**ProprietaireView**

```
public void AfficherMenu();
private void SaisirAjout();
private void SaisirModification();
private void SaisirSuppression();
private void SaisirRecherche();
private void SaisirConsultation();
private void AfficherTous();
private void AfficherBiensProprietaire();
private void AfficherProprietaire(Proprietaire proprietaire);
private void AfficherListe(
    List<Proprietaire> proprietaires
);
```

**LocataireView**

```
public void AfficherMenu();
private void SaisirAjout();
private void SaisirModification();
private void SaisirSuppression();
private void SaisirRecherche();
private void SaisirConsultation();
private void AfficherTous();
private void AfficherContratsLocataire();
private void AfficherLocataire(Locataire locataire);
private void AfficherListe(
    List<Locataire> locataires
);
```

**ContratView**

```
public void AfficherMenu();
private void SaisirCreationContrat();
private void SaisirConsultation();
private void SaisirResiliation();
private void SaisirCloture();
private void AfficherTous();
private void AfficherContrat(ContratLocation contrat);
private void AfficherListe(
    List<ContratLocation> contrats
);
```

**PaiementView**

```
public void AfficherMenu();
private void SaisirPaiement();
private void SaisirConsultation();
private void AfficherTous();
private void AfficherPaiementsContrat();
private void AfficherTotalPaiements();
private void AfficherPaiement(Paiement paiement);
private void AfficherListe(
    List<Paiement> paiements
);
```

**StatistiqueView**

```
public void AfficherStatistiques();
```

## **14.9. Classe utilitaire de saisie**

Pour éviter de répéter la validation des entrées clavier dans toutes les vues, nous pouvons créer une classe `SaisieConsole`.

```
public static class SaisieConsole
```

Méthodes :

```
public static int LireEntier(string message);

public static decimal LireDecimal(string message);

public static string LireTexte(string message);

public static DateTime LireDate(string message);

public static bool LireBooleen(string message);

public static void AttendreEntree();
```

## **14.10. Menu principal**

Voici une représentation interactive du menu à réaliser.

ImmoGest.Console

## **IMMOGEST v1.0**

MENU PRINCIPAL

1.Gestion des biens2.Gestion des propriétaires3.Gestion des locataires4.Gestion des contrats5.Gestion des paiements6.Statistiques1. Quitter

Prototype de navigation — aucune donnée enregistrée

### **MenuController**

```
public MenuController(
    BienView bienView,
    ProprietaireView proprietaireView,
    LocataireView locataireView,
    ContratView contratView,
    PaiementView paiementView,
    StatistiqueView statistiqueView,
    MenuView menuView
);
```

Méthodes :

```
public void Demarrer();

private void ExecuterChoix(int choix);
```

### **MenuView**

```
public void AfficherMenuPrincipal();

public int LireChoix();

public void AfficherErreur(string message);

public void AfficherAuRevoir();
```

Dans la console, les exceptions seront interceptées à la frontière d'interaction avec l'utilisateur afin d'afficher les messages d'erreur et de revenir au menu sans arrêter l'application.

# **15. Étape 13 — Tests et validation**

Les tests doivent être organisés autour des règles de gestion et non simplement autour du fait qu'une méthode retourne un résultat.

## **15.1. Matrice des règles de gestion**

Couverture des règles métier

# **13 / 13**

# **100 %**

RG01 — Unicité des identifiants

Tous les services

RG02 — Propriétaire existant

BienServiceImpl

RG03 — Bien et locataire existants

ContratServiceImpl

RG04 — Un seul contrat actif par bien

ContratServiceImpl

RG05 — Date de fin supérieure au début

ContratServiceImpl

RG06 — Loyer strictement positif

Bien / ContratServiceImpl

RG07 — Contrat existant

PaiementServiceImpl

RG08 — Paiement strictement positif

PaiementServiceImpl

RG09 — Paiement sur contrat actif

PaiementServiceImpl

RG10 — Protection des biens sous contrat actif

BienServiceImpl

RG11 — Protection des personnes référencées

Proprietaire / LocataireServiceImpl

RG12 — Libération du bien après clôture ou résiliation

ContratServiceImpl

RG13 — Protection des références historiques

BienServiceImpl

## **15.2. Classes de tests à créer**

| Fichier                        | Couche testée    |
| ------------------------------ | ---------------- |
| BienImmobilierTests.cs         | Model            |
| ContratLocationTests.cs        | Model            |
| PaiementTests.cs               | Model            |
| BienRepositoryTests.cs         | Repository       |
| ProprietaireRepositoryTests.cs | Repository       |
| LocataireRepositoryTests.cs    | Repository       |
| ContratRepositoryTests.cs      | Repository       |
| PaiementRepositoryTests.cs     | Repository       |
| BienServiceTests.cs            | Service          |
| ProprietaireServiceTests.cs    | Service          |
| LocataireServiceTests.cs       | Service          |
| ContratServiceTests.cs         | Service          |
| PaiementServiceTests.cs        | Service          |
| StatistiqueServiceTests.cs     | Service          |
| ImmoGestApiTests.cs            | Intégration HTTP |

## **15.3. Signatures des principaux tests unitaires**

**BienServiceTests**

```
public void AjouterMaison_DonneesValides_CreeMaison();

public void AjouterMaison_ProprietaireInexistant_LeveException();

public void AjouterMaison_LoyerInvalide_LeveException();

public void ConsulterBien_IdInexistant_LeveException();

public void SupprimerBien_SansContrat_SupprimeBien();

public void SupprimerBien_ContratActif_LeveException();

public void SupprimerBien_ContratHistorique_LeveException();
```

**ContratServiceTests**

```
public void CreerContrat_DonneesValides_OccupeBien();

public void CreerContrat_BienInexistant_LeveException();

public void CreerContrat_LocataireInexistant_LeveException();

public void CreerContrat_BienOccupe_LeveException();

public void CreerContrat_DatesInvalides_LeveException();

public void CreerContrat_LoyerInvalide_LeveException();

public void ResilierContrat_ContratActif_LibereBien();

public void CloturerContrat_ContratActif_LibereBien();

public void ResilierContrat_ContratNonActif_LeveException();
```

**PaiementServiceTests**

```
public void EnregistrerPaiement_ContratActif_CreePaiement();

public void EnregistrerPaiement_ContratInexistant_LeveException();

public void EnregistrerPaiement_MontantNul_LeveException();

public void EnregistrerPaiement_MontantNegatif_LeveException();

public void EnregistrerPaiement_ContratResilie_LeveException();

public void EnregistrerPaiement_ContratTermine_LeveException();

public void CalculerTotalContrat_RetourneSommeCorrecte();
```

**ProprietaireServiceTests**

```
public void AjouterProprietaire_DonneesValides_CreeProprietaire();

public void ModifierProprietaire_IdInexistant_LeveException();

public void SupprimerProprietaire_SansBien_SupprimeProprietaire();

public void SupprimerProprietaire_AvecBien_LeveException();
```

**LocataireServiceTests**

```
public void AjouterLocataire_DonneesValides_CreeLocataire();

public void SupprimerLocataire_SansContrat_SupprimeLocataire();

public void SupprimerLocataire_AvecContrat_LeveException();
```

**StatistiqueServiceTests**

```
public void ConsulterStatistiques_AucuneDonnee_RetourneZeros();

public void ConsulterStatistiques_AvecDonnees_RetourneTotauxCorrects();
```

Il faudra également tester les opérations CRUD restantes, les recherches, les changements de statut et les accès concurrents de l'API.

## **15.4. Scénario de validation intégrale**

Ce scénario permet de vérifier que toutes les couches travaillent correctement ensemble.

### **Scénario de recette fonctionnelle**

0/13 opérations validées

1\. Créer un propriétaire

201 Created — propriétaire enregistré

2\. Créer une maison associée au propriétaire

201 Created — bien disponible

3\. Créer un locataire

201 Created — locataire enregistré

4\. Créer un contrat pour la maison

201 Created — maison occupée

5\. Créer un second contrat pour la même maison

400 Bad Request — création refusée

6\. Enregistrer un paiement de 100 000 FCFA

201 Created — paiement enregistré

7\. Enregistrer un paiement de 50 000 FCFA

201 Created — paiement enregistré

8\. Consulter les paiements du contrat

200 OK — total de 150 000 FCFA

9\. Supprimer la maison occupée

400 Bad Request — suppression refusée

10\. Résilier le contrat

200 OK — maison disponible

11\. Enregistrer un paiement sur le contrat résilié

400 Bad Request — paiement refusé

12\. Supprimer la maison devenue disponible

400 Bad Request — contrat historique conservé

13\. Consulter les statistiques

200 OK — 1 bien disponible, total 150 000 FCFA

# **16. Plan de travail Git**

Puisque le dépôt est déjà créé, le développement peut être organisé en branches correspondant aux différentes couches.

| Ordre | Branche                        | Travail à réaliser                   |
| ----- | ------------------------------ | ------------------------------------ |
| 1     | `feature/project-setup`        | Solution et projets .NET             |
| 2     | `feature/domain-models`        | Classes et énumérations              |
| 3     | `feature/repositories`         | Interfaces et implémentations        |
| 4     | `feature/exceptions`           | Exceptions personnalisées            |
| 5     | `feature/services`             | Interfaces et implémentations métier |
| 6     | `feature/dependency-injection` | Configuration des dépendances        |
| 7     | `feature/api-dtos`             | DTO et mappings                      |
| 8     | `feature/rest-api`             | Contrôleurs REST                     |
| 9     | `feature/error-handling`       | Middleware                           |
| 10    | `feature/console-app`          | Console MVC                          |
| 11    | `feature/testing`              | Tests et validation                  |
| 12    | `feature/documentation`        | README et documentation finale       |

Chaque branche doit être fusionnée après vérification de la compilation et validation du travail réalisé.

# **17. Estimation de la réalisation**

Pour une réalisation académique par une équipe de quatre personnes, avec un objectif d'apprentissage et pas simplement de génération automatique du code, je propose la planification suivante.

Calendrier prévisionnel — 7 jours de travail

| Jour | Objectif                                                    |
| ---- | ----------------------------------------------------------- |
| J1   | Initialiser la solution et terminer tous les Models         |
| J2   | Terminer les repositories                                   |
| J3   | Exceptions, interfaces Service et premières implémentations |
| J4   | Finaliser les services et leurs règles métier               |
| J5   | Injection de dépendances, DTO et début de l'API             |
| J6   | Finaliser l'API, le middleware et développer la console     |
| J7   | Tests d'intégration, corrections et documentation           |

Cette durée est indicative, pas une contrainte issue du cahier des charges.

# **18. Points de conception à valider avant le développement**

J'ai conservé les entités, les règles de gestion, les routes et les relations du cahier des charges. Cependant, certains détails d'implémentation n'y étaient pas entièrement spécifiés.

| Point                            | Décision proposée                                            |
| -------------------------------- | ------------------------------------------------------------ |
| Génération des identifiants      | Compteur entier par repository                               |
| Encapsulation                    | Accesseurs `private set`                                     |
| Repository générique             | Non utilisé                                                  |
| DTO                              | Mapping manuel                                               |
| Statistiques                     | Service dédié                                                |
| Type de bien                     | Déterminé par héritage et discriminant HTTP                  |
| Changement de propriétaire       | Non prévu dans la modification initiale                      |
| Changement Maison/Appartement    | Non autorisé après création                                  |
| Clôture automatique à expiration | Non prévue ; clôture explicite                               |
| Validation des coordonnées       | Nom renseigné et format des coordonnées à définir            |
| Contrats historiques             | Toujours conservés                                           |
| Stockage                         | Repositories Singleton avec des listes en mémoire; accès séquentiel dans le périmètre académique |
| Console et API                   | Code métier commun, mémoire distincte si processus distincts |
| Tests automatisés                | xUnit en complément des tests exigés                         |

Je n'ai pas inspecté le dépôt GitHub lui-même, puisque son adresse et son contenu ne sont pas fournis ici. L'organisation proposée constitue donc une architecture cible et devra être adaptée à ce qui existe déjà dans le dépôt.

# **19. Bilan de l'architecture**

# **7**

Entités métier

# **2**

Énumérations

# **5**

Interfaces Repository

# **5**

Repositories concrets

# **6**

Interfaces Service

# **6**

Services concrets

# **3**

Exceptions

# **6**

Contrôleurs API

# **27**

Endpoints REST

# **7**

Contrôleurs Console

# **7**

Vues Console

# **13**

Règles de gestion

## **Notre méthode de progression**

Lorsque nous allons commencer effectivement la programmation, nous ne travaillerons pas sur toutes ces étapes simultanément.

Nous prendrons une couche à la fois. Pour chaque couche, je pourrai t'expliquer les concepts C# nécessaires, puis te laisser réaliser les classes et les méthodes. Ensuite, nous procéderons à une revue de ton implémentation, nous corrigerons les erreurs et nous validerons la couche avant de progresser.

**La première véritable étape de programmation sera donc la création intégrale de la couche Model : les deux énumérations, la classe abstraite, ses deux classes dérivées et les quatre autres entités métier.** Aucun repository, aucun service et aucun contrôleur ne devra être implémenté avant sa validation.