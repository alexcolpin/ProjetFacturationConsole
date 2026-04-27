using System.Text;

namespace ProjetFacturationConsole.App
{
    // Classe abstraite représentant un document commercial (facture, devis, etc.)
    public abstract class DocumentCommercial
    {
        // Liste des lignes de facture (protected = accessible dans les classes filles)
        protected List<LigneFacture> lignes;

        // Constructeur : initialise la liste vide
        public DocumentCommercial()
        {
            lignes = new List<LigneFacture>();
        }

        // Ajoute une ligne à la liste
        public void AjouterLigne(LigneFacture ligne)
        {
            lignes.Add(ligne);
        }

        // Calcule la somme de tous les totaux HT
        public decimal CalculerTotalHT()
        {
            decimal total = 0;
            foreach (LigneFacture ligne in lignes)
            {
                total += ligne.CalculerTotalHT();
            }
            return total;
        }

        // Calcule la somme de toutes les TVA
        public decimal CalculerTotalTVA()
        {
            decimal total = 0;
            foreach (LigneFacture ligne in lignes)
            {
                total += ligne.CalculerMontantTVA();
            }
            return total;
        }

        // Calcule la somme de tous les totaux TTC
        public decimal CalculerTotalTTC()
        {
            decimal total = 0;
            foreach (LigneFacture ligne in lignes)
            {
                total += ligne.CalculerTotalTTC();
            }
            return total;
        }

        // Méthode abstraite : chaque document doit définir son propre affichage
        public abstract void AfficherFacture();

        // Méthode utilitaire : construit le texte complet de la facture
        // Elle est utilisée par AfficherFacture() ET par GenererFichierTexteFacture()
        // pour éviter de répéter le même code deux fois
        protected abstract string ConstruireTexteFacture();
    }
}
