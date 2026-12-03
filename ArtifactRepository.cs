using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using MuseumArtifactSystem.Models;

namespace MuseumArtifactSystem.Data
{
    public class ArtifactRepository
    {
        public string FilePath { get; }

        public ArtifactRepository(string fileName = "artifacts.json")
        {
            // Stores data in C:\Users\<YourName>\AppData\Local\MuseumArtifactSystem\artifacts.json
            // This survives Visual Studio rebuilds, project switches, and app restarts.
            string appFolder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "MuseumArtifactSystem"
            );

            Directory.CreateDirectory(appFolder);
            FilePath = Path.Combine(appFolder, fileName);

            InitializeStorageFile();
        }

        // Creates the JSON file on first launch so it is ready to read and write
        private void InitializeStorageFile()
        {
            if (!File.Exists(FilePath))
            {
                SaveAll(new List<Artifact>());
            }
        }

        // READ: Loads all artifacts from disk on app launch
        public List<Artifact> LoadAll()
        {
            InitializeStorageFile();

            try
            {
                string json = File.ReadAllText(FilePath);
                return JsonSerializer.Deserialize<List<Artifact>>(json) ?? new List<Artifact>();
            }
            catch (Exception)
            {
                return new List<Artifact>();
            }
        }

        // WRITE: Saves the updated artifact list immediately after every change
        public void SaveAll(List<Artifact> artifacts)
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(artifacts, options);
            File.WriteAllText(FilePath, json);
        }
    }
}