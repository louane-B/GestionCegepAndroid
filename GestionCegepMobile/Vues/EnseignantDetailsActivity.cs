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
    /// Classe de type Activité pour la gestion d'un Enseignant.
    /// </summary>
    [Activity(Label = "@string/app_name")]
    public class EnseignantDetailsActivity : Activity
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
        private int paramNoEmploye;

        /// <summary>
        /// Attribut représentant le DTO de l'enseignant.
        /// </summary>
        private EnseignantDTO enseignant;

        /// <summary>
        /// Attribut représentant l'étiquette pour l'affichage du no de l'enseignant.
        /// </summary>
        private TextView lblNoEnseignant;

        /// <summary>
        /// Attribut représentant l'étiquette pour l'affichage du nom de l'enseignant.
        /// </summary>
        private TextView lblNomEnseignant;

        /// <summary>
        /// Attribut représentant l'étiquette pour l'affichage du prenom de l'enseignant.
        /// </summary>
        private TextView lblPrenomEnseignant;

        /// <summary>
        /// Attribut représentant l'étiquette pour l'affichage de l'adresse de l'enseignant.
        /// </summary>
        private TextView lblAdresseEnseignant;

        /// <summary>
        /// Attribut représentant l'étiquette pour l'affichage de la ville de l'enseignant.
        /// </summary>
        private TextView lblVilleEnseignant;

        /// <summary>
        /// Attribut représentant l'étiquette pour l'affichage de la province de l'enseignant.
        /// </summary>
        private TextView lblProvinceEnseignant;

        /// <summary>
        /// Attribut représentant l'étiquette pour l'affichage du code postal de l'enseignant.
        /// </summary>
        private TextView lblCodePostalEnseignant;

        /// <summary>
        /// Attribut représentant l'étiquette pour l'affichage du téléphone de l'enseignant.
        /// </summary>
        private TextView lblTelephoneEnseignant;

        /// <summary>
        /// Attribut représentant l'étiquette pour l'affichage du courriel de l'enseignant.
        /// </summary>
        private TextView lblCourrielEnseignant;

        /// <summary>
        /// Méthode de service appelée lors de la création de l'activité.
        /// </summary>
        /// <param name="savedInstanceState">État de l'activité.</param>
        protected override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);
            SetContentView(Resource.Layout.EnseignantDetails_Activity);

            lblNoEnseignant = FindViewById<TextView>(Resource.Id.lblNoEnseignantAfficher);
            lblNomEnseignant = FindViewById<TextView>(Resource.Id.lblNomEnseignantAfficher);
            lblPrenomEnseignant = FindViewById<TextView>(Resource.Id.lblPrenomEnseignantAfficher);
            lblAdresseEnseignant = FindViewById<TextView>(Resource.Id.lblAdresseEnseignantAfficher);
            lblVilleEnseignant = FindViewById<TextView>(Resource.Id.lblVilleEnseignantAfficher);
            lblProvinceEnseignant = FindViewById<TextView>(Resource.Id.lblProvinceEnseignantAfficher);
            lblCodePostalEnseignant = FindViewById<TextView>(Resource.Id.lblCodePostalEnseignantAfficher);
            lblTelephoneEnseignant = FindViewById<TextView>(Resource.Id.lblTelephoneEnseignantAfficher);
            lblCourrielEnseignant = FindViewById<TextView>(Resource.Id.lblCourrielEnseignantAfficher);

            paramNomCegep = Intent.GetStringExtra("paramNomCegep");
            paramNomDepartement = Intent.GetStringExtra("paramNomDepartement");
            paramNoEmploye = Intent.GetIntExtra("paramNoEmploye", paramNoEmploye);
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
        /// Méthode permettant de rafraichir les informations de l'enseignant...
        /// </summary>
        private void RafraichirInterfaceDonnees()
        {
            try
            {
                // Rafraichir les information de l'enseignant...
                enseignant = CegepControleur.Instance.ObtenirEnseignant(paramNomCegep, paramNomDepartement, new EnseignantDTO(paramNoEmploye, "", "", "", "", "", "", "", ""));

                lblNoEnseignant.Text = enseignant.NoEmploye.ToString();
                lblNomEnseignant.Text = enseignant.Nom;
                lblPrenomEnseignant.Text = enseignant.Prenom;
                lblAdresseEnseignant.Text = enseignant.Adresse;
                lblVilleEnseignant.Text = enseignant.Ville;
                lblProvinceEnseignant.Text = enseignant.Province;
                lblCodePostalEnseignant.Text = enseignant.CodePostal;
                lblTelephoneEnseignant.Text = enseignant.Telephone;
                lblCourrielEnseignant.Text = enseignant.Courriel;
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
            MenuInflater.Inflate(Resource.Menu.EnseignantDetails_ActivityMenu, menu);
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
                    Intent activiteEnseignantModifier = new Intent(this, typeof(EnseignantModifierActivity));
                    activiteEnseignantModifier.PutExtra("paramNomCegep", paramNomCegep);
                    activiteEnseignantModifier.PutExtra("paramNomDepartement", paramNomDepartement);
                    activiteEnseignantModifier.PutExtra("paramNoEmploye", paramNoEmploye);
                    StartActivity(activiteEnseignantModifier);
                    break;

                case Resource.Id.Supprimer:
                    try
                    {
                        DialoguesUtils.AfficherDialogueQuestionOuiNon(this, "Suppression", "Voulez-vous vraiment supprimer l'enseignant ?", (oui) =>
                        {
                            if (oui)
                            {
                                CegepControleur.Instance.SupprimerEnseignant(paramNomCegep, paramNomDepartement, new EnseignantDTO(paramNoEmploye, "", "", "", "", "", "", "", ""));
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
