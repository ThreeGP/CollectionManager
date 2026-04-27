using CollectionMenagment.Models;
using CollectionMenagment.Services;

namespace CollectionMenagment.Views
{
    public partial class CollectionPage : ContentPage
    {
        private readonly CollectionMenager manager = new CollectionMenager();
        private readonly string collectionName;

        public CollectionPage(string name)
        {
            InitializeComponent();
            collectionName = name;
            CollectionNameLabel.Text = collectionName;
            LoadItems();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            LoadItems();
        }

        private void LoadItems()
        {
            List<Dictionary<string, string>> list = manager.GetCollection(collectionName);
            List<CollectionItemRowModel> rows = new List<CollectionItemRowModel>();

            int index = 0;
            foreach (Dictionary<string, string> item in list)
            {
                CollectionItemRowModel row = CreateRow(item, index);
                rows.Add(row);
                index = index + 1;
            }

            ItemsListView.ItemsSource = rows;
        }

        private CollectionItemRowModel CreateRow(Dictionary<string, string> item, int sourceIndex)
        {
            string title = "Element";
            string details = "";

            foreach (KeyValuePair<string, string> pair in item)
            {
                string key = pair.Key;
                string value = pair.Value;

                if (title == "Element")
                {
                    title = key + ": " + value;
                }

                if (details != "")
                {
                    details = details + " | ";
                }

                details = details + key + ": " + value;
            }

            CollectionItemRowModel row = new CollectionItemRowModel();
            row.Title = title;
            row.Details = details;
            row.SourceIndex = sourceIndex;

            return row;
        }

        private async void OnItemTapped(object sender, ItemTappedEventArgs e)
        {
            ListView listView = sender as ListView;
            if (listView != null)
            {
                listView.SelectedItem = null;
            }

            CollectionItemRowModel row = e.Item as CollectionItemRowModel;

            if (row == null)
            {
                return;
            }

            AddItemPage page = new AddItemPage(collectionName, row.SourceIndex);
            await Navigation.PushAsync(page);
        }

        private async void OnAddItemClicked(object sender, EventArgs e)
        {
            AddItemPage page = new AddItemPage(collectionName);
            await Navigation.PushAsync(page);
        }

        private async void OnDeleteCollectionClicked(object sender, EventArgs e)
        {
            bool ok = await DisplayAlert("Usuñ", "Na pewno usun¹æ kolekcjê " + collectionName + "?", "Tak", "Nie");

            if (ok == false)
            {
                return;
            }

            manager.DeleteCollection(collectionName);
            await Navigation.PopAsync();
        }
    }
}
