using System.IO.Compression;
using System.Text;

namespace SAD.Web.Services
{
    // Packs the mod files in a folder named after the mod, ready to be extracted into the game's mod folder
    public static class ModZip
    {
        public static byte[] Create(string modName, string metadata, string items)
        {
            using MemoryStream stream = new();
            using (ZipArchive archive = new(stream, ZipArchiveMode.Create, leaveOpen: true))
            {
                Add(archive, $"{modName}/metadata.lua", metadata);
                Add(archive, $"{modName}/items.lua", items);
            }
            return stream.ToArray();
        }

        private static void Add(ZipArchive archive, string path, string content)
        {
            ZipArchiveEntry entry = archive.CreateEntry(path, CompressionLevel.Optimal);
            using StreamWriter writer = new(entry.Open(), new UTF8Encoding(false));
            writer.Write(content);
        }
    }
}
