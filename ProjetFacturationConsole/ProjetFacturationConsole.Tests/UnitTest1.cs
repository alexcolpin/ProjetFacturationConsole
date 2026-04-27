using Microsoft.VisualStudio.TestTools.UnitTesting;
using ProjetFacturationConsole.App;

namespace ProjetFacturationConsole.Tests
{
    [TestClass]
    public class UnitTest1
    {
        // ========================
        // TEST 1 : CalculerTotalHT d'une ligne
        // ========================
        [TestMethod]
        public void TestCalculerTotalHT_LigneFacture()
        {
            // ARRANGE : on prépare les données de test
            LigneFacture ligne = new LigneFacture("Développement", 3, 100m, 20m);

            // ACT : on appelle la méthode à tester
            decimal totalHT = ligne.CalculerTotalHT();

            // ASSERT : on vérifie que le résultat est correct
            // 3 × 100 = 300
            Assert.AreEqual(300m, totalHT);
        }

        // ========================
        // TEST 2 : CalculerTotalTTC d'une ligne
        // ========================
        [TestMethod]
        public void TestCalculerTotalTTC_LigneFacture()
        {
            // ARRANGE
            LigneFacture ligne = new LigneFacture("Maintenance", 2, 50m, 20m);

            // ACT
            decimal totalTTC = ligne.CalculerTotalTTC();

            // ASSERT
            // Total HT = 2 × 50 = 100
            // TVA = 100 × 20 / 100 = 20
            // Total TTC = 100 + 20 = 120
            Assert.AreEqual(120m, totalTTC);
        }

        // ========================
        // TEST 3 : CalculerTotalTTC d'une facture avec plusieurs lignes
        // ========================
        [TestMethod]
        public void TestCalculerTotalTTC_Facture()
        {
            // ARRANGE : on crée une facture avec des données de test
            Client client = new Client(1, "Test Client", "test@test.fr", "0600000000",
                                       "1 rue Test", "Ville", "00000", new DateTime(2024, 1, 1));
            Entreprise entreprise = new Entreprise(1, "Test Corp", "corp@test.fr", "0300000000",
                                                   "2 rue Corp", "Ville", "00000", "12345678900000");
            Facture facture = new Facture("F2026-001", new DateTime(2026, 5, 15), entreprise, client);

            // Ligne 1 : 2 × 150 = 300 HT, TVA 20% = 60, TTC = 360
            facture.AjouterLigne(new LigneFacture("Développement", 2, 150m, 20m));
            // Ligne 2 : 1 × 80 = 80 HT, TVA 10% = 8, TTC = 88
            facture.AjouterLigne(new LigneFacture("Maintenance", 1, 80m, 10m));

            // ACT
            decimal totalTTC = facture.CalculerTotalTTC();

            // ASSERT
            // Total TTC = 360 + 88 = 448
            Assert.AreEqual(448m, totalTTC);
        }
    }
}
