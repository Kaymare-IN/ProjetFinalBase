
using Golf.dbmlClubs;
using ProjetFinalBase;
using System;
using System.Linq;
using System.Transactions;
using System.Windows.Forms;

namespace GolfClubs
{
    public partial class FrmInscriptionDepense : Form
    {
        public FrmInscriptionDepense()
        {
            InitializeComponent();
        }

        private void FrmInscriptionDepense_Load(object sender, EventArgs e)
        {
            if (!Session.EstConnecte || !Session.PeutInscrireDepense)
            {
                MessageBox.Show("Vous n'avez pas le droit d'inscrire une dépense.");
                this.Close();
                return;
            }

            lblDateValeur.Text = DateTime.Today.ToShortDateString();

            ConfigurerTypeService();
            ChargerClients();
        }

        private void ConfigurerTypeService()
        {
            int typeEmploye = Session.EmployeConnecte.NoTypeEmploye;

            if (typeEmploye == Session.ProShop)
            {
                txtTypeService.Text = "Magasin Pro Shop";
                txtTypeService.ReadOnly = true;
            }
            else if (typeEmploye == Session.Restaurant)
            {
                txtTypeService.Text = "Restaurant";
                txtTypeService.ReadOnly = true;
            }
            else if (typeEmploye == Session.Professeur)
            {
                txtTypeService.Text = "Leçon de golf";
                txtTypeService.ReadOnly = true;
            }
            else if (typeEmploye == Session.Administrateur
                || typeEmploye == Session.Direction
                || typeEmploye == Session.Proprietaire)
            {
                txtTypeService.ReadOnly = false;
                txtTypeService.Text = "";
            }
            else
            {
                MessageBox.Show("Ce type d'employé ne peut pas inscrire de dépense.");
                this.Close();
            }
        }

        private void ChargerClients()
        {
            using (GolfDataContext db = Session.NouveauContexte())
            {
                var clients = db.Abonnements
                    .OrderBy(a => a.Nom)
                    .ThenBy(a => a.Prenom)
                    .Select(a => new
                    {
                        a.Id,
                        Affichage = a.Id + " - " + a.Prenom + " " + a.Nom
                    })
                    .ToList();

                cboClient.DataSource = clients;
                cboClient.DisplayMember = "Affichage";
                cboClient.ValueMember = "Id";
                cboClient.SelectedIndex = -1;
            }
        }

        private void btnEnregistrer_Click(object sender, EventArgs e)
        {
            if (!Session.EstConnecte || !Session.PeutInscrireDepense)
            {
                MessageBox.Show("Vous n'avez pas le droit d'inscrire une dépense.");
                return;
            }

            if (cboClient.SelectedIndex == -1)
            {
                MessageBox.Show("Veuillez sélectionner un client.");
                return;
            }

            if (nudMontant.Value <= 0 || nudMontant.Value > 1000)
            {
                MessageBox.Show("Le montant doit être supérieur à 0 et inférieur ou égal à 1000,00 $.");
                return;
            }

            string typeService = txtTypeService.Text.Trim();

            if (string.IsNullOrWhiteSpace(typeService))
            {
                MessageBox.Show("Veuillez entrer un type de service.");
                txtTypeService.Focus();
                return;
            }

            string idAbonnement = cboClient.SelectedValue.ToString();
            int noEmploye = Session.EmployeConnecte.No;
            DateTime dateDepense = DateTime.Today;
            decimal montant = nudMontant.Value;
            string remarque = string.IsNullOrWhiteSpace(txtRemarque.Text)
                ? null
                : txtRemarque.Text.Trim();

            string nomAbonne;
            string nomEmploye;
            decimal totalDepenses;
            decimal depensesObligatoires;
            int annee = dateDepense.Year;

            try
            {
                using (TransactionScope transaction = new TransactionScope(
                    TransactionScopeOption.Required,
                    new TransactionOptions
                    {
                        IsolationLevel = System.Transactions.IsolationLevel.Serializable
                    }))
                {
                    using (GolfDataContext db = Session.NouveauContexte())
                    {
                        var abonnement = db.Abonnements
                            .SingleOrDefault(a => a.Id == idAbonnement);

                        if (abonnement == null)
                        {
                            MessageBox.Show("L'abonnement sélectionné est introuvable.");
                            return;
                        }

                        nomAbonne = abonnement.Prenom + " " + abonnement.Nom;

                        var employe = db.Employes
                            .SingleOrDefault(emp => emp.No == noEmploye);

                        if (employe == null)
                        {
                            MessageBox.Show("L'employé connecté est introuvable.");
                            return;
                        }

                        nomEmploye = employe.Prenom + " " + employe.Nom;

                        // cherche le service
                        var service = db.Services.FirstOrDefault(s =>
                            s.NoEmploye == noEmploye
                            && s.TypeService == typeService);

                        // creer le service si null
                        if (service == null)
                        {
                            int prochainNoService = db.Services.Any()
                                ? db.Services.Max(s => s.No) + 1
                                : 1;

                            service = new Services();
                            service.No = prochainNoService;
                            service.TypeService = typeService;
                            service.NoEmploye = noEmploye;
                            service.Remarque = null;

                            db.Services.InsertOnSubmit(service);
                        }

                        // calculer le prochain num de depense
                        int prochainNoDepense = db.Depenses.Any()
                            ? db.Depenses.Max(d => d.No) + 1
                            : 1;

                        // creer la depense
                        Depenses depense = new Depenses();
                        depense.No = prochainNoDepense;
                        depense.IdAbonnement = idAbonnement;
                        depense.DateDepense = dateDepense;
                        depense.Montant = montant;
                        depense.NoService = service.No;
                        depense.Remarque = remarque;

                        db.Depenses.InsertOnSubmit(depense);

                        // sauvegarder
                        db.SubmitChanges();

                        // Montant pour l'annee
                        var prix = db.PrixDepensesAbonnements.SingleOrDefault(p =>
                            p.NoTypeAbonnement == abonnement.NoTypeAbonnement
                            && p.Annee == annee);

                        if (prix == null)
                        {
                            throw new Exception(
                                "Aucun montant obligatoire n'est configuré pour ce type d'abonnement en "
                                + annee + ".");
                        }

                        depensesObligatoires = prix.DepensesObligatoires;

                        // depense de labonne pour l'annee
                        totalDepenses = db.Depenses
                            .Where(d => d.IdAbonnement == idAbonnement
                                && d.DateDepense.Year == annee)
                            .Sum(d => (decimal?)d.Montant) ?? 0m;
                    }

                    transaction.Complete();
                }

                // frm info 
                FrmInformationDepense frm = new FrmInformationDepense(
                    nomAbonne,
                    dateDepense,
                    montant,
                    typeService,
                    nomEmploye,
                    totalDepenses,
                    depensesObligatoires);

                frm.ShowDialog();

                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "La dépense n'a pas pu être enregistrée.\n\n" + ex.Message,
                    "Erreur",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
