using MuseumArtifactSystem.Data;
using MuseumArtifactSystem.Logic;
using MuseumArtifactSystem.UI;

var repository = new ArtifactRepository("artifacts.json");
var service = new MuseumService(repository);
var menu = new ConsoleMenu(service);

menu.Run();