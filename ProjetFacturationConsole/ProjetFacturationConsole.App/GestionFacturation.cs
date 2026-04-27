using System.Text.Json;

namespace ProjetFacturationConsole.App
{
    // Classe principale qui gère toute l'application
    public class GestionFacturation
    {
        // Listes pour stocker les données en mémoire
        private List<Client> clients;
        private List<Entreprise> entreprises;

        // Dictionnaires pour retrouver rapidement un client ou une entreprise par son id
        private Dictionary<int, Client> dictionnaireClients;
        private Dictionary<int, Entreprise> dictionnaireEntreprises;

        // Compteur pour numéroter les factures
        private int compteurFacture;

        // Constructeur : initialise les collections vides
        public GestionFacturation()
        {
            clients = new List<Client>();
            entreprises = new List<Entreprise>();
            dictionnaireClients = new Dictionary<int, Client>();
            dictionnaireEntreprises = new Dictionary<int, Entreprise>();
            compteurFacture = 1;
        }

        // ========================
        // MENU PRINCIPAL
        // ========================

        public void AfficherMenu()
        {
            bool continuer = true;

            while (continuer)
            {
                Console.WriteLine();
                Console.WriteLine("=== MENU PRINCIPAL ===");
                Console.WriteLine("1 - Importer les clients depuis le CSV");
                Console.WriteLine("2 - Importer les entreprises depuis le CSV");
                Console.WriteLine("3 - Afficher les clients");
                Console.WriteLine("4 - Afficher les entreprises");
                Console.WriteLine("5 - Créer une facture");
                Console.WriteLine("6 - Afficher le carnet de contacts");
                Console.WriteLine("0 - Quitter");
                Console.Write("Votre choix : ");

                string choix = Console.ReadLine();

                switch (choix)
                {
                    case "1":
                        ImporterClientsDepuisCsv();
                        break;
                    case "2":
                        ImporterEntreprisesDepuisCsv();
                        break;
                    case "3":
                        AfficherClients();
                        break;
                    case "4":
                        AfficherEntreprises();
                        break;
                    case "5":
                        CreerFacture();
                        break;
                    case "6":
                        AfficherCarnetContacts();
                        break;
                    case "0":
                        continuer = false;
                        Console.WriteLine("Au revoir !");
                        break;
                    default:
                        Console.WriteLine("Option invalide. Veuillez choisir entre 0 et 6.");
                        break;
                }
            }
        }

        // ========================
        // IMPORT CSV
        // ========================

