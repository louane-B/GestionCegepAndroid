using Android.Content;
using Android.Views;
using GestionCegepMobile.Controleurs;
using GestionCegepMobile.DTOs;
using GestionCegepMobile.Utils;

namespace GestionCegepMobile.Vues
{
    /// <summary>
    /// Classe de type Activité pour la gestion d'un Cours.
    /// </summary>
    [Activity(Label = "@string/app_name")]
    public class CoursDetailsActivity : Activity
    {
        private string paramNomCegep;
        private string paramNomDepartement;
        private string paramNomCours;
        private CoursDTO cours;
        private TextView lblNomCours;
        private TextView lblNoCours;
        private TextView lblDescriptionCours;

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

        protected override void OnResume()
        {
            base.OnResume();
            RafraichirInterfaceDonnees();
        }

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

        public override bool OnCreateOptionsMenu(IMenu? menu)
        {
            MenuInflater.Inflate(Resource.Menu.CoursDetails_ActivityMenu, menu);
            return base.OnCreateOptionsMenu(menu);
        }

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
