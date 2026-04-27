using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace CollectionMenagment.Services {

    public class CollectionMenager {

        private static string Path = "../../../../Data";
        private static readonly Encoding FileEncoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);

        public List<string> GetCollectionNames()
        {
            string[] filesName = Directory.GetFiles(Path);

            List<string> collectionNames = new List<string>();
            foreach (string fileName in filesName)
            {
                string collectionName = System.IO.Path.GetFileNameWithoutExtension(fileName);
                collectionNames.Add(collectionName);
            }

            return collectionNames;

        }


        public List<Dictionary<string, string>> GetCollection(string name)
        {
            List<Dictionary<string, string>> collection = new List<Dictionary<string, string>>();

            string filePath = GetCollectionFilePath(name);
            using (StreamReader sr = new StreamReader(filePath, FileEncoding))
            {
                string? line = sr.ReadLine();
                if (string.IsNullOrWhiteSpace(line))
                {
                    return collection;
                }

                string[] keys = line.Split(";");
                keys = keys.Select(k => k.Trim().ToLower()).ToArray();

                while ((line = sr.ReadLine()) != null)
                {
                    string[] values = line.Split(";");
                    Dictionary<string, string> item = new Dictionary<string, string>();
                    for (int i = 0; i < keys.Length; i++)
                    {
                        item[keys[i]] = i < values.Length ? values[i].Trim() : string.Empty;
                    }
                    collection.Add(item);
                }
            }
            return collection;
        }

        public void CreateCollection(string collectionName, List<string> keys)
        {
            string filePath = GetCollectionFilePath(collectionName);
            using (StreamWriter sw = new StreamWriter(filePath, false, FileEncoding))
            {
                string line = string.Join(";", keys);
                sw.WriteLine(line);
            }
        }

        public void DeleteCollection(string collectionName)
        {
            string filePath = GetCollectionFilePath(collectionName);
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
        }

        
        public Dictionary<string, string>? GetCollectionItem(string collectionName, int itemIndex)
        {
            string filePath = GetCollectionFilePath(collectionName);
            using (StreamReader sr = new StreamReader(filePath, FileEncoding))
            {
                string? line = sr.ReadLine();
                if (string.IsNullOrWhiteSpace(line))
                {
                    return null;
                }

                string[] keys = line.Split(";");
                keys = keys.Select(k => k.Trim().ToLower()).ToArray();
                int currentIndex = 0;
                while ((line = sr.ReadLine()) != null)
                {
                    if (currentIndex == itemIndex)
                    {
                        string[] values = line.Split(";");
                        Dictionary<string, string> item = new Dictionary<string, string>();
                        for (int i = 0; i < keys.Length; i++)
                        {
                            item[keys[i]] = i < values.Length ? values[i].Trim() : string.Empty;
                        }
                        return item;
                    }
                    currentIndex++;
                }
            }
            return null;
        }
        
        public void AddCollectionItem(string collectionName, Dictionary<string, string> item)
        {
            string filePath = GetCollectionFilePath(collectionName);
            using (StreamWriter sw = new StreamWriter(filePath, true, FileEncoding))
            {
                string line = string.Join(";", item.Values);
                sw.WriteLine(line);
            }
        }

        public void DeleteCollectionItem(string collectionName, int itemIndex)
        {
            string filePath = GetCollectionFilePath(collectionName);
            string[] lines = File.ReadAllLines(filePath, FileEncoding);

            int lineIndex = itemIndex + 1;

            List<string> updatedLines = lines.ToList();
            updatedLines.RemoveAt(lineIndex);
            File.WriteAllLines(filePath, updatedLines, FileEncoding);
        }

        public void UpdateCollectionItem(string collectionName, int itemIndex, Dictionary<string, string> newItem)
        {
            string filePath = GetCollectionFilePath(collectionName);
            string[] lines = File.ReadAllLines(filePath, FileEncoding);
            int lineIndex = itemIndex + 1;

            lines[lineIndex] = string.Join(";", newItem.Values);
            File.WriteAllLines(filePath, lines, FileEncoding);
        }


        private string GetCollectionFilePath(string collectionName)
        {
            return System.IO.Path.Combine(Path, collectionName + ".txt");
        }

       
    }
}
