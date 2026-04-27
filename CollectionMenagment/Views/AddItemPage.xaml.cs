using CollectionMenagment.Services;
using System.IO;
using System.Text;

namespace CollectionMenagment.Views
{
    public partial class AddItemPage : ContentPage
    {
        private readonly CollectionMenager manager = new CollectionMenager();
        private readonly string collectionName;
        private readonly List<string> keys = new List<string>();
        private readonly List<Entry> inputs = new List<Entry>();
        private readonly bool isEditMode;
        private readonly int editIndex;

        public AddItemPage(string name)
        {
            InitializeComponent();
            collectionName = name;
            isEditMode = false;
            editIndex = -1;
            BuildForm();
            UpdatePageMode();
        }

        public AddItemPage(string name, int itemIndex)
        {
            InitializeComponent();
            collectionName = name;
            isEditMode = true;
            editIndex = itemIndex;
            BuildForm();
            FillExistingValues();
            UpdatePageMode();
        }

        private void UpdatePageMode()
        {
            if (isEditMode)
            {
                PageTitleLabel.Text = "Edytuj element:";
                SaveButton.Text = "Zapisz zmiany";
            }
            else
            {
                PageTitleLabel.Text = "Wype³nij pola:";
                SaveButton.Text = "Zapisz";
            }
        }

        private void BuildForm()
        {
            List<Dictionary<string, string>> list = manager.GetCollection(collectionName);

            if (list.Count > 0)
            {
                Dictionary<string, string> firstItem = list[0];
                foreach (KeyValuePair<string, string> pair in firstItem)
                {
                    keys.Add(pair.Key);
                }
            }
            else
            {
                string dataPath = "../../../../Data";
                string filePath = Path.Combine(dataPath, collectionName + ".txt");

                if (File.Exists(filePath))
                {
                    string header = "";

                    using (StreamReader reader = new StreamReader(filePath, new UTF8Encoding(false)))
                    {
                        string? line = reader.ReadLine();
                        if (line != null)
                        {
                            header = line;
                        }
                    }

                    if (header != "")
                    {
                        string[] split = header.Split(';');
                        int i = 0;
                        while (i < split.Length)
                        {
                            string key = split[i].Trim().ToLower();
                            if (key != "")
                            {
                                keys.Add(key);
                            }

                            i = i + 1;
                        }
                    }
                }
            }

            if (keys.Count == 0)
            {
                Label infoLabel = new Label();
                infoLabel.Text = "Brak kolumn w kolekcji";
                infoLabel.TextColor = Colors.Black;
                FormLayout.Children.Insert(1, infoLabel);
                return;
            }

            int index = 1;
            int j = 0;
            while (j < keys.Count)
            {
                string key = keys[j];

                Label keyLabel = new Label();
                keyLabel.Text = key;
                keyLabel.TextColor = Colors.Black;
                FormLayout.Children.Insert(index, keyLabel);
                index = index + 1;

                Entry input = new Entry();
                input.Placeholder = key;
                input.TextColor = Colors.Black;
                input.PlaceholderColor = Color.FromArgb("#6B7280");
                input.BackgroundColor = Color.FromArgb("#F9FBFF");
                inputs.Add(input);
                FormLayout.Children.Insert(index, input);
                index = index + 1;

                j = j + 1;
            }
        }

        private void FillExistingValues()
        {
            if (isEditMode == false)
            {
                return;
            }

            Dictionary<string, string>? oldItem = manager.GetCollectionItem(collectionName, editIndex);

            if (oldItem == null)
            {
                return;
            }

            int i = 0;
            while (i < keys.Count)
            {
                string key = keys[i];
                if (oldItem.ContainsKey(key))
                {
                    inputs[i].Text = oldItem[key];
                }

                i = i + 1;
            }
        }

        private async void OnSaveClicked(object sender, EventArgs e)
        {
            if (keys.Count == 0)
            {
                await Navigation.PopAsync();
                return;
            }

            Dictionary<string, string> item = new Dictionary<string, string>();

            int i = 0;
            while (i < keys.Count)
            {
                string value = "";
                if (inputs[i].Text != null)
                {
                    value = inputs[i].Text;
                }

                item[keys[i]] = value;
                i = i + 1;
            }

            bool duplicate = IsDuplicate(item);
            if (duplicate)
            {
                bool saveAnyway = await DisplayAlert("Duplikat", "Taki sam element ju¿ istnieje. Zapisaæ drugi raz?", "Tak", "Nie");
                if (saveAnyway == false)
                {
                    return;
                }
            }

            if (isEditMode)
            {
                manager.UpdateCollectionItem(collectionName, editIndex, item);
            }
            else
            {
                manager.AddCollectionItem(collectionName, item);
            }

            await Navigation.PopAsync();
        }

        private bool IsDuplicate(Dictionary<string, string> newItem)
        {
            List<Dictionary<string, string>> list = manager.GetCollection(collectionName);

            int i = 0;
            while (i < list.Count)
            {
                if (isEditMode && i == editIndex)
                {
                    i = i + 1;
                    continue;
                }

                Dictionary<string, string> oldItem = list[i];

                if (AreItemsEqual(oldItem, newItem))
                {
                    return true;
                }

                i = i + 1;
            }

            return false;
        }

        private bool AreItemsEqual(Dictionary<string, string> a, Dictionary<string, string> b)
        {
            // zbierz wszystkie wartosci z a i b w tej samej kolejnosci co keys
            List<string> valuesA = new List<string>();
            List<string> valuesB = new List<string>();

            int i = 0;
            while (i < keys.Count)
            {
                string key = keys[i];

                // szukaj klucza bez wzgledu na wielkosc liter
                string foundA = "";
                foreach (KeyValuePair<string, string> pair in a)
                {
                    if (pair.Key.ToLower().Trim() == key.ToLower().Trim())
                    {
                        foundA = pair.Value.Trim();
                        break;
                    }
                }

                string foundB = "";
                foreach (KeyValuePair<string, string> pair in b)
                {
                    if (pair.Key.ToLower().Trim() == key.ToLower().Trim())
                    {
                        foundB = pair.Value.Trim();
                        break;
                    }
                }

                valuesA.Add(foundA);
                valuesB.Add(foundB);

                i = i + 1;
            }

            // porownaj wartosci
            int j = 0;
            while (j < valuesA.Count)
            {
                if (valuesA[j] != valuesB[j])
                {
                    return false;
                }

                j = j + 1;
            }

            return true;
        }
    }
}
