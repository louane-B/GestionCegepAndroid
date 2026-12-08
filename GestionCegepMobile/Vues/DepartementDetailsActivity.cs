using Android.Content;
using Android.Views;
using GestionCegepMobile.Controleurs;
using GestionCegepMobile.DTOs;
using GestionCegepMobile.Utils;

/// <summary>
/// Namespace pour les classes de type Vue.
/// </summary>
namespace GestionCegepMobile.Vues
{
    [Activity(Label = "@string/app_name")]
    public class DepartementDetailsActivity : Activity
    {
        /// <summary>
        /// Attribut représentant le paramètre reçu de l'activité précédente.
        /// </summary>
        private string paramNomCegep;

        /// <summary>
        /// Attribut représentant le paramètre reçu de l'activité précédente.
        /// </summary>
        private string paramNomDepartement;

        /// <summary>
        /// Attribut représentant le DTO du Departement.
        /// </summary>
        private DepartementDTO leDepartement;

        /// <summary>
        /// Attribut représentant l'étiquette pour l'affichage du nom du Departement.
        /// </summary>
        private TextView lblNomDepartement;

        /// <summary>
        /// Attribut représentant l'étiquette pour l'affichage du no du Departement.
        /// </summary>
        private TextView lblNoDepartement;

        /// <summary>
        /// Attribut représentant l'étiquette pour l'affichage de la description du Departement.
        /// </summary>
        private TextView lblDescriptionDepartement;

        /// <summary>
        /// Méthode de service appelée lors de la création de l'activité.
        /// </summary>
        /// <param name="savedInstanceState">État de l'activité.</param>
        protected override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);
            SetContentView(Resource.Layout.DepartementDetails_Activity);

            lblNomDepartement = FindViewById<TextView>(Resource.Id.lblNomDepartementAfficher);
            lblNoDepartement = FindViewById<TextView>(Resource.Id.lblNoDepartementAfficher);
            lblDescriptionDepartement = FindViewById<TextView>(Resource.Id.lblDescriptionDepartementAfficher);

            paramNomDepartement = Intent.GetStringExtra("paramNomDepartement");
            paramNomCegep = Intent.GetStringExtra("paramNomCegep");
        }

        /// <summary>
        /// Méthode de service appelée lors du retour en avant plan de l'activité.
        /// </summary>
        protected override void OnResume()
        {
            base.OnResume();

            RafraichirInterfaceDonnees();
        }

        /// <summary>
        /// Méthode permettant de rafraichir les informations du Departement...
        /// </summary>
        private void RafraichirInterfaceDonnees()
        {
            try
            {
                // Rafraichir les information du departement...
                leDepartement = CegepControleur.Instance.ObtenirDepartement(paramNomCegep, paramNomDepartement);

                lblNomDepartement.Text = leDepartement.Nom;
                lblNoDepartement.Text = leDepartement.No;
                lblDescriptionDepartement.Text = leDepartement.Description;

            }
            catch (Exception)
            {
                Finish();
            }
        }

        /// <summary>Méthode de service permettant d'initialiser le menu de l'activité principale.</summary>
        /// <param name="menu">Le menu à construire.</param>
        /// <returns>Retourne True si l'optionMenu est bien créé.</returns>
        public override bool OnCreateOptionsMenu(IMenu menu)
        {
            MenuInflater.Inflate(Resource.Menu.DepartementDetails_ActivityMenu, menu);
            return base.OnCreateOptionsMenu(menu);
        }

        /// <summary>Méthode de service permettant de capter l'évenement exécuté lors d'un choix dans le menu.</summary>
        /// <param name="item">L'item sélectionné.</param>
        /// <returns>Retourne si un option à été sélectionné avec succès.</returns>
        public override bool OnOptionsItemSelected(IMenuItem item)
        {
            switch (item.ItemId)
            {
                case Resource.Id.Cours:
                    Intent activiteCours = new Intent(this, typeof(CoursActivity));
                    activiteCours.PutExtra("paramNomCegep", paramNomCegep);
                    activiteCours.PutExtra("paramNomDepartement", paramNomDepartement);
                    StartActivity(activiteCours);
                    break;

                case Resource.Id.Enseignants:
                    Intent activiteEnseignant = new Intent(this, typeof(EnseignantActivity));
                    activiteEnseignant.PutExtra("paramNomCegep", paramNomCegep);
                    activiteEnseignant.PutExtra("paramNomDepartement", paramNomDepartement);
                    StartActivity(activiteEnseignant);
                    break;

                case Resource.Id.Supprimer:
                    try
                    {
                        DialoguesUtils.AfficherDialogueQuestionOuiNon(this, "Suppression", "Voulez-vous supprimer le Département ?", (oui) =>
                        {
                            if (oui)
                            {
                                CegepControleur.Instance.SupprimerDepartement(paramNomCegep, paramNomDepartement);
                                Finish();
                            }
                        });
                    }
                    catch (Exception ex)
                    {
                        DialoguesUtils.AfficherMessageOK(this, "Erreur", ex.Message);
                    }
                    break;

                case Resource.Id.Retour:
                    Finish();
                    break;
            }
            return base.OnOptionsItemSelected(item);
        }
    }
}
