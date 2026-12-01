using Android.Content;
using Android.Views;
using GestionCegepMobile.Adapteurs;
using GestionCegepMobile.Controleurs;
using GestionCegepMobile.DTOs;
using GestionCegepMobile.Utils;

namespace GestionCegepMobile.Vues
{
    /// <summary>
    /// Classe de type Activité pour l'affichage des Cours et l'ajout d'un cours d'un Departement.
    /// </summary>
    [Activity(Label = "@string/app_name", MainLauncher = true)]
    public class CoursActivity : Activity
    {
        private string paramNomCegep;

        private string paramNomDepartement;
        private CoursDTO[] listeCours;

        private ListeCoursAdapter adapteurListeCours;

        private EditText edtNomCours;
        private EditText edtNoCours;
        private EditText edtDescriptionCours;
        private Button btnAjouterCours;
        private ListView listViewCours;

        protected override void OnCreate(Bundle? savedInstanceState)
        {
            base.OnCreate(savedInstanceState);
            SetContentView(Resource.Layout.Cours_Activity);

            edtNomCours = FindViewById<EditText>(Resource.Id.edtNomInfo);
            edtNoCours = FindViewById<EditText>(Resource.Id.edtNoInfo);
            edtDescriptionCours = FindViewById<EditText>(Resource.Id.edtDescriptionInfo);

            paramNomCegep = Intent.GetStringExtra("paramNomCegep");
            paramNomDepartement = Intent.GetStringExtra("paramNomDepartement");

            listViewCours = FindViewById<ListView>(Resource.Id.listViewCours);
        }

        protected override void OnResume()
        {
            base.OnResume();

            RafraichirInterfaceDonnes();
        }

        private void RafraichirInterfaceDonnes()
        {
            try
            {
                listeCours = CegepControleur.Instance.ObtenirListeCours(paramNomCegep, paramNomDepartement).ToArray();
                adapteurListeCours = new ListeCoursAdapter(this, listeCours);
                listViewCours.Adapter = adapteurListeCours;
                edtNomCours.Text = edtNoCours.Text = edtDescriptionCours.Text = "";
                edtNomCours.RequestFocus();
            }
            catch (Exception ex)
            {
                DialoguesUtils.AfficherMessageOK(this, "Erreur", ex.Message);
            }
        }
    }
}
