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
            listViewCours.ItemClick += (sender, e) =>
            {
                Intent activiteCoursDetails = new Intent(this, typeof(CoursDetailsActivity));
                activiteCoursDetails.PutExtra("paramNomCegep", paramNomCegep);
                activiteCoursDetails.PutExtra("paramNomDepartement", paramNomDepartement);
                activiteCoursDetails.PutExtra("paramNomCours", listeCours[e.Position].Nom);
                StartActivity(activiteCoursDetails);
            };

            btnAjouterCours = FindViewById<Button>(Resource.Id.btnAjouter);
            btnAjouterCours.Click += delegate
            {
                if (edtNomCours.Text.Length > 0 && edtNoCours.Text.Length > 0 && edtDescriptionCours.Text.Length > 0)
                {
                    try
                    {
                        string nom = edtNomCours.Text;
                        string no = edtNoCours.Text;
                        CegepControleur.Instance.AjouterCours(paramNomCegep, paramNomDepartement, new CoursDTO(edtNoCours.Text, edtNomCours.Text, edtDescriptionCours.Text));
                        RafraichirInterfaceDonnes();
                        DialoguesUtils.AfficherToasts(this, nom + " " + no + " ajouté !!!");
                    }
                    catch (Exception ex)
                    {
                        DialoguesUtils.AfficherMessageOK(this, "Erreur", ex.Message);
                    }
                }
                else
                    DialoguesUtils.AfficherMessageOK(this, "Erreur", "Veuiller remplir tous les champs ...");
            };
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

        public override bool OnCreateOptionsMenu(IMenu? menu)
        {
            MenuInflater.Inflate(Resource.Menu.Cegep_ActivityMenu, menu);
            return base.OnCreateOptionsMenu(menu);
        }

        public override bool OnOptionsItemSelected(IMenuItem item)
        {
            switch (item.ItemId)
            {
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
