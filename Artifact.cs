using System;

namespace MuseumArtifactSystem.Models
{
    public class Artifact
    {
        public string ArtifactId { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Origin { get; set; } = string.Empty;
        public string Material { get; set; } = string.Empty;
        public string CollectionCategory { get; set; } = string.Empty;
        public DateTime DateRegistered { get; set; } = DateTime.Now;

        public override string ToString()
        {
            return $"[{ArtifactId}] {Name}\n | Collection: {CollectionCategory} | Origin: {Origin}\n | Material: {Material}" +
                   $"   Description: {Description}\n (Added: {DateRegistered:yyyy-MM-dd})";
        }
    }
}