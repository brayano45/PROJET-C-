using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace GestionImmobiliereGroup3.Tests.Integration
{
    public class ImmoGestApiTests
    {
        [Fact]
        public async Task ApiCreeUnProprietairePuisUnBien()
        {
            using WebApplicationFactory<Program> application = new WebApplicationFactory<Program>();
            HttpClient client = application.CreateClient();

            HttpResponseMessage reponseProprietaire = await client.PostAsJsonAsync(
                "/api/proprietaires", new
                {
                    nom = "Doe",
                    prenom = "Jane",
                    telephone = "600000000",
                    email = "jane@example.com"
                });

            Assert.Equal(HttpStatusCode.Created, reponseProprietaire.StatusCode);
            string jsonProprietaire = await reponseProprietaire.Content.ReadAsStringAsync();
            JsonDocument documentProprietaire = JsonDocument.Parse(jsonProprietaire);
            int proprietaireId = documentProprietaire.RootElement.GetProperty("id").GetInt32();

            HttpResponseMessage reponseBien = await client.PostAsJsonAsync(
                "/api/biens", new
                {
                    type = "Maison",
                    adresse = "Akwa",
                    description = "Maison de test",
                    loyer = 100000,
                    proprietaireId = proprietaireId,
                    nombreEtages = 1,
                    avecJardin = true
                });

            Assert.Equal(HttpStatusCode.Created, reponseBien.StatusCode);
            string jsonBien = await reponseBien.Content.ReadAsStringAsync();
            JsonDocument documentBien = JsonDocument.Parse(jsonBien);
            Assert.Equal("Maison", documentBien.RootElement.GetProperty("type").GetString());
        }

        [Fact]
        public async Task ApiRetourneErreur400PourUnLoyerInvalide()
        {
            using WebApplicationFactory<Program> application = new WebApplicationFactory<Program>();
            HttpClient client = application.CreateClient();

            HttpResponseMessage reponseProprietaire = await client.PostAsJsonAsync(
                "/api/proprietaires", new
                {
                    nom = "Doe",
                    prenom = "Jane",
                    telephone = "600000000",
                    email = "jane@example.com"
                });

            string jsonProprietaire = await reponseProprietaire.Content.ReadAsStringAsync();
            JsonDocument documentProprietaire = JsonDocument.Parse(jsonProprietaire);
            int proprietaireId = documentProprietaire.RootElement.GetProperty("id").GetInt32();

            HttpResponseMessage reponseBien = await client.PostAsJsonAsync(
                "/api/biens", new
                {
                    type = "Maison",
                    adresse = "Akwa",
                    description = "Maison de test",
                    loyer = 0,
                    proprietaireId = proprietaireId,
                    nombreEtages = 1,
                    avecJardin = false
                });

            Assert.Equal(HttpStatusCode.BadRequest, reponseBien.StatusCode);
        }

        [Fact]
        public async Task ApiSuitLeScenarioCompletDeLocation()
        {
            using WebApplicationFactory<Program> application = new WebApplicationFactory<Program>();
            HttpClient client = application.CreateClient();

            HttpResponseMessage reponseProprietaire = await client.PostAsJsonAsync(
                "/api/proprietaires", new
                {
                    nom = "Doe", prenom = "Jane", telephone = "600000000", email = "jane@example.com"
                });
            Assert.Equal(HttpStatusCode.Created, reponseProprietaire.StatusCode);
            JsonDocument proprietaireJson = JsonDocument.Parse(
                await reponseProprietaire.Content.ReadAsStringAsync());
            int proprietaireId = proprietaireJson.RootElement.GetProperty("id").GetInt32();

            HttpResponseMessage reponseBien = await client.PostAsJsonAsync(
                "/api/biens", new
                {
                    type = "Maison", adresse = "Akwa", description = "Maison de test",
                    loyer = 100000, proprietaireId = proprietaireId,
                    nombreEtages = 1, avecJardin = true
                });
            Assert.Equal(HttpStatusCode.Created, reponseBien.StatusCode);
            JsonDocument bienJson = JsonDocument.Parse(await reponseBien.Content.ReadAsStringAsync());
            int bienId = bienJson.RootElement.GetProperty("id").GetInt32();

            HttpResponseMessage reponseLocataire = await client.PostAsJsonAsync(
                "/api/locataires", new
                {
                    nom = "Smith", prenom = "John", telephone = "699000000", email = "john@example.com"
                });
            Assert.Equal(HttpStatusCode.Created, reponseLocataire.StatusCode);
            JsonDocument locataireJson = JsonDocument.Parse(
                await reponseLocataire.Content.ReadAsStringAsync());
            int locataireId = locataireJson.RootElement.GetProperty("id").GetInt32();

            HttpResponseMessage reponseContrat = await client.PostAsJsonAsync(
                "/api/contrats", new
                {
                    bienId = bienId, locataireId = locataireId,
                    dateDebut = "2026-01-01T00:00:00", dateFin = "2026-12-31T00:00:00", loyer = 100000
                });
            Assert.Equal(HttpStatusCode.Created, reponseContrat.StatusCode);
            JsonDocument contratJson = JsonDocument.Parse(
                await reponseContrat.Content.ReadAsStringAsync());
            int contratId = contratJson.RootElement.GetProperty("id").GetInt32();

            HttpResponseMessage secondContrat = await client.PostAsJsonAsync(
                "/api/contrats", new
                {
                    bienId = bienId, locataireId = locataireId,
                    dateDebut = "2026-01-01T00:00:00", dateFin = "2026-12-31T00:00:00", loyer = 100000
                });
            Assert.Equal(HttpStatusCode.BadRequest, secondContrat.StatusCode);

            HttpResponseMessage premierPaiement = await client.PostAsJsonAsync(
                "/api/paiements", new
                {
                    contratId = contratId, montant = 100000, datePaiement = "2026-01-05T00:00:00"
                });
            Assert.Equal(HttpStatusCode.Created, premierPaiement.StatusCode);
            HttpResponseMessage secondPaiement = await client.PostAsJsonAsync(
                "/api/paiements", new
                {
                    contratId = contratId, montant = 50000, datePaiement = "2026-02-05T00:00:00"
                });
            Assert.Equal(HttpStatusCode.Created, secondPaiement.StatusCode);

            HttpResponseMessage paiementsContrat = await client.GetAsync(
                "/api/contrats/" + contratId + "/paiements");
            Assert.Equal(HttpStatusCode.OK, paiementsContrat.StatusCode);
            JsonDocument paiementsJson = JsonDocument.Parse(
                await paiementsContrat.Content.ReadAsStringAsync());
            Assert.Equal(150000, paiementsJson.RootElement.GetProperty("total").GetDecimal());

            HttpResponseMessage suppressionOccupe = await client.DeleteAsync("/api/biens/" + bienId);
            Assert.Equal(HttpStatusCode.BadRequest, suppressionOccupe.StatusCode);

            HttpResponseMessage resiliation = await client.PatchAsync(
                "/api/contrats/" + contratId + "/resiliation", null);
            Assert.Equal(HttpStatusCode.OK, resiliation.StatusCode);

            HttpResponseMessage paiementApresResiliation = await client.PostAsJsonAsync(
                "/api/paiements", new
                {
                    contratId = contratId, montant = 1000, datePaiement = "2026-03-05T00:00:00"
                });
            Assert.Equal(HttpStatusCode.BadRequest, paiementApresResiliation.StatusCode);

            HttpResponseMessage suppressionHistorique = await client.DeleteAsync("/api/biens/" + bienId);
            Assert.Equal(HttpStatusCode.BadRequest, suppressionHistorique.StatusCode);

            HttpResponseMessage statistiquesReponse = await client.GetAsync("/api/statistiques");
            Assert.Equal(HttpStatusCode.OK, statistiquesReponse.StatusCode);
            JsonDocument statistiquesJson = JsonDocument.Parse(
                await statistiquesReponse.Content.ReadAsStringAsync());
            Assert.Equal(1, statistiquesJson.RootElement.GetProperty("nombreBiensDisponibles").GetInt32());
            Assert.Equal(150000, statistiquesJson.RootElement.GetProperty("montantTotalPaiements").GetDecimal());
        }
    }
}
