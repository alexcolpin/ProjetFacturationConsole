namespace ProjetFacturationConsole.App
{
    // Une ligne de facture représente un article ou service facturé
    public class LigneFacture
    {
        private string description;
        private int quantite;
        private decimal prixUnitaireHT;
        private decimal tauxTVA;

        public string Description { get { return description; } set { description = value; } }
        public int Quantite { get { return quantite; } set { quantite = value; } }
        public decimal PrixUnitaireHT { get { return prixUnitaireHT; } set { prixUnitaireHT = value; } }
        public decimal TauxTVA { get { return tauxTVA; } set { tauxTVA = value; } }

        // Constructeur
        public LigneFacture(string description, int quantite, decimal prixUnitaireHT, decimal tauxTVA)
        {
            this.description = description;
            this.quantite = quantite;
            this.prixUnitaireHT = prixUnitaireHT;
            this.tauxTVA = tauxTVA;
        }

        // Calcul du total HT : quantité × prix unitaire HT
        public decimal CalculerTotalHT()
        {
            return quantite * prixUnitaireHT;
        }

        // Calcul du montant de TVA : totalHT × taux / 100
        public decimal CalculerMontantTVA()
        {
            return CalculerTotalHT() * tauxTVA / 100;
        }

        // Calcul du total TTC : totalHT + montantTVA
        public decimal CalculerTotalTTC()
        {
            return CalculerTotalHT() + CalculerMontantTVA();
        }
    }
}
