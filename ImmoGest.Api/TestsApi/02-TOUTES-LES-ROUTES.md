# Toutes les routes

Redémarrer l’API, puis suivre ce fichier dans l’ordre.
Ce parcours est indépendant de la démonstration rapide.

## 1. Charger les données et afficher les statistiques

Méthode : **GET**  
URL : `http://localhost:5080/api/statistiques`  
Corps de la requête : JSON dans Body → raw → JSON dans Postman.  
Code HTTP attendu : **200**.  
Résultat attendu : 11 biens, 7 disponibles, 4 occupés, 4 propriétaires, 5 locataires et 385000 de paiements.

```bash
curl -i -X GET "http://localhost:5080/api/statistiques"
```

## 2. Lister les proprietaires

Méthode : **GET**  
URL : `http://localhost:5080/api/proprietaires`  
Corps de la requête : JSON dans Body → raw → JSON dans Postman.  
Code HTTP attendu : **200**.  
Résultat attendu : La liste des objets enregistrés.

```bash
curl -i -X GET "http://localhost:5080/api/proprietaires"
```

## 3. Rechercher un propriétaire

Méthode : **GET**  
URL : `http://localhost:5080/api/proprietaires`  
Données JSON envoyées dans le body : `{"nom": "Kamga"}`  
Corps de la requête : JSON dans Body → raw → JSON dans Postman.  
Code HTTP attendu : **200**.  
Résultat attendu : La liste filtrée par nom.

```bash
curl -i -X GET "http://localhost:5080/api/proprietaires?nom=Kamga"
```

## 4. Consulter un propriétaire

Méthode : **GET**  
URL : `http://localhost:5080/api/proprietaires/1`  
Corps de la requête : JSON dans Body → raw → JSON dans Postman.  
Code HTTP attendu : **200**.  
Résultat attendu : L’objet d’identifiant 1.

```bash
curl -i -X GET "http://localhost:5080/api/proprietaires/1"
```

## 5. Créer un propriétaire

Méthode : **POST**  
URL : `http://localhost:5080/api/proprietaires`  
Données JSON envoyées dans le body : `{"nom": "Demo", "prenom": "Jean", "telephone": "690123456", "email": "jean@example.com"}`  
Corps de la requête : JSON dans Body → raw → JSON dans Postman.  
Code HTTP attendu : **201**.  
Résultat attendu : Nouvel identifiant : 5.

```bash
curl -i -X POST "http://localhost:5080/api/proprietaires" -H "Content-Type: application/json" -d '{"nom":"Demo","prenom":"Jean","telephone":"690123456","email":"jean@example.com"}'
```

## 6. Modifier ce propriétaire

Méthode : **PUT**  
URL : `http://localhost:5080/api/proprietaires/5`  
Données JSON envoyées dans le body : `{"nom": "Demo", "prenom": "Jeanne", "telephone": "690654321", "email": "jeanne@example.com"}`  
Corps de la requête : JSON dans Body → raw → JSON dans Postman.  
Code HTTP attendu : **200**.  
Résultat attendu : Les coordonnées sont mises à jour.

```bash
curl -i -X PUT "http://localhost:5080/api/proprietaires/5" -H "Content-Type: application/json" -d '{"nom":"Demo","prenom":"Jeanne","telephone":"690654321","email":"jeanne@example.com"}'
```

## 7. Supprimer ce propriétaire

Méthode : **DELETE**  
URL : `http://localhost:5080/api/proprietaires/5`  
Corps de la requête : JSON dans Body → raw → JSON dans Postman.  
Code HTTP attendu : **204**.  
Résultat attendu : Réponse vide, objet supprimé (sans bien ni contrat associé).

```bash
curl -i -X DELETE "http://localhost:5080/api/proprietaires/5"
```

## 8. Lister les locataires

Méthode : **GET**  
URL : `http://localhost:5080/api/locataires`  
Corps de la requête : JSON dans Body → raw → JSON dans Postman.  
Code HTTP attendu : **200**.  
Résultat attendu : La liste des objets enregistrés.

```bash
curl -i -X GET "http://localhost:5080/api/locataires"
```

