namespace Aurora.Core.IO;

public class DefaultFileSystem : IFileSystem
{
    public bool Exists(string path) => File.Exists(path);

    public string ReadAllText(string path) => File.ReadAllText(path);

    public Stream OpenRead(string path) => File.OpenRead(path);
}
