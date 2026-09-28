namespace Aurora.Core.IO;

public interface IFileSystem
{
    bool Exists(string path);
    string ReadAllText(string path);
    Stream OpenRead(string path);
}
