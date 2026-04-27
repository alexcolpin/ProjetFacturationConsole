namespace ProjetFacturationConsole.App
{
    // Client hérite de Personne : il a tous les attributs de Personne + dateInscription
    public class Client : Personne
    {
        private DateTime dateInscription;

        public DateTime DateInscription
        {
            get { return dateInscription; }
            set
            {
                // Validation : la date d'inscription ne peut pas être dans le futur
                if (value > DateTime.Today)
                {
                    throw new Exception("La date d'inscription ne peut pas être supérieure à la date du jour.");
                }
                dateInscription = value;
            }
        }

        // Constructeur : appelé quand on crée un objet Client
        public Client(int id, string nom, string email, string telephone,
                      string adresse, string ville, string codePostal, DateTime dateInscription)
        {
            this.id = id;
            this.nom = nom;
            this.email = email;
            this.telephone = telephone;
            this.adresse = adresse;
            this.ville = ville;
            this.codePostal = codePostal;
            this.DateInscription = dateInscription; // utilise la propriété pour déclencher la validation
        }

        // Implémentation de la méthode abstraite héritée de Personne
        public override void AfficherInfos()
        {
            Console.WriteLine($"{id} - {nom} - {email} - {telephone} - {adresse} - {ville} - {codePostal} - {dateInscription:dd/MM/yyyy}");
        }
    }
}