## 9. Rechercher un locataire

Méthode : **GET**  
URL : `http://localhost:5080/api/locataires`  
Données JSON envoyées dans le body : `{"nom": "Nana"}`  
Corps de la requête : JSON dans Body → raw → JSON dans Postman.  
Code HTTP attendu : **200**.  
Résultat attendu : La liste filtrée par nom.

```bash
curl -i -X GET "http://localhost:5080/api/locataires?nom=Nana"
```

## 10. Consulter un locataire

Méthode : **GET**  
URL : `http://localhost:5080/api/locataires/1`  
Corps de la requête : JSON dans Body → raw → JSON dans Postman.  
Code HTTP attendu : **200**.  
Résultat attendu : L’objet d’identifiant 1.

```bash
curl -i -X GET "http://localhost:5080/api/locataires/1"
```

## 11. Créer un locataire

Méthode : **POST**  
URL : `http://localhost:5080/api/locataires`  
Données JSON envoyées dans le body : `{"nom": "Demo", "prenom": "Jean", "telephone": "690123456", "email": "jean@example.com"}`  
Corps de la requête : JSON dans Body → raw → JSON dans Postman.  
Code HTTP attendu : **201**.  
Résultat attendu : Nouvel identifiant : 6.

```bash
curl -i -X POST "http://localhost:5080/api/locataires" -H "Content-Type: application/json" -d '{"nom":"Demo","prenom":"Jean","telephone":"690123456","email":"jean@example.com"}'
```

## 12. Modifier ce locataire

Méthode : **PUT**  
URL : `http://localhost:5080/api/locataires/6`  
Données JSON envoyées dans le body : `{"nom": "Demo", "prenom": "Jeanne", "telephone": "690654321", "email": "jeanne@example.com"}`  
Corps de la requête : JSON dans Body → raw → JSON dans Postman.  
Code HTTP attendu : **200**.  
Résultat attendu : Les coordonnées sont mises à jour.

```bash
curl -i -X PUT "http://localhost:5080/api/locataires/6" -H "Content-Type: application/json" -d '{"nom":"Demo","prenom":"Jeanne","telephone":"690654321","email":"jeanne@example.com"}'
```

## 13. Supprimer ce locataire

Méthode : **DELETE**  
URL : `http://localhost:5080/api/locataires/6`  
Corps de la requête : JSON dans Body → raw → JSON dans Postman.  
Code HTTP attendu : **204**.  
Résultat attendu : Réponse vide, objet supprimé (sans bien ni contrat associé).

```bash
curl -i -X DELETE "http://localhost:5080/api/locataires/6"
```

## 14. Biens du propriétaire 1

Méthode : **GET**  
URL : `http://localhost:5080/api/proprietaires/1/biens`  
Corps de la requête : JSON dans Body → raw → JSON dans Postman.  
Code HTTP attendu : **200**.  
Résultat attendu : Les biens appartenant au propriétaire 1.

```bash
curl -i -X GET "http://localhost:5080/api/proprietaires/1/biens"
```

## 15. Contrats du locataire 1

Méthode : **GET**  
URL : `http://localhost:5080/api/locataires/1/contrats`  
Corps de la requête : JSON dans Body → raw → JSON dans Postman.  
Code HTTP attendu : **200**.  
Résultat attendu : Le contrat 1.

```bash
curl -i -X GET "http://localhost:5080/api/locataires/1/contrats"
```

## 16. Lister les biens

Méthode : **GET**  
URL : `http://localhost:5080/api/biens`  
Corps de la requête : JSON dans Body → raw → JSON dans Postman.  
Code HTTP attendu : **200**.  
Résultat attendu : Les 11 biens.

```bash
curl -i -X GET "http://localhost:5080/api/biens"
```

## 17. Filtrer les appartements

Méthode : **GET**  
URL : `http://localhost:5080/api/biens`  
Données JSON envoyées dans le body : `{"type": "Appartement", "adresse": "Douala", "statut": "Disponible"}`  
Corps de la requête : JSON dans Body → raw → JSON dans Postman.  
Code HTTP attendu : **200**.  
Résultat attendu : L’appartement 3.

