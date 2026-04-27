namespace ProjetFacturationConsole.App
{
    // Classe abstraite : elle ne peut pas être instanciée directement
    // Elle sert de modèle commun pour Client et Entreprise
    public abstract class Personne
    {
        // Attributs protégés : accessibles dans cette classe et les classes filles
        protected int id;
        protected string nom;
        protected string email;
        protected string telephone;
        protected string adresse;
        protected string ville;
        protected string codePostal;

        // Propriétés publiques pour accéder aux attributs depuis l'extérieur
        public int Id { get { return id; } set { id = value; } }
        public string Nom { get { return nom; } set { nom = value; } }
        public string Email { get { return email; } set { email = value; } }
        public string Telephone { get { return telephone; } set { telephone = value; } }
        public string Adresse { get { return adresse; } set { adresse = value; } }
        public string Ville { get { return ville; } set { ville = value; } }
        public string CodePostal { get { return codePostal; } set { codePostal = value; } }

        // Méthode abstraite : chaque classe fille DOIT la définir à sa façon
        public abstract void AfficherInfos();
    }
}
