using System;
using MuseumArtifactSystem.Logic;
using MuseumArtifactSystem.Models;

namespace MuseumArtifactSystem.UI
{
    public class ConsoleMenu
    {
        private readonly MuseumService _service;

        private enum InputStatus { Valid, BackStep, CancelToMenu }

        public ConsoleMenu(MuseumService service)
        {
            _service = service;
        }

        public void Run()
        {
            bool running = true;
            while (running)
            {
                Console.Clear();
                Console.WriteLine("============================================================");
                Console.WriteLine("           MUSEUM ARTIFACT MANAGEMENT SYSTEM                ");
                Console.WriteLine("============================================================");
                Console.WriteLine($"Total Registered Artifacts: {_service.GetAllArtifacts().Count}");
                Console.WriteLine($"Storage File: {_service.StorageLocation}");
                Console.WriteLine("------------------------------------------------------------");
                Console.WriteLine("1. Register New Artifact");
                Console.WriteLine("2. View All Artifacts");
                Console.WriteLine("3. Browse by Collection Category");
                Console.WriteLine("4. Search Museum Inventory");
                Console.WriteLine("5. Update Existing Artifact");
                Console.WriteLine("6. Remove Artifact by ID");
                if (_service.CanUndoRemove)
                {
                    Console.WriteLine("7. Undo Last Artifact Removal");
                    Console.WriteLine("0. Exit");
                }
                else
                {
                    Console.WriteLine("0. Exit");
                }
                Console.Write("\nSelect an option: ");

                string? choice = Console.ReadLine()?.Trim();

                switch (choice)
                {
                    case "1":
                        HandleRegister();
                        break;
                    case "2":
                        HandleViewAll();
                        break;
                    case "3":
                        HandleBrowseByCollection();
                        break;
                    case "4":
                        HandleSearch();
                        break;
                    case "5":
                        HandleUpdate();
                        break;
                    case "6":
                        HandleRemove();
                        break;
                    case "7" when _service.CanUndoRemove:
                        HandleUndoRemove();
                        break;
                    case "0":
                        running = false;
                        Console.WriteLine("All changes saved. Exiting system...");
                        break;
                    default:
                        Console.WriteLine("Invalid selection. Press Enter to try again.");
                        Console.ReadLine();
                        break;
                }
            }
        }

        private InputStatus PromptField(string label, string currentValue, bool allowPrev, out string value)
        {
            string currentHint = string.IsNullOrWhiteSpace(currentValue) ? "" : $" [Current: {currentValue}]";
            Console.Write($"{label}{currentHint}: ");
            string input = Console.ReadLine()?.Trim() ?? "";

            if (input == "0" || input.Equals("cancel", StringComparison.OrdinalIgnoreCase) || input.Equals("menu", StringComparison.OrdinalIgnoreCase))
            {
                value = currentValue;
                return InputStatus.CancelToMenu;
            }

            if (allowPrev && (input.Equals("back", StringComparison.OrdinalIgnoreCase) || input.Equals("prev", StringComparison.OrdinalIgnoreCase)))
            {
                value = currentValue;
                return InputStatus.BackStep;
            }

            // Pressing Enter keeps the existing value if editing/backtracking
            value = string.IsNullOrEmpty(input) && !string.IsNullOrEmpty(currentValue) ? currentValue : input;
            return InputStatus.Valid;
        }

