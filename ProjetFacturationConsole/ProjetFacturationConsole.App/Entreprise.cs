namespace ProjetFacturationConsole.App
{
    // Entreprise hérite de Personne : elle a tous les attributs de Personne + siret
    public class Entreprise : Personne
    {
        private string siret;

        public string Siret { get { return siret; } set { siret = value; } }

        // Constructeur
        public Entreprise(int id, string nom, string email, string telephone,
                          string adresse, string ville, string codePostal, string siret)
        {
            this.id = id;
            this.nom = nom;
            this.email = email;
            this.telephone = telephone;
            this.adresse = adresse;
            this.ville = ville;
            this.codePostal = codePostal;
            this.siret = siret;
        }

        // Implémentation de la méthode abstraite héritée de Personne
        public override void AfficherInfos()
        {
            Console.WriteLine($"{id} - {nom} - {email} - {telephone} - {adresse} - {ville} - {codePostal} - {siret}");
        }
    }
}
