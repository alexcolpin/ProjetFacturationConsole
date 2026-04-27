using ProjetFacturationConsole.App;

class Program
{
    static void Main(string[] args)
    {
        // On crée un objet GestionFacturation et on appelle AfficherMenu()
        // Tout le reste se passe dans les méthodes de GestionFacturation
        GestionFacturation gestion = new GestionFacturation();
        gestion.AfficherMenu();
    }
}
