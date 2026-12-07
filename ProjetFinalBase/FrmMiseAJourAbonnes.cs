using Golf.dbmlClubs;
using ProjetFinalBase;
using System;
using System.Collections.Generic;
using System.Data.Linq;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace GolfClubs
{
    public partial class FrmMiseAJourAbonnes : Form
    {
        // IMPORTANT : contrairement à FrmEmployeAjout, le DataContext n'est PAS dans un using.
        // Il doit vivre aussi longtemps que le formulaire, car c'est lui qui suit (track)
        // toutes les modifications faites directement dans les DataGridView.
        private GolfDataContext db;

        private class SexeItem
        {
            public char Code { get; set; }
            public string Texte { get; set; }
        }

        public FrmMiseAJourAbonnes()
        {
            InitializeComponent();

            // Tous les événements sont branchés ici : ne pas les rebrancher dans le concepteur.
            Load += FrmMiseAJourAbonnes_Load;
            FormClosing += FrmMiseAJourAbonnes_FormClosing;
            btnEnregistrer.Click += btnEnregistrer_Click;
            btnFermer.Click += (s, e) => Close();
            btnFermer.CausesValidation = false; // pouvoir fermer même si une cellule est invalide

            foreach (DataGridView dgv in new[] { dvgAbonnes, dvgDependants })
            {
                dgv.CellFormatting += Grille_CellFormatting;
                dgv.CellParsing += Grille_CellParsing;
                dgv.CellValidating += Grille_CellValidating;
                dgv.DataError += Grille_DataError;
            }
        }

        // ------------------------------------------------------------------ Chargement

        private void FrmMiseAJourAbonnes_Load(object sender, EventArgs e)
        {
            try
            {
                db = Session.NouveauContexte();
                ConfigurerGrilleAbonnes();
                ConfigurerGrilleDependants();

                // Liaison de données : des ENTITÉS (pas un select new {...}) => modifiables et suivies.
                bsAbonnes.DataSource = db.Abonnements.OrderBy(a => a.Id);
                // Maître-détail : la propriété d'association "Dependants" générée par le .dbml.
                bsDependants.DataSource = bsAbonnes;
                bsDependants.DataMember = "Dependants";

                dvgAbonnes.DataSource = bsAbonnes;
                dvgDependants.DataSource = bsDependants;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du chargement :\n" + ex.Message);
                Close();
            }
        }

        private static List<SexeItem> ListeSexes()
        {
            return new List<SexeItem>
            {
                new SexeItem { Code = 'H', Texte = "Homme" },
                new SexeItem { Code = 'F', Texte = "Femme" }
            };
        }

        private static DataGridViewTextBoxColumn Texte(string propriete, string entete, bool lectureSeule = false)
        {
            return new DataGridViewTextBoxColumn
            {
                Name = propriete,
                DataPropertyName = propriete,
                HeaderText = entete,
                ReadOnly = lectureSeule
            };
        }

        private static DataGridViewComboBoxColumn Combo(string propriete, string entete, object source,
                                                        string valeur, string affichage, bool lectureSeule = false)
        {
            return new DataGridViewComboBoxColumn
            {
                Name = propriete,
                DataPropertyName = propriete,
                HeaderText = entete,
                DataSource = source,
                ValueMember = valeur,
                DisplayMember = affichage,
                ReadOnly = lectureSeule,
                DisplayStyle = lectureSeule ? DataGridViewComboBoxDisplayStyle.Nothing
                                            : DataGridViewComboBoxDisplayStyle.DropDownButton
            };
        }

        // Colonnes créées à la main (AutoGenerateColumns = false) :
        //  - on contrôle l'ordre, les en-têtes et les colonnes en lecture seule;
        //  - on évite les colonnes d'association (Provinces, TypesAbonnement...) qu'ajouterait la génération
        //    automatique. Lire ces associations dans la grille, puis changer IdProvince, provoque une
        //    ForeignKeyReferenceAlreadyHasValueException.
        private void ConfigurerGrilleAbonnes()
        {
            dvgAbonnes.AutoGenerateColumns = false;
            dvgAbonnes.AllowUserToAddRows = false;     // pas d'ajout ici
            dvgAbonnes.AllowUserToDeleteRows = false;  // on ne peut pas supprimer un abonné
            dvgAbonnes.MultiSelect = false;
            dvgAbonnes.Columns.Clear();
            dvgAbonnes.Columns.AddRange(
                Texte("Id", "Id", true),
                Texte("DateAbonnement", "Date d'abonnement", true),
                Texte("Nom", "Nom", true),
                Texte("Prenom", "Prénom"),
                Combo("Sexe", "Sexe", ListeSexes(), "Code", "Texte"),
                Texte("DateNaissance", "Date de naissance", true),
                Texte("NoCivique", "No civique"),
                Texte("Rue", "Rue"),
                Texte("Ville", "Ville"),
                Combo("IdProvince", "Province", db.Provinces.OrderBy(p => p.Nom).ToList(), "Id", "Nom"),
                Texte("CodePostal", "Code postal"),
                Texte("Telephone", "Téléphone"),
                Texte("Cellulaire", "Cellulaire"),
                Texte("Courriel", "Courriel"),
                Combo("NoTypeAbonnement", "Type d'abonnement",
                      db.TypesAbonnement.OrderBy(t => t.No).ToList(), "No", "Description", true),
                Texte("Remarque", "Remarque"));

            dvgAbonnes.Columns["DateAbonnement"].DefaultCellStyle.Format = "yyyy-MM-dd";
            dvgAbonnes.Columns["DateNaissance"].DefaultCellStyle.Format = "yyyy-MM-dd";
            dvgAbonnes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
        }

        private void ConfigurerGrilleDependants()
        {
            dvgDependants.AutoGenerateColumns = false;
            dvgDependants.AllowUserToAddRows = false;
            dvgDependants.AllowUserToDeleteRows = false;
            dvgDependants.Columns.Clear();
            dvgDependants.Columns.AddRange(
                Texte("Id", "Id", true),
                Texte("IdAbonnement", "Id abonnement", true),
                Texte("Nom", "Nom"),                       // le dépendant PEUT changer de nom
                Texte("Prenom", "Prénom"),
                Combo("Sexe", "Sexe", ListeSexes(), "Code", "Texte"),
                Texte("DateNaissance", "Date de naissance", true),
                Texte("Remarque", "Remarque"));

            dvgDependants.Columns["DateNaissance"].DefaultCellStyle.Format = "yyyy-MM-dd";
            dvgDependants.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
        }

        // ------------------------------------------------------------------ Affichage / saisie dans la grille

        private static string NomColonne(object sender, int index)
        {
            return ((DataGridView)sender).Columns[index].Name;
        }

        // BD -> écran : 5142362946 devient (514)236-2946, H1H1H1 devient H1H 1H1
        private void Grille_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            string valeur = e.Value as string;
            if (valeur == null) return;
            string col = NomColonne(sender, e.ColumnIndex);

            if ((col == "Telephone" || col == "Cellulaire") && valeur.Length == 10)
            {
                e.Value = "(" + valeur.Substring(0, 3) + ")" + valeur.Substring(3, 3) + "-" + valeur.Substring(6, 4);
                e.FormattingApplied = true;
            }
            else if (col == "CodePostal" && valeur.Length == 6)
            {
                e.Value = valeur.Substring(0, 3) + " " + valeur.Substring(3, 3);
                e.FormattingApplied = true;
            }
        }

        // Écran -> BD : on retire le formatage avant que la valeur aille dans l'entité
        private void Grille_CellParsing(object sender, DataGridViewCellParsingEventArgs e)
        {
            if (!(e.Value is string)) return;
            string texte = ((string)e.Value).Trim();
            string col = NomColonne(sender, e.ColumnIndex);

            switch (col)
            {
                case "Telephone":
                    e.Value = Regex.Replace(texte, @"\D", "");
                    break;
                case "Cellulaire":
                    string cell = Regex.Replace(texte, @"\D", "");
                    e.Value = cell.Length == 0 ? null : cell;        // champ nullable
                    break;
                case "CodePostal":
                    e.Value = Regex.Replace(texte, @"\s", "").ToUpperInvariant();
                    break;
                case "Remarque":
                    e.Value = texte.Length == 0 ? null : texte;      // champ nullable
                    break;
                case "Nom":
                case "Prenom":
                case "Rue":
                case "Ville":
                case "Courriel":
                    e.Value = texte;
                    break;
                default:
                    return; // laisser la conversion normale (ex. NoCivique -> int)
            }
            e.ParsingApplied = true;
        }

        // Validation au moment de quitter une cellule (CellValidating a lieu AVANT CellParsing)
        private void Grille_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            DataGridView dgv = (DataGridView)sender;
            if (dgv.Columns[e.ColumnIndex].ReadOnly) return;

            string erreur = ValiderCellule(dgv.Columns[e.ColumnIndex].Name,
                                           Convert.ToString(e.FormattedValue).Trim());
            dgv.Rows[e.RowIndex].Cells[e.ColumnIndex].ErrorText = erreur ?? "";
            lblMessage.Text = erreur ?? "";
            if (erreur != null) e.Cancel = true; // l'utilisateur reste dans la cellule (Échap pour annuler)
        }

        private static string ValiderCellule(string colonne, string texte)
        {
            if (colonne == "Nom" || colonne == "Prenom" || colonne == "Rue" || colonne == "Ville")
                return texte.Length == 0 ? "Ce champ est obligatoire." : null;

            if (colonne == "NoCivique")
            {
                int no;
                return int.TryParse(texte, out no) && no > 0 ? null : "Le numéro civique doit être un entier positif.";
            }
            if (colonne == "CodePostal")
            {
                string cp = Regex.Replace(texte, @"\s", "").ToUpperInvariant();
                return Regex.IsMatch(cp, @"^[A-Z]\d[A-Z]\d[A-Z]\d$") ? null : "Le code postal doit être au format A1A 1A1.";
            }
            if (colonne == "Telephone")
                return Regex.Replace(texte, @"\D", "").Length == 10 ? null : "Le téléphone doit contenir 10 chiffres.";

            if (colonne == "Cellulaire")
            {
                int longueur = Regex.Replace(texte, @"\D", "").Length;
                return longueur == 0 || longueur == 10 ? null : "Le cellulaire doit être vide ou contenir 10 chiffres.";
            }
            if (colonne == "Courriel")
                return Regex.IsMatch(texte, @"^[^@\s]+@[^@\s]+\.[^@\s]+$") ? null : "Entrez une adresse courriel valide.";

            return null;
        }

        private void Grille_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            lblMessage.Text = "Valeur invalide : " + e.Exception.Message;
            e.ThrowException = false;
            e.Cancel = true;
        }

        // ------------------------------------------------------------------ Enregistrement

        private void btnEnregistrer_Click(object sender, EventArgs e)
        {
            // 1. Terminer l'édition en cours (sinon la dernière cellule tapée n'est pas dans l'entité)
            if (!dvgAbonnes.EndEdit() || !dvgDependants.EndEdit()) return; // une cellule est invalide
            bsAbonnes.EndEdit();
            bsDependants.EndEdit();

            // 2. Y a-t-il quelque chose à enregistrer ? Le DataContext le sait.
            if (db.GetChangeSet().Updates.Count == 0)
            {
                MessageBox.Show("Aucune modification à enregistrer.");
                return;
            }

            // 3. Enregistrer, dans une seule transaction
            try
            {
                Sauvegarder();
                lblMessage.Text = "";
                MessageBox.Show("Modifications enregistrées avec succès.", "Succès",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (ChangeConflictException)
            {
                GererConflits();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de l'enregistrement :\n" + ex.Message, "Erreur",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // SubmitChanges utilise déjà une transaction implicite; on la rend explicite ici
        // pour montrer clairement que TOUTES les modifications sont dans la même transaction.
        private void Sauvegarder()
        {
            db.Connection.Open();
            try
            {
                using (var transaction = db.Connection.BeginTransaction())
                {
                    db.Transaction = transaction;
                    db.SubmitChanges(ConflictMode.ContinueOnConflict); // détecter TOUS les conflits
                    transaction.Commit();
                } // si une exception survient avant Commit, le Dispose fait un Rollback
            }
            finally
            {
                db.Transaction = null;
                db.Connection.Close();
            }
        }

        // Conflit d'accès : quelqu'un a modifié les mêmes lignes depuis qu'on les a chargées.
        // LINQ to SQL le détecte en comparant les valeurs originales (UpdateCheck) dans le WHERE de l'UPDATE.
        private void GererConflits()
        {
            DialogResult choix = MessageBox.Show(
                "Conflit d'accès : " + db.ChangeConflicts.Count +
                " enregistrement(s) ont été modifiés par un autre utilisateur depuis leur affichage.\n\n" +
                "Oui : conserver vos modifications (elles remplaceront celles de l'autre utilisateur).\n" +
                "Non : abandonner vos modifications sur ces enregistrements et afficher les données actuelles.",
                "Conflit d'accès", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            try
            {
                if (choix == DialogResult.Yes)
                {
                    db.ChangeConflicts.ResolveAll(RefreshMode.KeepChanges);
                    Sauvegarder();
                    MessageBox.Show("Modifications enregistrées avec succès.");
                }
                else
                {
                    db.ChangeConflicts.ResolveAll(RefreshMode.OverwriteCurrentValues);
                    MessageBox.Show("Les données en conflit ont été rechargées.\n" +
                                    "Vos autres modifications sont toujours en attente : cliquez sur Enregistrer pour les sauvegarder.");
                }
            }
            catch (ChangeConflictException)
            {
                GererConflits(); // nouveau conflit pendant la résolution : on recommence
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de l'enregistrement :\n" + ex.Message);
            }

            bsAbonnes.ResetBindings(false);
            bsDependants.ResetBindings(false);
        }

        // ------------------------------------------------------------------ Fermeture

        private void FrmMiseAJourAbonnes_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (db == null) return;

            // Une cellule invalide bloque la fermeture : on annule l'édition en cours.
            dvgAbonnes.CancelEdit();
            dvgDependants.CancelEdit();
            e.Cancel = false;

            if (db.GetChangeSet().Updates.Count > 0 &&
                MessageBox.Show("Des modifications n'ont pas été enregistrées. Quitter quand même ?",
                                "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                e.Cancel = true;
                return;
            }
            db.Dispose();
            db = null;
        }
    }
}