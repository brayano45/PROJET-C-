# Démonstration rapide

Redémarrer l’API puis exécuter les étapes dans cet ordre, une seule fois.
Les dates ci-dessous sont des exemples fixes acceptés par les services actuels.

## 1. Charger les données et afficher les statistiques

Méthode : **GET**  
URL : `http://localhost:5080/api/statistiques`  
Corps de la requête : JSON dans Body → raw → JSON dans Postman.  
Code HTTP attendu : **200**.  
Résultat attendu : 11 biens, 7 disponibles, 4 occupés, 4 propriétaires, 5 locataires et 385000 de paiements.

```bash
curl -i -X GET "http://localhost:5080/api/statistiques"
```

## 2. Afficher les biens

Méthode : **GET**  
URL : `http://localhost:5080/api/biens`  
Corps de la requête : JSON dans Body → raw → JSON dans Postman.  
Code HTTP attendu : **200**.  
Résultat attendu : 6 appartements et 5 maisons.

```bash
curl -i -X GET "http://localhost:5080/api/biens"
```

## 3. Afficher les maisons disponibles

Méthode : **GET**  
URL : `http://localhost:5080/api/biens`  
Données JSON envoyées dans le body : `{"type": "Maison", "statut": "Disponible"}`  
Corps de la requête : JSON dans Body → raw → JSON dans Postman.  
Code HTTP attendu : **200**.  
Résultat attendu : Les maisons 9, 10 et 11.

```bash
curl -i -X GET "http://localhost:5080/api/biens?type=Maison&statut=Disponible"
```

## 4. Créer un propriétaire

Méthode : **POST**  
URL : `http://localhost:5080/api/proprietaires`  
Données JSON envoyées dans le body : `{"nom": "Demo", "prenom": "Paul", "telephone": "690123456", "email": "paul.demo@example.com"}`  
Corps de la requête : JSON dans Body → raw → JSON dans Postman.  
Code HTTP attendu : **201**.  
Résultat attendu : Le propriétaire créé a l’identifiant 5.

```bash
curl -i -X POST "http://localhost:5080/api/proprietaires" -H "Content-Type: application/json" -d '{"nom":"Demo","prenom":"Paul","telephone":"690123456","email":"paul.demo@example.com"}'
```

## 5. Créer une maison

Méthode : **POST**  
URL : `http://localhost:5080/api/biens`  
Données JSON envoyées dans le body : `{"type": "Maison", "adresse": "Douala", "description": "MaisonDemo", "loyer": "150000", "proprietaireId": "5", "nombreEtages": "1", "avecJardin": "true"}`  
Corps de la requête : JSON dans Body → raw → JSON dans Postman.  
Code HTTP attendu : **201**.  
Résultat attendu : La maison créée a l’identifiant 12 et le statut 0 (disponible).

```bash
curl -i -X POST "http://localhost:5080/api/biens" -H "Content-Type: application/json" -d '{"type":"Maison","adresse":"Douala","description":"MaisonDemo","loyer":150000,"proprietaireId":5,"nombreEtages":1,"avecJardin":true}'
```

## 6. Créer un locataire

Méthode : **POST**  
URL : `http://localhost:5080/api/locataires`  
Données JSON envoyées dans le body : `{"nom": "Demo", "prenom": "Alice", "telephone": "670123456", "email": "alice.demo@example.com"}`  
Corps de la requête : JSON dans Body → raw → JSON dans Postman.  
Code HTTP attendu : **201**.  
Résultat attendu : Le locataire créé a l’identifiant 6.

```bash
curl -i -X POST "http://localhost:5080/api/locataires" -H "Content-Type: application/json" -d '{"nom":"Demo","prenom":"Alice","telephone":"670123456","email":"alice.demo@example.com"}'
```

## 7. Signer un contrat

Méthode : **POST**  
URL : `http://localhost:5080/api/contrats`  
Données JSON envoyées dans le body : `{"bienId": "12", "locataireId": "6", "dateDebut": "2026-12-01", "dateFin": "2027-12-01", "loyer": "150000"}`  
Corps de la requête : JSON dans Body → raw → JSON dans Postman.  
Code HTTP attendu : **201**.  
Résultat attendu : Le contrat créé a l’identifiant 5 et le statut 0 (actif).

```bash
curl -i -X POST "http://localhost:5080/api/contrats" -H "Content-Type: application/json" -d '{"bienId":12,"locataireId":6,"dateDebut":"2026-12-01","dateFin":"2027-12-01","loyer":150000}'
```

## 8. Vérifier que la maison est occupée

Méthode : **GET**  
URL : `http://localhost:5080/api/biens/12`  
Corps de la requête : JSON dans Body → raw → JSON dans Postman.  
Code HTTP attendu : **200**.  
Résultat attendu : statut vaut 1 (occupé).

```bash
curl -i -X GET "http://localhost:5080/api/biens/12"
```

## 9. Enregistrer le loyer

Méthode : **POST**  
URL : `http://localhost:5080/api/paiements`  
Données JSON envoyées dans le body : `{"contratId": "5", "montant": "150000", "datePaiement": "2026-12-10"}`  
Corps de la requête : JSON dans Body → raw → JSON dans Postman.  
Code HTTP attendu : **201**.  
Résultat attendu : Le paiement créé a l’identifiant 5.

```bash
curl -i -X POST "http://localhost:5080/api/paiements" -H "Content-Type: application/json" -d '{"contratId":5,"montant":150000,"datePaiement":"2026-12-10"}'
```

## 10. Afficher les paiements du contrat

Méthode : **GET**  
URL : `http://localhost:5080/api/contrats/5/paiements`  
Corps de la requête : JSON dans Body → raw → JSON dans Postman.  
Code HTTP attendu : **200**.  
Résultat attendu : contratId vaut 5 et total vaut 150000.

```bash
curl -i -X GET "http://localhost:5080/api/contrats/5/paiements"
```

## 11. Résilier le contrat

Méthode : **PATCH**  
URL : `http://localhost:5080/api/contrats/5/resiliation`  
Corps de la requête : JSON dans Body → raw → JSON dans Postman.  
Code HTTP attendu : **200**.  
Résultat attendu : Le statut du contrat vaut 1 (résilié).

```bash
curl -i -X PATCH "http://localhost:5080/api/contrats/5/resiliation"
```

## 12. Vérifier que la maison est libérée

Méthode : **GET**  
URL : `http://localhost:5080/api/biens/12`  
Corps de la requête : JSON dans Body → raw → JSON dans Postman.  
Code HTTP attendu : **200**.  
Résultat attendu : statut vaut 0 (disponible).

```bash
curl -i -X GET "http://localhost:5080/api/biens/12"
```

## 13. Afficher les statistiques finales

Méthode : **GET**  
URL : `http://localhost:5080/api/statistiques`  
Corps de la requête : JSON dans Body → raw → JSON dans Postman.  
Code HTTP attendu : **200**.  
Résultat attendu : 12 biens, 8 disponibles, 4 occupés, 5 propriétaires, 6 locataires, total des paiements 535000.

```bash
curl -i -X GET "http://localhost:5080/api/statistiques"
```

