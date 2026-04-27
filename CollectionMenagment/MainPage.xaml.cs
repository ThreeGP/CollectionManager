using CollectionMenagment.Services;
using CollectionMenagment.Views;

namespace CollectionMenagment
{
    public partial class MainPage : ContentPage
    {
        private readonly CollectionMenager manager = new CollectionMenager();

        public MainPage()
        {
            InitializeComponent();
            LoadCollections();

#if DEBUG
            string dataPath = "../../../../Data";
            string fullDataPath = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, dataPath));
            DebugPathLabel.IsVisible = true;
            DebugPathLabel.Text = "Debug Path: " + fullDataPath;
#endif
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            LoadCollections();
        }

        private void LoadCollections()
        {
            List<string> names = manager.GetCollectionNames();
            CollectionsListView.ItemsSource = names;
        }

        private void OnRefreshClicked(object sender, EventArgs e)
        {
            LoadCollections();
        }

        private async void OnCreateCollectionClicked(object sender, EventArgs e)
        {
            AddCollectionPage page = new AddCollectionPage();
            await Navigation.PushAsync(page);
        }

        private async void OnCollectionTapped(object sender, ItemTappedEventArgs e)
        {
            string clickedName = e.Item as string;

            if (clickedName == null)
            {
                return;
            }

            if (clickedName.Trim() == "")
            {
                return;
            }

            CollectionPage page = new CollectionPage(clickedName);
            await Navigation.PushAsync(page);
        }
    }
}
