namespace AmbesaSql.Specifications.LocalSite;

public sealed class RepositoryFolders(string root)
{
    private const string SOLUTION_FILE = "AmbesaSql.Specifications.slnx";

    public string Site => Path.Combine(root, "site");

    public string Pdf => Path.Combine(Site, "pdf");

    public string PrintedPagesFile => Path.Combine(root, "printed-pages.json");

    public static RepositoryFolders Find(string startFolder)
    {
        DirectoryInfo? folder = new(startFolder);
        while (folder is not null && !File.Exists(Path.Combine(folder.FullName, SOLUTION_FILE)))
        {
            folder = folder.Parent;
        }

        if (folder is null)
        {
            throw new DirectoryNotFoundException($"{SOLUTION_FILE} was not found above {startFolder}.");
        }

        return new RepositoryFolders(folder.FullName);
    }
}