```bash
curl -i -X GET "http://localhost:5080/api/biens?type=Appartement&adresse=Douala&statut=Disponible"
```

## 18. Consulter un bien

Méthode : **GET**  
URL : `http://localhost:5080/api/biens/3`  
Corps de la requête : JSON dans Body → raw → JSON dans Postman.  
Code HTTP attendu : **200**.  
Résultat attendu : L’appartement 3.

```bash
curl -i -X GET "http://localhost:5080/api/biens/3"
```

## 19. Créer une maison

Méthode : **POST**  
URL : `http://localhost:5080/api/biens`  
Données JSON envoyées dans le body : `{"type": "Maison", "adresse": "Kribi", "description": "Villa", "loyer": "200000", "proprietaireId": "1", "nombreEtages": "1", "avecJardin": "true"}`  
Corps de la requête : JSON dans Body → raw → JSON dans Postman.  
Code HTTP attendu : **201**.  
Résultat attendu : Identifiant 12.

```bash
curl -i -X POST "http://localhost:5080/api/biens" -H "Content-Type: application/json" -d '{"type":"Maison","adresse":"Kribi","description":"Villa","loyer":200000,"proprietaireId":1,"nombreEtages":1,"avecJardin":true}'
```

## 20. Modifier la maison

Méthode : **PUT**  
URL : `http://localhost:5080/api/biens/12`  
Données JSON envoyées dans le body : `{"adresse": "Kribi", "description": "VillaModifiee", "loyer": "210000", "nombreEtages": "2", "avecJardin": "false"}`  
Corps de la requête : JSON dans Body → raw → JSON dans Postman.  
Code HTTP attendu : **200**.  
Résultat attendu : Maison mise à jour.

```bash
curl -i -X PUT "http://localhost:5080/api/biens/12" -H "Content-Type: application/json" -d '{"adresse":"Kribi","description":"VillaModifiee","loyer":210000,"nombreEtages":2,"avecJardin":false}'
```

## 21. Supprimer la maison

Méthode : **DELETE**  
URL : `http://localhost:5080/api/biens/12`  
Corps de la requête : JSON dans Body → raw → JSON dans Postman.  
Code HTTP attendu : **204**.  
Résultat attendu : Réponse vide.

```bash
curl -i -X DELETE "http://localhost:5080/api/biens/12"
```

## 22. Créer un appartement

Méthode : **POST**  
URL : `http://localhost:5080/api/biens`  
Données JSON envoyées dans le body : `{"type": "Appartement", "adresse": "Douala", "description": "Studio", "loyer": "60000", "proprietaireId": "2", "etage": "2", "avecAscenseur": "true"}`  
Corps de la requête : JSON dans Body → raw → JSON dans Postman.  
Code HTTP attendu : **201**.  
Résultat attendu : Identifiant 13 ; les identifiants supprimés ne sont pas réutilisés.

```bash
curl -i -X POST "http://localhost:5080/api/biens" -H "Content-Type: application/json" -d '{"type":"Appartement","adresse":"Douala","description":"Studio","loyer":60000,"proprietaireId":2,"etage":2,"avecAscenseur":true}'
```

## 23. Modifier l’appartement

Méthode : **PUT**  
URL : `http://localhost:5080/api/biens/13`  
Données JSON envoyées dans le body : `{"adresse": "Douala", "description": "StudioModifie", "loyer": "65000", "etage": "3", "avecAscenseur": "false"}`  
Corps de la requête : JSON dans Body → raw → JSON dans Postman.  
Code HTTP attendu : **200**.  
Résultat attendu : Appartement mis à jour.

```bash
curl -i -X PUT "http://localhost:5080/api/biens/13" -H "Content-Type: application/json" -d '{"adresse":"Douala","description":"StudioModifie","loyer":65000,"etage":3,"avecAscenseur":false}'
```

## 24. Supprimer l’appartement

Méthode : **DELETE**  
URL : `http://localhost:5080/api/biens/13`  
Corps de la requête : JSON dans Body → raw → JSON dans Postman.  
Code HTTP attendu : **204**.  
Résultat attendu : Réponse vide.

