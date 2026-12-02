using System;
using System.Collections.Generic;
using System.Linq;
using MuseumArtifactSystem.Data;
using MuseumArtifactSystem.Models;

namespace MuseumArtifactSystem.Logic
{
    public class MuseumService
    {
        private readonly ArtifactRepository _repository;
        private readonly List<Artifact> _artifacts;

        public string StorageLocation => _repository.FilePath;

        public MuseumService(ArtifactRepository repository)
        {
            _repository = repository;
            _artifacts = _repository.LoadAll();
        }
        private Artifact? _lastRemovedArtifact;
        public bool CanUndoRemove => _lastRemovedArtifact != null;

        public bool RegisterArtifact(Artifact artifact, out string message)
        {
            if (string.IsNullOrWhiteSpace(artifact.ArtifactId) ||
                string.IsNullOrWhiteSpace(artifact.Name) ||
                string.IsNullOrWhiteSpace(artifact.CollectionCategory))
            {
                message = "Error: Artifact ID, Name, and Collection Category are mandatory.";
                return false;
            }

            if (_artifacts.Any(a => a.ArtifactId.Equals(artifact.ArtifactId, StringComparison.OrdinalIgnoreCase)))
            {
                message = $"Error: An artifact with ID '{artifact.ArtifactId}' already exists.";
                return false;
            }

            _artifacts.Add(artifact);
            _repository.SaveAll(_artifacts);
            message = $"Success: '{artifact.Name}' registered under '{artifact.CollectionCategory}'.";
            return true;
        }
        public bool UpdateArtifact(string originalId, Artifact updatedValues, out string message)
        {
            var existing = _artifacts.FirstOrDefault(a =>
                a.ArtifactId.Equals(originalId, StringComparison.OrdinalIgnoreCase));

            if (existing == null)
            {
                message = $"Error: No artifact found with ID '{originalId}'.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(updatedValues.ArtifactId) ||
                string.IsNullOrWhiteSpace(updatedValues.Name) ||
                string.IsNullOrWhiteSpace(updatedValues.CollectionCategory))
            {
                message = "Error: Artifact ID, Name, and Collection Category cannot be empty.";
                return false;
            }

            // If the user changed the Artifact ID, ensure the new ID does not collide with another record
            if (!originalId.Equals(updatedValues.ArtifactId, StringComparison.OrdinalIgnoreCase) &&
                _artifacts.Any(a => a.ArtifactId.Equals(updatedValues.ArtifactId, StringComparison.OrdinalIgnoreCase)))
            {
                message = $"Error: Another artifact already uses ID '{updatedValues.ArtifactId}'.";
                return false;
            }

            existing.ArtifactId = updatedValues.ArtifactId;
            existing.Name = updatedValues.Name;
            existing.Description = updatedValues.Description;
            existing.Origin = updatedValues.Origin;
            existing.Material = updatedValues.Material;
            existing.CollectionCategory = updatedValues.CollectionCategory;

            _repository.SaveAll(_artifacts);
            message = $"Success: Artifact '{existing.Name}' ({existing.ArtifactId}) updated and saved.";
            return true;
        }

        public bool RemoveArtifact(string artifactId, out string message)
        {
            var target = _artifacts.FirstOrDefault(a =>
                a.ArtifactId.Equals(artifactId, StringComparison.OrdinalIgnoreCase));

            if (target == null)
            {
                message = $"Error: No artifact found with ID '{artifactId}'.";
                return false;
            }

            _lastRemovedArtifact = target;
            _artifacts.Remove(target);
            _repository.SaveAll(_artifacts);
            message = $"Success: Artifact '{target.Name}' ({target.ArtifactId}) removed. (You can undo this from the menu)";
            return true;
        }

        public bool UndoLastRemove(out string message)
        {
            if (_lastRemovedArtifact == null)
            {
                message = "Nothing to undo.";
                return false;
            }

            if (_artifacts.Any(a => a.ArtifactId.Equals(_lastRemovedArtifact.ArtifactId, StringComparison.OrdinalIgnoreCase)))
            {
                message = $"Cannot undo: An artifact with ID '{_lastRemovedArtifact.ArtifactId}' already exists.";
                _lastRemovedArtifact = null;
                return false;
            }

            _artifacts.Add(_lastRemovedArtifact);
            _repository.SaveAll(_artifacts);
            message = $"Restored: '{_lastRemovedArtifact.Name}' ({_lastRemovedArtifact.ArtifactId}) is back in the inventory.";
            _lastRemovedArtifact = null;
            return true;
        }

        public List<Artifact> GetAllArtifacts()
        {
            return _artifacts;
        }

        public List<Artifact> GetByCollection(string category)
        {
            return _artifacts
                .Where(a => a.CollectionCategory.Equals(category, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public List<Artifact> SearchInventory(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return new List<Artifact>();

            return _artifacts.Where(a =>
                a.ArtifactId.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                a.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                a.Description.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                a.Origin.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                a.Material.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                a.CollectionCategory.Contains(keyword, StringComparison.OrdinalIgnoreCase)
            ).ToList();
        }

        public List<string> GetDistinctCollections()
        {
            return _artifacts
                .Select(a => a.CollectionCategory)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(c => c)
                .ToList();
        }
    }
}