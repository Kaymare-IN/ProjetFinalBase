using ProjetFinalBase;
using System;
using System.Linq;


namespace Golf.dbmlClubs
{
    /// <summary>
    /// Garde l'employé connecté et fournit les DataContext et les droits d'accès.
    /// Remplacez Golf.dbml par le nom de votre DataContext
    /// (nom du fichier .dbml + "DataContext").
    /// </summary>
    public static class Session
    {
        // Types d'employé (table TypeEmploye)
        public const int Administrateur = 1;
        public const int Direction = 2;
        public const int Proprietaire = 3;
        public const int EmployeClub = 4;
        public const int ProShop = 5;
        public const int Restaurant = 6;
        public const int Professeur = 7;


        // Employé actuellement connecté (null si personne)
        public static Employes EmployeConnecte { get; private set; }


        public static bool EstConnecte
        {
            get { return EmployeConnecte != null; }
        }


        public static int Type
        {
            get { return EmployeConnecte.NoTypeEmploye; }
        }


        // Crée un nouveau DataContext. Utilisez-en un par formulaire/opération,
        // c'est plus simple pour gérer les conflits d'accès.
        public static GolfDataContext NouveauContexte()
        {
            return new GolfDataContext();
        }


        // Retourne true si le numéro et le mot de passe sont bons.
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


        // Validation du mot de passe : 8 caractères minimum, 1 lettre, 1 chiffre,
        // 1 caractère qui n'est ni une lettre ni un chiffre.
        public static bool MotDePasseValide(string mdp)
        {
            if (string.IsNullOrEmpty(mdp) || mdp.Length < 8)
                return false;
            return mdp.Any(char.IsLetter)
                && mdp.Any(char.IsDigit)
                && mdp.Any(c => !char.IsLetterOrDigit(c));
        }


        // ---------- Droits d'accès par cas d'utilisation ----------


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