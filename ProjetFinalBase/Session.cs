using ProjetFinalBase;
using System;
using System.Linq;


namespace Golf.dbmlClubs
{

    public static class Session
    {
        // type employe
        public const int Administrateur = 1;
        public const int Direction = 2;
        public const int Proprietaire = 3;
        public const int EmployeClub = 4;
        public const int ProShop = 5;
        public const int Restaurant = 6;
        public const int Professeur = 7;


        // employe connecter actuellement
        public static Employes EmployeConnecte { get; private set; }


        public static bool EstConnecte
        {
            get { return EmployeConnecte != null; }
        }


        public static int Type
        {
            get { return EmployeConnecte.NoTypeEmploye; }
        }

        public static GolfDataContext NouveauContexte()
        {
            return new GolfDataContext();
        }


        // Retourne true si le num et le mot de passe sont bons
        public static bool Connecter(int noEmploye, string motDePasse)
        {
            using (GolfDataContext db = NouveauContexte())
            {
                Employes emp = db.Employes.SingleOrDefault(e => e.No == noEmploye && e.MotDePasse == motDePasse);
                if (emp == null)
                    return false;


                EmployeConnecte = emp;
                return true;
            }
        }


        public static void Deconnecter()
        {
            EmployeConnecte = null;
        }


        // validation du mot de passe : 8 caractères minimum, 1 lettre, 1 chiffre, 1 special
        public static bool MotDePasseValide(string mdp)
        {
            if (string.IsNullOrEmpty(mdp) || mdp.Length < 8)
                return false;
            return mdp.Any(char.IsLetter)
                && mdp.Any(char.IsDigit)
                && mdp.Any(c => !char.IsLetterOrDigit(c));
        }


        // droits d'acces


        public static bool PeutGererEmployes
        {
            get { return Type == Administrateur || Type == Direction; }
        }


        public static bool PeutGererAbonnes   // abonnement, réabonnement, mise à jour
        {
            get { return Type == Administrateur || Type == Proprietaire || Type == EmployeClub; }
        }


        public static bool PeutModifierPrix
        {
            get { return Type == Administrateur || Type == Direction || Type == Proprietaire; }
        }


        public static bool PeutInscrirePartie
        {
            get { return Type == Administrateur || Type == Proprietaire || Type == EmployeClub; }
        }


        public static bool PeutInscrireDepense   // tous sauf employé d'un club
        {
            get { return Type != EmployeClub; }
        }


        public static bool PeutVoirRapportsStats
        {
            get { return Type == Administrateur || Type == Direction || Type == Proprietaire; }
        }
    }
}