        private void HandleRegister()
        {
            var artifact = new Artifact();
            int step = 0;

            while (step < 6)
            {
                Console.Clear();
                Console.WriteLine("--- Register New Artifact ---");
                Console.WriteLine("Tip: Type 'back' to fix the previous field, or '0' to return to Main Menu.\n");

                InputStatus status = InputStatus.Valid;
                string result = "";

                switch (step)
                {
                    case 0:
                        status = PromptField("1/6 Artifact ID (e.g., ART-001)", artifact.ArtifactId, false, out result);
                        if (status == InputStatus.Valid) artifact.ArtifactId = result;
                        break;
                    case 1:
                        status = PromptField("2/6 Artifact Name", artifact.Name, true, out result);
                        if (status == InputStatus.Valid) artifact.Name = result;
                        break;
                    case 2:
                        status = PromptField("3/6 Description", artifact.Description, true, out result);
                        if (status == InputStatus.Valid) artifact.Description = result;
                        break;
                    case 3:
                        status = PromptField("4/6 Origin (Region/Era)", artifact.Origin, true, out result);
                        if (status == InputStatus.Valid) artifact.Origin = result;
                        break;
                    case 4:
                        status = PromptField("5/6 Material (e.g., Bronze, Clay, Gold)", artifact.Material, true, out result);
                        if (status == InputStatus.Valid) artifact.Material = result;
                        break;
                    case 5:
                        status = PromptField("6/6 Collection Category (e.g., West African Heritage)", artifact.CollectionCategory, true, out result);
                        if (status == InputStatus.Valid) artifact.CollectionCategory = result;
                        break;
                }

                if (status == InputStatus.CancelToMenu)
                {
                    Console.WriteLine("\nRegistration cancelled. Returning to Main Menu...");
                    Pause();
                    return;
                }

                if (status == InputStatus.BackStep)
                {
                    step = Math.Max(0, step - 1);
                    continue;
                }

                step++;
            }

            // Review & Edit Screen before final save
            while (true)
            {
                Console.Clear();
                Console.WriteLine("--- Review Artifact Details Before Saving ---");
                Console.WriteLine($"[1] Artifact ID : {artifact.ArtifactId}");
                Console.WriteLine($"[2] Name        : {artifact.Name}");
                Console.WriteLine($"[3] Description : {artifact.Description}");
                Console.WriteLine($"[4] Origin      : {artifact.Origin}");
                Console.WriteLine($"[5] Material    : {artifact.Material}");
                Console.WriteLine($"[6] Collection  : {artifact.CollectionCategory}");
                Console.WriteLine("---------------------------------------------");
                Console.WriteLine("Press [S] to Save, [1-6] to edit a specific field, or [0] to Cancel:");
                Console.Write("> ");

                string choice = Console.ReadLine()?.Trim() ?? "";

                if (choice == "0" || choice.Equals("cancel", StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("\nEntry discarded. Returning to Main Menu...");
                    Pause();
                    return;
                }

                if (choice.Equals("S", StringComparison.OrdinalIgnoreCase))
                {
                    if (_service.RegisterArtifact(artifact, out string resultMessage))
                    {
                        Console.WriteLine($"\n{resultMessage}");
                        Pause();
                        return;
                    }
                    else
                    {
                        Console.WriteLine($"\n{resultMessage}");
                        Console.WriteLine("Please edit the invalid field (1-6) before saving.");
                        Pause();
                    }
                }
                else if (choice is "1" or "2" or "3" or "4" or "5" or "6")
                {
                    Console.WriteLine();
                    switch (choice)
                    {
                        case "1":
                            Console.Write($"New Artifact ID [{artifact.ArtifactId}]: ");
                            string id = Console.ReadLine()?.Trim() ?? "";
                            if (!string.IsNullOrEmpty(id)) artifact.ArtifactId = id;
                            break;
                        case "2":
                            Console.Write($"New Name [{artifact.Name}]: ");
                            string name = Console.ReadLine()?.Trim() ?? "";
                            if (!string.IsNullOrEmpty(name)) artifact.Name = name;
                            break;
                        case "3":
                            Console.Write($"New Description [{artifact.Description}]: ");
                            string desc = Console.ReadLine()?.Trim() ?? "";
                            if (!string.IsNullOrEmpty(desc)) artifact.Description = desc;
                            break;
                        case "4":
                            Console.Write($"New Origin [{artifact.Origin}]: ");
                            string origin = Console.ReadLine()?.Trim() ?? "";
                            if (!string.IsNullOrEmpty(origin)) artifact.Origin = origin;
                            break;
                        case "5":
                            Console.Write($"New Material [{artifact.Material}]: ");
                            string mat = Console.ReadLine()?.Trim() ?? "";
                            if (!string.IsNullOrEmpty(mat)) artifact.Material = mat;
                            break;
                        case "6":
                            Console.Write($"New Collection Category [{artifact.CollectionCategory}]: ");
                            string cat = Console.ReadLine()?.Trim() ?? "";
                            if (!string.IsNullOrEmpty(cat)) artifact.CollectionCategory = cat;
                            break;
                    }
                }
            }
        }

        private void HandleViewAll()
        {
            Console.Clear();
            Console.WriteLine("--- Complete Museum Inventory ---\n");
            var list = _service.GetAllArtifacts();

            if (list.Count == 0)
            {
                Console.WriteLine("No artifacts currently registered.");
            }
            else
            {
                foreach (var item in list)
                {
                    Console.WriteLine(item);
                    Console.WriteLine(new string('-', 60));
                }
            }
            Pause();
        }

        private void HandleBrowseByCollection()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("--- Browse Collections ---");
                var collections = _service.GetDistinctCollections();

                if (collections.Count == 0)
                {
                    Console.WriteLine("No collections found.");
                    Pause();
                    return;
                }

                for (int i = 0; i < collections.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {collections[i]}");
                }
                Console.WriteLine("0. Back to Main Menu");
                Console.Write("\nSelect a collection number (or type name): ");

                string input = Console.ReadLine()?.Trim() ?? "";
                if (input == "0" || input.Equals("back", StringComparison.OrdinalIgnoreCase))
                {
                    return;
                }

                string selectedCategory = input;
                if (int.TryParse(input, out int index) && index >= 1 && index <= collections.Count)
                {
                    selectedCategory = collections[index - 1];
                }

                var matches = _service.GetByCollection(selectedCategory);
                Console.WriteLine();
                if (matches.Count == 0)
                {
                    Console.WriteLine($"No artifacts found in collection '{selectedCategory}'.");
                }
                else
                {
                    Console.WriteLine($"=== Collection: {selectedCategory} ({matches.Count} item(s)) ===");
                    foreach (var item in matches)
                    {
                        Console.WriteLine(item);
                        Console.WriteLine(new string('-', 60));
                    }
                }
                Console.WriteLine("\nPress Enter to pick another collection, or type '0' to return to Main Menu:");
                string next = Console.ReadLine()?.Trim() ?? "";
                if (next == "0" || next.Equals("back", StringComparison.OrdinalIgnoreCase))
                {
                    return;
                }
            }
        }

