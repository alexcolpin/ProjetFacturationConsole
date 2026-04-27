using System.Text;

namespace ProjetFacturationConsole.App
{
    // Facture hérite de DocumentCommercial
    public class Facture : DocumentCommercial
    {
        private string numero;
        private DateTime dateEmission;
        private DateTime dateEcheance;
        private string statut;
        private Entreprise entreprise;
        private Client client;

        public string Numero { get { return numero; } set { numero = value; } }
        public DateTime DateEmission { get { return dateEmission; } set { dateEmission = value; } }
        public DateTime DateEcheance { get { return dateEcheance; } }
        public string Statut { get { return statut; } set { statut = value; } }
        public Entreprise Entreprise { get { return entreprise; } set { entreprise = value; } }
        public Client Client { get { return client; } set { client = value; } }
        public List<LigneFacture> Lignes { get { return lignes; } }

        // Constructeur
        public Facture(string numero, DateTime dateEmission, Entreprise entreprise, Client client)
        {
            this.numero = numero;
            this.dateEmission = dateEmission;
            // La date d'échéance est automatiquement calculée = date d'émission + 30 jours
            this.dateEcheance = dateEmission.AddDays(30);
            this.statut = "Brouillon";
            this.entreprise = entreprise;
            this.client = client;
        }

        // Construit le texte complet de la facture avec StringBuilder
        // Cette méthode est utilisée à la fois pour l'affichage et la génération de fichier
        protected override string ConstruireTexteFacture()
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("FACTURE");
            sb.AppendLine($"Numéro : {numero}");
            sb.AppendLine($"Date d'émission : {dateEmission:dd/MM/yyyy}");
            sb.AppendLine($"Date d'échéance : {dateEcheance:dd/MM/yyyy}");
            sb.AppendLine($"Statut : {statut}");

            sb.AppendLine("Entreprise :");
            sb.AppendLine($"{entreprise.Id} - {entreprise.Nom} - {entreprise.Email} - {entreprise.Telephone} - {entreprise.Adresse} - {entreprise.Ville} - {entreprise.CodePostal} - {entreprise.Siret}");

            sb.AppendLine("Client :");
            sb.AppendLine($"{client.Id} - {client.Nom} - {client.Email} - {client.Telephone} - {client.Adresse} - {client.Ville} - {client.CodePostal} - {client.DateInscription:dd/MM/yyyy}");

            sb.AppendLine("Lignes :");
            int numero = 1;
            foreach (LigneFacture ligne in lignes)
            {
                sb.AppendLine($"{numero}. {ligne.Description} - Qté : {ligne.Quantite} - PU HT : {ligne.PrixUnitaireHT} - TVA : {ligne.TauxTVA} - Total HT : {ligne.CalculerTotalHT()} - Total TTC : {ligne.CalculerTotalTTC()}");
                numero++;
            }

            sb.AppendLine($"Total HT : {CalculerTotalHT()}");
            sb.AppendLine($"Total TVA : {CalculerTotalTVA()}");
            sb.AppendLine($"Total TTC : {CalculerTotalTTC()}");

            return sb.ToString();
        }

        // Affiche la facture dans la console
        public override void AfficherFacture()
        {
            Console.WriteLine(ConstruireTexteFacture());
        }

        // Retourne le texte pour pouvoir l'écrire dans un fichier
        public string ObtenirTexteFacture()
        {
            return ConstruireTexteFacture();
        }
    }
}
