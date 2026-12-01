using Android.Views;
using GestionCegepMobile.DTOs;

namespace GestionCegepMobile.Adapteurs
{
    public class ListeCoursAdapter : BaseAdapter<CoursDTO>
    {
        private Activity context;
        private CoursDTO[] listeCours;

        public ListeCoursAdapter(Activity unContext,  CoursDTO[] uneListeCours)
        {
            context = unContext;
            listeCours = uneListeCours;
        }

        public override CoursDTO this[int index]
        {
            get { return listeCours[index]; }
        }

        public override long GetItemId(int position)
        {
            return position;
        }

        public override int Count
        {
            get { return listeCours.Length; }
        }

        public override View GetView(int position, View convertView, ViewGroup parent)
        {
            View view =
                (convertView ??
                    context.LayoutInflater.Inflate(
                        Resource.Layout.ListeCoursItem, parent, false));

            view.FindViewById<TextView>(Resource.Id.tvNomCours).Text = listeCours[position].Nom + " " + listeCours[position].No;

            return view;
        }
    }
}
