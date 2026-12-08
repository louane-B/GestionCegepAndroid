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
    /// <summary>
    /// Classe de type Activité pour la gestion d'un Cours.
    /// </summary>
    [Activity(Label = "@string/app_name")]
    public class CoursDetailsActivity : Activity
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
        /// Attribut représentant le paramètre reçu de l'activité précédente.
        /// </summary>
        private string paramNomCours;

        /// <summary>
        /// Attribut représentant le DTO du Cours.
        /// </summary>
        private CoursDTO cours;

        /// <summary>
        /// Attribut représentant l'étiquette pour l'affichage du nom du Cours.
        /// </summary>
        private TextView lblNomCours;

        /// <summary>
        /// Attribut représentant l'étiquette pour l'affichage du no du Cours.
        /// </summary>
        private TextView lblNoCours;

        /// <summary>
        /// Attribut représentant l'étiquette pour l'affichage de la description du Cours.
        /// </summary>
        private TextView lblDescriptionCours;


        /// <summary>
        /// Méthode de service appelée lors de la création de l'activité.
        /// </summary>
        /// <param name="savedInstanceState">État de l'activité.</param>
        protected override void OnCreate(Bundle? savedInstanceState)
        {
            base.OnCreate(savedInstanceState);
            SetContentView(Resource.Layout.CoursDetails_Activity);

            lblNomCours = FindViewById<TextView>(Resource.Id.lblNomCoursAfficher);
            lblNoCours = FindViewById<TextView>(Resource.Id.lblNoCoursAfficher);
            lblDescriptionCours = FindViewById<TextView>(Resource.Id.lblDescriptionCoursAfficher);

            paramNomCegep = Intent.GetStringExtra("paramNomCegep");
            paramNomDepartement = Intent.GetStringExtra("paramNomDepartement");
            paramNomCours = Intent.GetStringExtra("paramNomCours");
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
        /// Méthode permettant de rafraichir les informations du Cours...
        /// </summary>
        private void RafraichirInterfaceDonnees()
        {
            try
            {
                cours = CegepControleur.Instance.ObtenirCours(paramNomCegep, paramNomDepartement, new CoursDTO("", paramNomCours, ""));

                lblNomCours.Text = cours.Nom;
                lblNoCours.Text = cours.No;
                lblDescriptionCours.Text = cours.Description;
            }
            catch (Exception)
            {
                Finish();
            }
        }

        /// <summary>Méthode de service permettant d'initialiser le menu de l'activité principale.</summary>
        /// <param name="menu">Le menu à construire.</param>
        /// <returns>Retourne True si l'optionMenu est bien créé.</returns>
        public override bool OnCreateOptionsMenu(IMenu? menu)
        {
            MenuInflater.Inflate(Resource.Menu.CoursDetails_ActivityMenu, menu);
            return base.OnCreateOptionsMenu(menu);
        }

        /// <summary>Méthode de service permettant de capter l'évenement exécuté lors d'un choix dans le menu.</summary>
        /// <param name="item">L'item sélectionné.</param>
        /// <returns>Retourne si un option à été sélectionné avec succès.</returns>
        public override bool OnOptionsItemSelected(IMenuItem item)
        {
            switch (item.ItemId)
            {
                case Resource.Id.Modifier:
                    Intent activiteCoursModifier = new Intent(this, typeof(CoursModifierActivity));
                    activiteCoursModifier.PutExtra("paramNomCegep", paramNomCegep);
                    activiteCoursModifier.PutExtra("paramNomDepartement", paramNomDepartement);
                    activiteCoursModifier.PutExtra("paramNomCours", paramNomCours);
                    StartActivity(activiteCoursModifier);
                    break;

                case Resource.Id.Supprimer:
                    try
                    {
                        DialoguesUtils.AfficherDialogueQuestionOuiNon(this, "Suppression", "Voulez-vous supprimer le cours ?", (oui) =>
                        {
                            if (oui)
                            {
                                CegepControleur.Instance.SupprimerCours(paramNomCegep, paramNomDepartement, new CoursDTO("", paramNomCours, ""));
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

                case Resource.Id.Quitter:
                    Finish();
                    break;
            }
            return base.OnOptionsItemSelected(item);
        }

    }
}
