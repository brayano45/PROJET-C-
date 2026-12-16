# Démonstration de l’API ImmoGest

Depuis la racine de la solution, lancer dans un terminal :

```bash
dotnet run --project ImmoGest.Api --urls http://localhost:5080
```

Laisser ce terminal ouvert. Dans un deuxième terminal, copier les commandes `curl`.
L’option `-i` affiche le code HTTP et le corps de la réponse.

Dans Postman : sélectionner la méthode et copier l’URL. Pour POST et PUT, choisir **Body → raw → JSON**, coller le corps indiqué puis envoyer la requête. Pour GET et DELETE, aucun body n’est requis.
Les données POST et PUT sont envoyées en JSON dans le body HTTP (`Content-Type: application/json`). Consultez les exemples des fichiers de routes pour les corps attendus.
Aucun en-tête particulier ni authentification n’est nécessaire.

## Fichiers à utiliser

- [01-DEMO-RAPIDE.md](01-DEMO-RAPIDE.md) : parcours à suivre dans l’ordre pour la présentation.
- [02-TOUTES-LES-ROUTES.md](02-TOUTES-LES-ROUTES.md) : exemples pour chaque route, y compris les modifications et suppressions.
- [03-ERREURS.md](03-ERREURS.md) : exemples d’erreurs 400 et 404.

Redémarrer l’API avec Ctrl+C puis la commande ci-dessus **avant chaque fichier**.
Exécuter chaque scénario une seule fois dans l’ordre : les créations changent les identifiants.
Dans chaque fichier, commencer par les statistiques pour charger toutes les données liées.

## Données au départ

| Objets | Identifiants | Nombre |
| --- | --- | --- |
| Propriétaires | 1 à 4 | 4 |
| Locataires | 1 à 5 | 5 |
| Appartements | 1 à 6 | 6 |
| Maisons | 7 à 11 | 5 |
| Contrats actifs | 1 à 4 | 4 |
| Paiements | 1 à 4 | 4 |

Les biens 1, 2, 7 et 8 sont occupés. Les autres sont disponibles.
Le total initial des paiements est **385 000 FCFA**.
Les dates des contrats de départ dépendent du mois de démarrage.

Dans les réponses JSON, les statuts sont des nombres : bien `0 = Disponible`,
`1 = Occupe` ; contrat `0 = Actif`, `1 = Resilie`, `2 = Termine`.
Les objets liés sont imbriqués : un contrat contient `bien` et `locataire`,
un paiement contient `contrat`.

## Codes HTTP

| Code | Sens |
| --- | --- |
| 200 OK | Consultation ou modification réussie |
| 201 Created | Création réussie ; l’en-tête Location donne l’URL du nouvel objet |
| 204 No Content | Suppression réussie ; réponse vide |
| 400 Bad Request | Données invalides ou règle métier non respectée |
| 404 Not Found | Identifiant introuvable |
