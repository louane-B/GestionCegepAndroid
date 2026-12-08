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
        /// <summary>
        /// Le paramètre du nom du Cegep
        /// </summary>
        private string paramNomCegep;

        /// <summary>
        /// Le paramètre du nom du Departement
        /// </summary>
        private string paramNomDepartement;

        /// <summary>
        /// Liste de Cours.
        /// </summary>
        private CoursDTO[] listeCours;

        /// <summary>
        /// Adapteur de la liste de Cours.
        /// </summary>
        private ListeCoursAdapter adapteurListeCours;

        /// <summary>
        /// Attribut représentant le champ d'édition du nom du Cours pour l'ajout d'un Cours.
        /// </summary>
        private EditText edtNomCours;

        /// <summary>
        /// Attribut représentant le champ d'édition du No du Cours pour l'ajout d'un Cours.
        /// </summary>
        private EditText edtNoCours;

        /// <summary>
        /// Attribut représentant le champ d'édition de la description du Cours pour l'ajout d'un Cours.
        /// </summary>
        private EditText edtDescriptionCours;

        /// <summary>
        /// Attribut représentant le bouton pour l'ajout d'un Cours.
        /// </summary>
        private Button btnAjouterCours;

        /// <summary>
        /// Attribut représentant le listView pour la liste des Cours.
        /// </summary>
        private ListView listViewCours;

        /// <summary>
        /// Méthode de service appelée lors de la création de l'activité.
        /// </summary>
        /// <param name="savedInstanceState">État de l'activité.</param>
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
                //On initialise les paramètres avant de lancer la nouvelle activité.
                activiteCoursDetails.PutExtra("paramNomCegep", paramNomCegep);
                activiteCoursDetails.PutExtra("paramNomDepartement", paramNomDepartement);
                activiteCoursDetails.PutExtra("paramNomCours", listeCours[e.Position].Nom);
                //On démarre la nouvelle activité.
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

        /// <summary>
        /// Méthode de service appelée lors du retour en avant plan de l'activité.
        /// </summary>
        protected override void OnResume()
        {
            base.OnResume();

            RafraichirInterfaceDonnes();
        }

        /// <summary>
        /// Méthode permettant de rafraichir la liste des Cours...
        /// </summary>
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

        /// <summary>Méthode de service permettant d'initialiser le menu de l'activité.</summary>
        /// <param name="menu">Le menu à construire.</param>
        /// <returns>Retourne True si l'optionMenu est bien créé.</returns>
        public override bool OnCreateOptionsMenu(IMenu? menu)
        {
            MenuInflater.Inflate(Resource.Menu.Cegep_ActivityMenu, menu);
            return base.OnCreateOptionsMenu(menu);
        }

        /// <summary>Méthode de service permettant de capter l'évenement exécuté lors d'un choix dans le menu.</summary>
        /// <param name="item">L'item sélectionné.</param>
        /// <returns>Retourne si un option à été sélectionné avec succès.</returns>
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
