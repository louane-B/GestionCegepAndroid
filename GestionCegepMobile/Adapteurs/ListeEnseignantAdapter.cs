
using Android.Views;
using GestionCegepMobile.DTOs;

/// <summary>
/// Namespace pour les adapteurs.
/// </summary>
namespace GestionCegepMobile.Adapteurs
{
    /// <summary>
    /// Classe représentant un adapteur pour une liste d'Enseignant.
    /// </summary>
    public class ListeEnseignantAdapter : BaseAdapter<EnseignantDTO>
    {
        /// <summary>
        /// Attribut représetant le contexte.
        /// </summary>
        private Activity context;
        /// <summary>
        /// Attribut représentant la liste d'Enseignant.
        /// </summary>
        private EnseignantDTO[] listeEnseignant;

        /// <summary>
        /// Constructeur de la classe. 
        /// </summary>
        /// <param name="context">Contexte.</param>
        /// <param name="acteurs">Liste des Enseignants.</param>
        public ListeEnseignantAdapter(Activity unContext, EnseignantDTO[] uneListeEnseignant)
        {
            context = unContext;
            listeEnseignant = uneListeEnseignant;
        }

        /// <summary>
        /// Méthode réécrite de la classe BaseAdapter permettant d'accéder à un élément de la liste d'Enseignant selon un index.
        /// </summary>
        /// <param name="index">Index de la garderie.</param>
        /// <returns>Retourne un EnseignantDTO contenant les informations de l'Enseigant selon l'index passé en paramètre.</returns>
        public override EnseignantDTO this[int index] 
        {
            get { return listeEnseignant[index]; }
        }

        /// <summary>
        /// Méthode réécrite de la classe BaseAdapter permettant d'obtenir le Id d'un Enseignant selon une position.
        /// </summary>
        /// <param name="position">Position de l'Enseignant.</param>
        /// <returns>Retourne le ID de l'Enseignant à la position demandée.</returns>
        public override long GetItemId(int position)
        {
            return position;
        }

        /// <summary>
        /// Méthode réécrite de la classe BaseAdapter permettant d'obtenir le nombre d'Enseignant dans la liste.
        /// </summary>
        /// <returns>Retourne le nombre d'Enseignant dans la liste.</returns>
        public override int Count
        {
            get { return listeEnseignant.Length; }
        }

        /// <summary>
        /// Méthode réécrite de la classe BaseAdapter permettant d'obtenir le visuel d'un Enseignant.
        /// </summary>
        /// <param name="position">Position de l'Enseignant.</param>
        /// <param name="convertView">Vue.</param>
        /// <param name="parent">Parent de la vue.</param>
        /// <returns>Retourne une vue construite avec les données d'un Enseignant.</returns>
        public override View GetView(int position, View convertView, ViewGroup parent)
        {
            View view =
                (convertView ??
                    context.LayoutInflater.Inflate(
                        Resource.Layout.ListeEnseignantItem, parent, false)) as LinearLayout;

            view.FindViewById<TextView>(Resource.Id.tvInfoEnseignant).Text = listeEnseignant[position].Nom + " " + listeEnseignant[position].Prenom;

            return view;
        }
    }
}