        private void HandleSearch()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("--- Search Museum Inventory ---");
                Console.WriteLine("Enter a keyword (Name, ID, Origin, Material, or Description) or type '0' to go back:");
                Console.Write("> ");

                string keyword = Console.ReadLine()?.Trim() ?? "";
                if (keyword == "0" || keyword.Equals("back", StringComparison.OrdinalIgnoreCase))
                {
                    return;
                }

                var results = _service.SearchInventory(keyword);
                Console.WriteLine($"\nFound {results.Count} matching artifact(s):");

                foreach (var item in results)
                {
                    Console.WriteLine(item);
                    Console.WriteLine(new string('-', 60));
                }

                Console.WriteLine("\nPress Enter to search again, or type '0' to return to Main Menu:");
                string next = Console.ReadLine()?.Trim() ?? "";
                if (next == "0" || next.Equals("back", StringComparison.OrdinalIgnoreCase))
                {
                    return;
                }
            }
        }
        private void HandleUpdate()
        {
            Console.Clear();
            Console.WriteLine("===========================================================================");
            Console.WriteLine("                        UPDATE EXISTING ARTIFACT                           ");
            Console.WriteLine("===========================================================================");

            var artifacts = _service.GetAllArtifacts();

            if (artifacts.Count == 0)
            {
                Console.WriteLine("No artifacts currently registered in the inventory.");
                Pause();
                return;
            }

            // Display formatted table of registered artifacts
            Console.WriteLine($"{"#",-4} | {"ID",-10} | {"Artifact Name",-24} | {"Collection",-18} | {"Material",-12}");
            Console.WriteLine(new string('-', 75));

            for (int i = 0; i < artifacts.Count; i++)
            {
                var item = artifacts[i];
                string shortName = item.Name.Length > 22 ? item.Name[..22] + ".." : item.Name;
                string shortCol = item.CollectionCategory.Length > 16 ? item.CollectionCategory[..16] + ".." : item.CollectionCategory;
                string shortMat = item.Material.Length > 10 ? item.Material[..10] + ".." : item.Material;

                Console.WriteLine($"{i + 1,-4} | {item.ArtifactId,-10} | {shortName,-24} | {shortCol,-18} | {shortMat,-12}");
            }

            Console.WriteLine(new string('-', 75));
            Console.WriteLine("Enter the list number (1 - " + artifacts.Count + ") OR Artifact ID to update, or '0' to go back:");
            Console.Write("> ");

            string input = Console.ReadLine()?.Trim() ?? "";

            if (input == "0" || input.Equals("back", StringComparison.OrdinalIgnoreCase) || input.Equals("cancel", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("\nUpdate cancelled. Returning to Main Menu...");
                Pause();
                return;
            }

            Artifact? target = null;
            if (int.TryParse(input, out int listIndex) && listIndex >= 1 && listIndex <= artifacts.Count)
            {
                target = artifacts[listIndex - 1];
            }
            else
            {
                target = artifacts.Find(a => a.ArtifactId.Equals(input, StringComparison.OrdinalIgnoreCase));
            }

            if (target == null)
            {
                Console.WriteLine($"\nError: No artifact matched '{input}'.");
                Pause();
                return;
            }

            // Clone current values into a draft object so nothing is altered unless explicitly saved
            string originalId = target.ArtifactId;
            var draft = new Artifact
            {
                ArtifactId = target.ArtifactId,
                Name = target.Name,
                Description = target.Description,
                Origin = target.Origin,
                Material = target.Material,
                CollectionCategory = target.CollectionCategory,
                DateRegistered = target.DateRegistered
            };

            // Interactive field editor loop
            while (true)
            {
                Console.Clear();
                Console.WriteLine($"--- Editing Artifact: {originalId} ---");
                Console.WriteLine($"[1] Artifact ID : {draft.ArtifactId}");
                Console.WriteLine($"[2] Name        : {draft.Name}");
                Console.WriteLine($"[3] Description : {draft.Description}");
                Console.WriteLine($"[4] Origin      : {draft.Origin}");
                Console.WriteLine($"[5] Material    : {draft.Material}");
                Console.WriteLine($"[6] Collection  : {draft.CollectionCategory}");
                Console.WriteLine("---------------------------------------------");
                Console.WriteLine("Select [1-6] to edit a field, [S] to Save Changes, or [0] to Discard & Go Back:");
                Console.Write("> ");

                string choice = Console.ReadLine()?.Trim() ?? "";

                if (choice == "0" || choice.Equals("cancel", StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("\nChanges discarded. No updates saved.");
                    Pause();
                    return;
                }

                if (choice.Equals("S", StringComparison.OrdinalIgnoreCase))
                {
                    if (_service.UpdateArtifact(originalId, draft, out string resultMessage))
                    {
                        Console.WriteLine($"\n{resultMessage}");
                        Pause();
                        return;
                    }
                    else
                    {
                        Console.WriteLine($"\n{resultMessage}");
                        Console.WriteLine("Fix the conflicting field before saving.");
                        Pause();
                    }
                }
                else if (choice is "1" or "2" or "3" or "4" or "5" or "6")
                {
                    Console.WriteLine("(Press Enter to keep current value)");
                    switch (choice)
                    {
                        case "1":
                            Console.Write($"New Artifact ID [{draft.ArtifactId}]: ");
                            string id = Console.ReadLine()?.Trim() ?? "";
                            if (!string.IsNullOrEmpty(id)) draft.ArtifactId = id;
                            break;
                        case "2":
                            Console.Write($"New Name [{draft.Name}]: ");
                            string name = Console.ReadLine()?.Trim() ?? "";
                            if (!string.IsNullOrEmpty(name)) draft.Name = name;
                            break;
                        case "3":
                            Console.Write($"New Description [{draft.Description}]: ");
                            string desc = Console.ReadLine()?.Trim() ?? "";
                            if (!string.IsNullOrEmpty(desc)) draft.Description = desc;
                            break;
                        case "4":
                            Console.Write($"New Origin [{draft.Origin}]: ");
                            string origin = Console.ReadLine()?.Trim() ?? "";
                            if (!string.IsNullOrEmpty(origin)) draft.Origin = origin;
                            break;
                        case "5":
                            Console.Write($"New Material [{draft.Material}]: ");
                            string mat = Console.ReadLine()?.Trim() ?? "";
                            if (!string.IsNullOrEmpty(mat)) draft.Material = mat;
                            break;
                        case "6":
                            Console.Write($"New Collection Category [{draft.CollectionCategory}]: ");
                            string cat = Console.ReadLine()?.Trim() ?? "";
                            if (!string.IsNullOrEmpty(cat)) draft.CollectionCategory = cat;
                            break;
                    }
                }
            }
        }
        private void HandleRemove()
        {
            Console.Clear();
            Console.WriteLine("===========================================================================");
            Console.WriteLine("                            REMOVE ARTIFACT                                ");
            Console.WriteLine("===========================================================================");

            var artifacts = _service.GetAllArtifacts();

            if (artifacts.Count == 0)
            {
                Console.WriteLine("No artifacts currently registered in the inventory.");
                Pause();
                return;
            }

            // Display a formatted reference table of all current artifacts
            Console.WriteLine($"{"#",-4} | {"ID",-10} | {"Artifact Name",-24} | {"Collection",-18} | {"Material",-12}");
            Console.WriteLine(new string('-', 75));

            for (int i = 0; i < artifacts.Count; i++)
            {
                var item = artifacts[i];
                string shortName = item.Name.Length > 22 ? item.Name[..22] + ".." : item.Name;
                string shortCol = item.CollectionCategory.Length > 16 ? item.CollectionCategory[..16] + ".." : item.CollectionCategory;
                string shortMat = item.Material.Length > 10 ? item.Material[..10] + ".." : item.Material;

                Console.WriteLine($"{i + 1,-4} | {item.ArtifactId,-10} | {shortName,-24} | {shortCol,-18} | {shortMat,-12}");
            }

            Console.WriteLine(new string('-', 75));
            Console.WriteLine("Options:");
            Console.WriteLine("  - Enter the list number (1 - " + artifacts.Count + ") OR the Artifact ID (e.g., ART-001)");
            Console.WriteLine("  - Enter '0' to cancel and return to Main Menu");
            Console.Write("\nYour selection: ");

            string input = Console.ReadLine()?.Trim() ?? "";

            if (input == "0" || input.Equals("back", StringComparison.OrdinalIgnoreCase) || input.Equals("cancel", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("\nRemoval cancelled. Returning to Main Menu...");
                Pause();
                return;
            }

            // Resolve either a list index (1..N) or a direct Artifact ID
            string targetId = input;
            Artifact? selectedArtifact = null;

            if (int.TryParse(input, out int listIndex) && listIndex >= 1 && listIndex <= artifacts.Count)
            {
                selectedArtifact = artifacts[listIndex - 1];
                targetId = selectedArtifact.ArtifactId;
            }
            else
            {
                selectedArtifact = artifacts.Find(a => a.ArtifactId.Equals(input, StringComparison.OrdinalIgnoreCase));
            }

            if (selectedArtifact == null)
            {
                Console.WriteLine($"\nError: No artifact matched '{input}'.");
                Pause();
                return;
            }

            // Show full details of the selected item before confirming deletion
            Console.WriteLine("\nSelected Artifact for Removal:");
            Console.WriteLine($"  ID         : {selectedArtifact.ArtifactId}");
            Console.WriteLine($"  Name       : {selectedArtifact.Name}");
            Console.WriteLine($"  Collection : {selectedArtifact.CollectionCategory}");
            Console.WriteLine($"  Origin     : {selectedArtifact.Origin}");
            Console.WriteLine($"  Material   : {selectedArtifact.Material}");
            Console.Write($"\nAre you sure you want to remove '{selectedArtifact.Name}'? (Y/N): ");

            string confirm = Console.ReadLine()?.Trim() ?? "";
            if (!confirm.Equals("Y", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("\nAction aborted. No changes were made.");
                Pause();
                return;
            }

            _service.RemoveArtifact(targetId, out string resultMessage);
            Console.WriteLine($"\n{resultMessage}");
            Pause();
        }

        private void HandleUndoRemove()
        {
            _service.UndoLastRemove(out string resultMessage);
            Console.WriteLine($"\n{resultMessage}");
            Pause();
        }

        private static void Pause()
        {
            Console.WriteLine("\nPress Enter to return to the main menu...");
            Console.ReadLine();
        }
    }
}