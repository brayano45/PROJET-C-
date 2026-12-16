# Démontrer les erreurs

Redémarrer l’API puis suivre les étapes dans l’ordre.
Un code 400 ou 404 est ici le résultat attendu. Les erreurs métier renvoient un message texte.

## 1. Charger les données et afficher les statistiques

Méthode : **GET**  
URL : `http://localhost:5080/api/statistiques`  
Corps de la requête : JSON dans Body → raw → JSON dans Postman.  
Code HTTP attendu : **200**.  
Résultat attendu : 11 biens, 7 disponibles, 4 occupés, 4 propriétaires, 5 locataires et 385000 de paiements.

```bash
curl -i -X GET "http://localhost:5080/api/statistiques"
```

## 2. Identifiant absent

Méthode : **GET**  
URL : `http://localhost:5080/api/biens/9999`  
Corps de la requête : JSON dans Body → raw → JSON dans Postman.  
Code HTTP attendu : **404**.  
Résultat attendu : Le bien demandé n’existe pas.

```bash
curl -i -X GET "http://localhost:5080/api/biens/9999"
```

## 3. Locataire absent

Méthode : **GET**  
URL : `http://localhost:5080/api/locataires/9999`  
Corps de la requête : JSON dans Body → raw → JSON dans Postman.  
Code HTTP attendu : **404**.  
Résultat attendu : Le locataire demandé n’existe pas.

```bash
curl -i -X GET "http://localhost:5080/api/locataires/9999"
```

## 4. Type de bien invalide

Méthode : **POST**  
URL : `http://localhost:5080/api/biens`  
Données JSON envoyées dans le body : `{"type": "Terrain", "adresse": "Douala", "description": "Test", "loyer": "100000", "proprietaireId": "1"}`  
Corps de la requête : JSON dans Body → raw → JSON dans Postman.  
Code HTTP attendu : **400**.  
Résultat attendu : Le type doit être Maison ou Appartement.

```bash
curl -i -X POST "http://localhost:5080/api/biens" -H "Content-Type: application/json" -d '{"type":"Terrain","adresse":"Douala","description":"Test","loyer":100000,"proprietaireId":1}'
```

## 5. Loyer négatif

Méthode : **POST**  
URL : `http://localhost:5080/api/biens`  
Données JSON envoyées dans le body : `{"type": "Maison", "adresse": "Douala", "description": "Test", "loyer": "-100", "proprietaireId": "1"}`  
Corps de la requête : JSON dans Body → raw → JSON dans Postman.  
Code HTTP attendu : **400**.  
Résultat attendu : Le loyer doit être supérieur à zéro.

```bash
curl -i -X POST "http://localhost:5080/api/biens" -H "Content-Type: application/json" -d '{"type":"Maison","adresse":"Douala","description":"Test","loyer":-100,"proprietaireId":1}'
```

## 6. Propriétaire absent

Méthode : **POST**  
URL : `http://localhost:5080/api/biens`  
Données JSON envoyées dans le body : `{"type": "Maison", "adresse": "Douala", "description": "Test", "loyer": "100000", "proprietaireId": "9999"}`  
Corps de la requête : JSON dans Body → raw → JSON dans Postman.  
Code HTTP attendu : **404**.  
Résultat attendu : Le propriétaire demandé n’existe pas.

```bash
curl -i -X POST "http://localhost:5080/api/biens" -H "Content-Type: application/json" -d '{"type":"Maison","adresse":"Douala","description":"Test","loyer":100000,"proprietaireId":9999}'
```

## 7. Bien déjà occupé

Méthode : **POST**  
URL : `http://localhost:5080/api/contrats`  
Données JSON envoyées dans le body : `{"bienId": "1", "locataireId": "5", "dateDebut": "2026-12-01", "dateFin": "2027-12-01", "loyer": "50000"}`  
Corps de la requête : JSON dans Body → raw → JSON dans Postman.  
Code HTTP attendu : **400**.  
Résultat attendu : Ce bien possède déjà un contrat actif.

```bash
curl -i -X POST "http://localhost:5080/api/contrats" -H "Content-Type: application/json" -d '{"bienId":1,"locataireId":5,"dateDebut":"2026-12-01","dateFin":"2027-12-01","loyer":50000}'
```