```bash
curl -i -X DELETE "http://localhost:5080/api/biens/13"
```

## 25. Lister les contrats

Méthode : **GET**  
URL : `http://localhost:5080/api/contrats`  
Corps de la requête : JSON dans Body → raw → JSON dans Postman.  
Code HTTP attendu : **200**.  
Résultat attendu : Les 4 contrats initiaux.

```bash
curl -i -X GET "http://localhost:5080/api/contrats"
```

## 26. Consulter un contrat

Méthode : **GET**  
URL : `http://localhost:5080/api/contrats/1`  
Corps de la requête : JSON dans Body → raw → JSON dans Postman.  
Code HTTP attendu : **200**.  
Résultat attendu : Le contrat 1.

```bash
curl -i -X GET "http://localhost:5080/api/contrats/1"
```

## 27. Créer un contrat

Méthode : **POST**  
URL : `http://localhost:5080/api/contrats`  
Données JSON envoyées dans le body : `{"bienId": "3", "locataireId": "5", "dateDebut": "2026-12-01", "dateFin": "2027-12-01", "loyer": "120000"}`  
Corps de la requête : JSON dans Body → raw → JSON dans Postman.  
Code HTTP attendu : **201**.  
Résultat attendu : Contrat 5 ; le bien 3 devient occupé.

```bash
curl -i -X POST "http://localhost:5080/api/contrats" -H "Content-Type: application/json" -d '{"bienId":3,"locataireId":5,"dateDebut":"2026-12-01","dateFin":"2027-12-01","loyer":120000}'
```

## 28. Lister les paiements

Méthode : **GET**  
URL : `http://localhost:5080/api/paiements`  
Corps de la requête : JSON dans Body → raw → JSON dans Postman.  
Code HTTP attendu : **200**.  
Résultat attendu : Les 4 paiements initiaux.

```bash
curl -i -X GET "http://localhost:5080/api/paiements"
```

## 29. Consulter un paiement

Méthode : **GET**  
URL : `http://localhost:5080/api/paiements/1`  
Corps de la requête : JSON dans Body → raw → JSON dans Postman.  
Code HTTP attendu : **200**.  
Résultat attendu : Paiement 1 de 50000.

```bash
curl -i -X GET "http://localhost:5080/api/paiements/1"
```

## 30. Enregistrer un paiement

Méthode : **POST**  
URL : `http://localhost:5080/api/paiements`  
Données JSON envoyées dans le body : `{"contratId": "5", "montant": "120000", "datePaiement": "2026-12-10"}`  
Corps de la requête : JSON dans Body → raw → JSON dans Postman.  
Code HTTP attendu : **201**.  
Résultat attendu : Paiement 5.

```bash
curl -i -X POST "http://localhost:5080/api/paiements" -H "Content-Type: application/json" -d '{"contratId":5,"montant":120000,"datePaiement":"2026-12-10"}'
```

## 31. Paiements et total du contrat

Méthode : **GET**  
URL : `http://localhost:5080/api/contrats/5/paiements`  
Corps de la requête : JSON dans Body → raw → JSON dans Postman.  
Code HTTP attendu : **200**.  
Résultat attendu : total vaut 120000.

```bash
curl -i -X GET "http://localhost:5080/api/contrats/5/paiements"
```

## 32. Résilier un contrat

Méthode : **PATCH**  
URL : `http://localhost:5080/api/contrats/5/resiliation`  
Corps de la requête : JSON dans Body → raw → JSON dans Postman.  
Code HTTP attendu : **200**.  
Résultat attendu : Contrat 5 résilié ; bien 3 disponible.

```bash
curl -i -X PATCH "http://localhost:5080/api/contrats/5/resiliation"
```

## 33. Clôturer un autre contrat

Méthode : **PATCH**  
URL : `http://localhost:5080/api/contrats/4/cloture`  
Corps de la requête : JSON dans Body → raw → JSON dans Postman.  
Code HTTP attendu : **200**.  
Résultat attendu : Contrat 4 terminé (statut 2) ; bien 8 disponible.

```bash
curl -i -X PATCH "http://localhost:5080/api/contrats/4/cloture"
```

