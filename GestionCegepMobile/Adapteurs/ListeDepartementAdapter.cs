using Android.Views;
using GestionCegepMobile.DTOs;

/// <summary>
/// Namespace pour les adapteurs.
/// </summary>
namespace GestionCegepMobile.Adapteurs
{
    /// <summary>
    /// Classe représentant un adapteur pour une liste des Departements.
    /// </summary>
    public class ListeDepartementAdapter : BaseAdapter<DepartementDTO>
    {
        /// <summary>
        /// Attribut représetant le contexte.
        /// </summary>
        private Activity context;
        /// <summary>
        /// Attribut représentant la liste de Departement.
        /// </summary>
        private DepartementDTO[] listeDepartement;

        /// <summary>
        /// Constructeur de la classe. 
        /// </summary>
        /// <param name="context">Contexte.</param>
        /// <param name="acteurs">Liste des Departements.</param>
        public ListeDepartementAdapter(Activity unContext, DepartementDTO[] uneListeDepartement)
        {
            context = unContext;
            listeDepartement = uneListeDepartement;
        }

        /// <summary>
        /// Méthode réécrite de la classe BaseAdapter permettant d'accéder à un élément de la liste de Departement selon un index.
        /// </summary>
        /// <param name="index">Index de la garderie.</param>
        /// <returns>Retourne un DepartementDTO contenant les informations du Departement selon l'index passé en paramètre.</returns>
        public override DepartementDTO this[int index]
        {
            get { return listeDepartement[index]; }
        }

        /// <summary>
        /// Méthode réécrite de la classe BaseAdapter permettant d'obtenir le Id d'un Departement selon une position.
        /// </summary>
        /// <param name="position">Position du Departement.</param>
        /// <returns>Retourne le ID du Departement à la position demandée.</returns>
        public override long GetItemId(int position)
        {
            return position;
        }

        /// <summary>
        /// Méthode réécrite de la classe BaseAdapter permettant d'obtenir le nombre de Departement dans la liste.
        /// </summary>
        /// <returns>Retourne le nombre de Departement dans la liste.</returns>
        public override int Count
        {
            get { return listeDepartement.Length; }
        }

        /// <summary>
        /// Méthode réécrite de la classe BaseAdapter permettant d'obtenir le visuel d'un Departement.
        /// </summary>
        /// <param name="position">Position du Departement.</param>
        /// <param name="convertView">Vue.</param>
        /// <param name="parent">Parent de la vue.</param>
        /// <returns>Retourne une vue construite avec les données d'un Departement.</returns>
        public override View GetView(int position, View convertView, ViewGroup parent)
        {
            View view =
                (convertView ??
                    context.LayoutInflater.Inflate(
                        Resource.Layout.ListeDepartementItem, parent, false)) as LinearLayout;
            view.FindViewById<TextView>(Resource.Id.tvNomDepartement).Text = listeDepartement[position].Nom;

            return view;
        }
    }
}