## 8. Dates inversées

Méthode : **POST**  
URL : `http://localhost:5080/api/contrats`  
Données JSON envoyées dans le body : `{"bienId": "3", "locataireId": "5", "dateDebut": "2027-12-01", "dateFin": "2026-12-01", "loyer": "120000"}`  
Corps de la requête : JSON dans Body → raw → JSON dans Postman.  
Code HTTP attendu : **400**.  
Résultat attendu : La date de fin doit être après la date de début.

```bash
curl -i -X POST "http://localhost:5080/api/contrats" -H "Content-Type: application/json" -d '{"bienId":3,"locataireId":5,"dateDebut":"2027-12-01","dateFin":"2026-12-01","loyer":120000}'
```

## 9. Montant négatif

Méthode : **POST**  
URL : `http://localhost:5080/api/paiements`  
Données JSON envoyées dans le body : `{"contratId": "1", "montant": "-1", "datePaiement": "2026-12-10"}`  
Corps de la requête : JSON dans Body → raw → JSON dans Postman.  
Code HTTP attendu : **400**.  
Résultat attendu : Le montant du paiement doit être supérieur à zéro.

```bash
curl -i -X POST "http://localhost:5080/api/paiements" -H "Content-Type: application/json" -d '{"contratId":1,"montant":-1,"datePaiement":"2026-12-10"}'
```

## 10. Suppression d’un bien lié à un contrat

Méthode : **DELETE**  
URL : `http://localhost:5080/api/biens/1`  
Corps de la requête : JSON dans Body → raw → JSON dans Postman.  
Code HTTP attendu : **400**.  
Résultat attendu : La suppression est refusée car un contrat référence ce bien.

```bash
curl -i -X DELETE "http://localhost:5080/api/biens/1"
```

## 11. Suppression d’un propriétaire ayant des biens

Méthode : **DELETE**  
URL : `http://localhost:5080/api/proprietaires/1`  
Corps de la requête : JSON dans Body → raw → JSON dans Postman.  
Code HTTP attendu : **400**.  
Résultat attendu : La suppression est refusée car des biens lui sont associés.

```bash
curl -i -X DELETE "http://localhost:5080/api/proprietaires/1"
```

## 12. Suppression d’un locataire ayant un contrat

Méthode : **DELETE**  
URL : `http://localhost:5080/api/locataires/1`  
Corps de la requête : JSON dans Body → raw → JSON dans Postman.  
Code HTTP attendu : **400**.  
Résultat attendu : La suppression est refusée car un contrat le référence.

```bash
curl -i -X DELETE "http://localhost:5080/api/locataires/1"
```

## 13. Résilier avant le test suivant

Méthode : **PATCH**  
URL : `http://localhost:5080/api/contrats/1/resiliation`  
Corps de la requête : JSON dans Body → raw → JSON dans Postman.  
Code HTTP attendu : **200**.  
Résultat attendu : Contrat 1 résilié.

```bash
curl -i -X PATCH "http://localhost:5080/api/contrats/1/resiliation"
```

## 14. Paiement après résiliation

Méthode : **POST**  
URL : `http://localhost:5080/api/paiements`  
Données JSON envoyées dans le body : `{"contratId": "1", "montant": "50000", "datePaiement": "2026-12-10"}`  
Corps de la requête : JSON dans Body → raw → JSON dans Postman.  
Code HTTP attendu : **400**.  
Résultat attendu : Un paiement ne peut être ajouté qu’à un contrat actif.

```bash
curl -i -X POST "http://localhost:5080/api/paiements" -H "Content-Type: application/json" -d '{"contratId":1,"montant":50000,"datePaiement":"2026-12-10"}'
```

## 15. Résilier deux fois

Méthode : **PATCH**  
URL : `http://localhost:5080/api/contrats/1/resiliation`  
Corps de la requête : JSON dans Body → raw → JSON dans Postman.  
Code HTTP attendu : **400**.  
Résultat attendu : Le contrat n’est pas actif.

```bash
curl -i -X PATCH "http://localhost:5080/api/contrats/1/resiliation"
```

