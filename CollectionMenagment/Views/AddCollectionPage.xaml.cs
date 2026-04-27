using CollectionMenagment.Services;

namespace CollectionMenagment.Views
{
    public partial class AddCollectionPage : ContentPage
    {
        private readonly CollectionMenager manager = new CollectionMenager();

        public AddCollectionPage()
        {
            InitializeComponent();
        }

        private async void OnCreateClicked(object sender, EventArgs e)
        {
            string name = NameEntry.Text;
            string keysText = KeysEntry.Text;

            if (name == null || name.Trim() == "")
            {
                await DisplayAlert("B³¹d", "Podaj nazwê kolekcji", "OK");
                return;
            }

            if (keysText == null || keysText.Trim() == "")
            {
                await DisplayAlert("B³¹d", "Podaj kolumny", "OK");
                return;
            }

            string[] split = keysText.Split(',');
            List<string> keys = new List<string>();

            int i = 0;
            while (i < split.Length)
            {
                string key = split[i].Trim();

                if (key != "")
                {
                    keys.Add(key);
                }

                i = i + 1;
            }

            if (keys.Count == 0)
            {
                await DisplayAlert("B³¹d", "Podaj poprawne kolumny", "OK");
                return;
            }

            manager.CreateCollection(name.Trim(), keys);
            await Navigation.PopAsync();
        }
    }
}