        public void ImporterClientsDepuisCsv()
        {
            string cheminFichier = "clients.csv";

            // Vérifie que le fichier existe
            if (!File.Exists(cheminFichier))
            {
                Console.WriteLine($"Erreur : le fichier {cheminFichier} est introuvable.");
                return;
            }

            try
            {
                // Vide les listes avant d'importer
                clients.Clear();
                dictionnaireClients.Clear();

                // Lit toutes les lignes du fichier
                string[] lignes = File.ReadAllLines(cheminFichier);

                // On commence à 1 pour ignorer la ligne d'en-tête
                for (int i = 1; i < lignes.Length; i++)
                {
                    string ligne = lignes[i];

                    // Ignore les lignes vides
                    if (string.IsNullOrWhiteSpace(ligne)) continue;

                    // Découpe la ligne selon le séparateur ";"
                    string[] colonnes = ligne.Split(';');

                    int id = int.Parse(colonnes[0]);
                    string nom = colonnes[1];
                    string email = colonnes[2];
                    string telephone = colonnes[3];
                    string adresse = colonnes[4];
                    string ville = colonnes[5];
                    string codePostal = colonnes[6];

                    // Conversion de la date avec gestion d'exception
                    DateTime dateInscription;
                    if (!DateTime.TryParseExact(colonnes[7], "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out dateInscription))
                    {
                        throw new Exception($"Date invalide pour le client {nom} : {colonnes[7]}");
                    }

                    // Crée l'objet Client (le constructeur valide la date)
                    Client client = new Client(id, nom, email, telephone, adresse, ville, codePostal, dateInscription);

                    // Ajoute dans la liste et le dictionnaire
                    clients.Add(client);
                    dictionnaireClients[id] = client;
                }

                Console.WriteLine($"{clients.Count} client(s) importé(s) avec succès.");

                // Génère automatiquement le fichier JSON
                GenererJsonClients();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors de l'import des clients : {ex.Message}");
            }
        }

        public void ImporterEntreprisesDepuisCsv()
        {
            string cheminFichier = "entreprises.csv";

            if (!File.Exists(cheminFichier))
            {
                Console.WriteLine($"Erreur : le fichier {cheminFichier} est introuvable.");
                return;
            }

            try
            {
                entreprises.Clear();
                dictionnaireEntreprises.Clear();

                string[] lignes = File.ReadAllLines(cheminFichier);

                for (int i = 1; i < lignes.Length; i++)
                {
                    string ligne = lignes[i];
                    if (string.IsNullOrWhiteSpace(ligne)) continue;

                    string[] colonnes = ligne.Split(';');

                    int id = int.Parse(colonnes[0]);
                    string nom = colonnes[1];
                    string email = colonnes[2];
                    string telephone = colonnes[3];
                    string adresse = colonnes[4];
                    string ville = colonnes[5];
                    string codePostal = colonnes[6];
                    string siret = colonnes[7];

                    Entreprise entreprise = new Entreprise(id, nom, email, telephone, adresse, ville, codePostal, siret);

                    entreprises.Add(entreprise);
                    dictionnaireEntreprises[id] = entreprise;
                }

                Console.WriteLine($"{entreprises.Count} entreprise(s) importée(s) avec succès.");

                GenererJsonEntreprises();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors de l'import des entreprises : {ex.Message}");
            }
        }

        // ========================
        // GÉNÉRATION JSON
        // ========================

        private void GenererJsonClients()
        {
            try
            {
                // Crée une structure simple pour la sérialisation JSON
                var donnees = new List<object>();
                foreach (Client c in clients)
                {
                    donnees.Add(new
                    {
                        id = c.Id,
                        nom = c.Nom,
                        email = c.Email,
                        telephone = c.Telephone,
                        adresse = c.Adresse,
                        ville = c.Ville,
                        codePostal = c.CodePostal,
                        dateInscription = c.DateInscription.ToString("dd/MM/yyyy")
                    });
                }

                string json = JsonSerializer.Serialize(donnees, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText("clients.json", json);
                Console.WriteLine("Fichier clients.json généré.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors de la génération du JSON clients : {ex.Message}");
            }
        }

        private void GenererJsonEntreprises()
        {
            try
            {
                var donnees = new List<object>();
                foreach (Entreprise e in entreprises)
                {
                    donnees.Add(new
                    {
                        id = e.Id,
                        nom = e.Nom,
                        email = e.Email,
                        telephone = e.Telephone,
                        adresse = e.Adresse,
                        ville = e.Ville,
                        codePostal = e.CodePostal,
                        siret = e.Siret
                    });
                }

                string json = JsonSerializer.Serialize(donnees, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText("entreprises.json", json);
                Console.WriteLine("Fichier entreprises.json généré.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors de la génération du JSON entreprises : {ex.Message}");
            }
        }

        // ========================
        // CHARGEMENT JSON
        // ========================

        public void ChargerClientsDepuisJson()
        {
            string cheminFichier = "clients.json";

            if (!File.Exists(cheminFichier))
            {
                Console.WriteLine("Aucun fichier clients.json trouvé. Veuillez d'abord importer depuis le CSV.");
                return;
            }

            try
            {
                clients.Clear();
                dictionnaireClients.Clear();

                string json = File.ReadAllText(cheminFichier);
                // Désérialise en liste de JsonElement pour lire les champs manuellement
                List<JsonElement> elements = JsonSerializer.Deserialize<List<JsonElement>>(json);

                foreach (JsonElement el in elements)
                {
                    int id = el.GetProperty("id").GetInt32();
                    string nom = el.GetProperty("nom").GetString();
                    string email = el.GetProperty("email").GetString();
                    string telephone = el.GetProperty("telephone").GetString();
                    string adresse = el.GetProperty("adresse").GetString();
                    string ville = el.GetProperty("ville").GetString();
                    string codePostal = el.GetProperty("codePostal").GetString();
                    string dateStr = el.GetProperty("dateInscription").GetString();
                    DateTime date = DateTime.ParseExact(dateStr, "dd/MM/yyyy", null);

                    Client c = new Client(id, nom, email, telephone, adresse, ville, codePostal, date);
                    clients.Add(c);
                    dictionnaireClients[id] = c;
                }

                Console.WriteLine($"{clients.Count} client(s) chargé(s) depuis le JSON.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors du chargement des clients JSON : {ex.Message}");
            }
        }

        public void ChargerEntreprisesDepuisJson()
        {
            string cheminFichier = "entreprises.json";

            if (!File.Exists(cheminFichier))
            {
                Console.WriteLine("Aucun fichier entreprises.json trouvé. Veuillez d'abord importer depuis le CSV.");
                return;
            }

            try
            {
                entreprises.Clear();
                dictionnaireEntreprises.Clear();

                string json = File.ReadAllText(cheminFichier);
                List<JsonElement> elements = JsonSerializer.Deserialize<List<JsonElement>>(json);

                foreach (JsonElement el in elements)
                {
                    int id = el.GetProperty("id").GetInt32();
                    string nom = el.GetProperty("nom").GetString();
                    string email = el.GetProperty("email").GetString();
                    string telephone = el.GetProperty("telephone").GetString();
                    string adresse = el.GetProperty("adresse").GetString();
                    string ville = el.GetProperty("ville").GetString();
                    string codePostal = el.GetProperty("codePostal").GetString();
                    string siret = el.GetProperty("siret").GetString();

                    Entreprise e = new Entreprise(id, nom, email, telephone, adresse, ville, codePostal, siret);
                    entreprises.Add(e);
                    dictionnaireEntreprises[id] = e;
                }

                Console.WriteLine($"{entreprises.Count} entreprise(s) chargée(s) depuis le JSON.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors du chargement des entreprises JSON : {ex.Message}");
            }
        }

        // ========================
        // AFFICHAGE
        // ========================

        public void AfficherClients()
        {
            // Si la liste est vide, on essaie de charger depuis le JSON
            if (clients.Count == 0)
            {
                ChargerClientsDepuisJson();
            }

            if (clients.Count == 0)
            {
                Console.WriteLine("Aucun client à afficher.");
                return;
            }

            Console.WriteLine("=== LISTE DES CLIENTS ===");
            foreach (Client c in clients)
            {
                Console.WriteLine($"{c.Id} - {c.Nom}");
            }
        }

        public void AfficherEntreprises()
        {
            if (entreprises.Count == 0)
            {
                ChargerEntreprisesDepuisJson();
            }

            if (entreprises.Count == 0)
            {
                Console.WriteLine("Aucune entreprise à afficher.");
                return;
            }

            Console.WriteLine("=== LISTE DES ENTREPRISES ===");
            foreach (Entreprise e in entreprises)
            {
                Console.WriteLine($"{e.Id} - {e.Nom}");
            }
        }

        // ========================
        // CRÉATION DE FACTURE
        // ========================

        public void CreerFacture()
        {
            // Vérifie et charge les données si nécessaire
            if (clients.Count == 0) ChargerClientsDepuisJson();
            if (entreprises.Count == 0) ChargerEntreprisesDepuisJson();

            if (clients.Count == 0 || entreprises.Count == 0)
            {
                Console.WriteLine("Impossible de créer une facture : clients ou entreprises manquants.");
                return;
            }

            try
            {
                // Affiche les entreprises disponibles
                Console.WriteLine("=== ENTREPRISES DISPONIBLES ===");
                foreach (Entreprise e in entreprises)
                {
                    Console.WriteLine($"{e.Id} - {e.Nom}");
                }

                Console.Write("Entrez l'identifiant de l'entreprise : ");
                int idEntreprise;
                if (!int.TryParse(Console.ReadLine(), out idEntreprise) || !dictionnaireEntreprises.ContainsKey(idEntreprise))
                {
                    Console.WriteLine("Identifiant d'entreprise invalide.");
                    return;
                }
                Entreprise entreprise = dictionnaireEntreprises[idEntreprise];

                // Affiche les clients disponibles
                Console.WriteLine("=== CLIENTS DISPONIBLES ===");
                foreach (Client c in clients)
                {
                    Console.WriteLine($"{c.Id} - {c.Nom}");
                }

                Console.Write("Entrez l'identifiant du client : ");
                int idClient;
                if (!int.TryParse(Console.ReadLine(), out idClient) || !dictionnaireClients.ContainsKey(idClient))
                {
                    Console.WriteLine("Identifiant de client invalide.");
                    return;
                }
                Client client = dictionnaireClients[idClient];

                // Demande la date d'émission
                Console.Write("Date d'émission (dd/MM/yyyy) : ");
                string dateStr = Console.ReadLine();
                DateTime dateEmission;
                if (!DateTime.TryParseExact(dateStr, "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out dateEmission))
                {
                    throw new Exception("Date invalide. Format attendu : dd/MM/yyyy");
                }

                // Crée le numéro de facture
                string numero = $"F{DateTime.Today.Year}-{compteurFacture:D3}";
                compteurFacture++;

                // Crée la facture
                Facture facture = new Facture(numero, dateEmission, entreprise, client);

                // Saisie des lignes de facture (minimum 2)
                int nombreLignes = 0;
                bool ajouterLigne = true;

                while (ajouterLigne || nombreLignes < 2)
                {
                    Console.WriteLine($"\n--- Saisie de la ligne {nombreLignes + 1} ---");
                    if (nombreLignes < 2)
                    {
                        Console.WriteLine("(Minimum 2 lignes requises)");
                    }

                    Console.Write("Description : ");
                    string description = Console.ReadLine();

                    Console.Write("Quantité : ");
                    int quantite;
                    if (!int.TryParse(Console.ReadLine(), out quantite) || quantite <= 0)
                    {
                        throw new Exception("Quantité invalide. Elle doit être un entier positif.");
                    }

                    Console.Write("Prix unitaire HT : ");
                    decimal prix;
                    if (!decimal.TryParse(Console.ReadLine(), out prix) || prix < 0)
                    {
                        throw new Exception("Prix invalide. Il doit être un nombre positif.");
                    }

                    Console.Write("Taux de TVA (%) : ");
                    decimal tva;
                    if (!decimal.TryParse(Console.ReadLine(), out tva) || tva < 0)
                    {
                        throw new Exception("Taux de TVA invalide. Il doit être un nombre positif.");
                    }

                    LigneFacture ligne = new LigneFacture(description, quantite, prix, tva);
                    facture.AjouterLigne(ligne);
                    nombreLignes++;

                    if (nombreLignes >= 2)
                    {
                        Console.Write("Voulez-vous ajouter une autre ligne ? (oui/non) : ");
                        string reponse = Console.ReadLine().Trim().ToLower();
                        ajouterLigne = (reponse == "oui");
                    }
                }

                // Affiche la facture
                Console.WriteLine("\n=== APERÇU DE LA FACTURE ===");
                facture.AfficherFacture();

                // Demande confirmation pour générer le fichier
                Console.Write("Confirmer la génération du fichier texte ? (oui/non) : ");
                string confirmation = Console.ReadLine().Trim().ToLower();
                if (confirmation == "oui")
                {
                    GenererFichierTexteFacture(facture);
                }
                else
                {
                    Console.WriteLine("Génération du fichier annulée.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors de la création de la facture : {ex.Message}");
            }
        }

        // ========================
        // GÉNÉRATION FICHIER TEXTE
        // ========================

        public void GenererFichierTexteFacture(Facture facture)
        {
            try
            {
                string nomFichier = $"facture_{facture.Numero}.txt";
                string texte = facture.ObtenirTexteFacture();
                File.WriteAllText(nomFichier, texte);
                Console.WriteLine($"Fichier texte généré : {nomFichier}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors de la génération du fichier texte : {ex.Message}");
            }
        }

        // ========================
        // CARNET DE CONTACTS
        // ========================

        public void AfficherCarnetContacts()
        {
            if (clients.Count == 0) ChargerClientsDepuisJson();
            if (entreprises.Count == 0) ChargerEntreprisesDepuisJson();

            // Crée une liste de Personne qui contient clients ET entreprises
            // Possible grâce à l'héritage : Client et Entreprise sont des Personne
            List<Personne> contacts = new List<Personne>();

            foreach (Client c in clients)
            {
                contacts.Add(c);
            }
            foreach (Entreprise e in entreprises)
            {
                contacts.Add(e);
            }

            if (contacts.Count == 0)
            {
                Console.WriteLine("Le carnet de contacts est vide.");
                return;
            }

            Console.WriteLine("=== CARNET DE CONTACTS ===");
            // Appelle AfficherInfos() sur chaque élément
            // C# appelle automatiquement la bonne version selon le type réel de l'objet (polymorphisme)
            foreach (Personne p in contacts)
            {
                p.AfficherInfos();
            }
        }
    }
}
