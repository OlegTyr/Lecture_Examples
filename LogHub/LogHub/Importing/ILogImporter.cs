namespace LogHub.Importing;

public interface ILogImporter
{
    IEnumerable<string> Import();
}