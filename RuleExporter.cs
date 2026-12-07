using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace HuorongNetBlock
{
    internal static class RuleExporter
    {
        public static async Task SaveAsync(string destination, IReadOnlyList<Executable> files)
        {
            long timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            var document = new
            {
                ver = "6.0",
                tag = "appnetctrl",
                data = files.Select(file => new { procname = file.FullPath, block = true, time = timestamp }).ToArray()
            };
            var serializer = new JavaScriptSerializer { MaxJsonLength = int.MaxValue };
            string temporaryPath = Path.Combine(Path.GetDirectoryName(destination),
                "." + Guid.NewGuid().ToString("N") + ".tmp");

            try
            {
                using (var stream = new FileStream(temporaryPath, FileMode.CreateNew, FileAccess.Write,
                           FileShare.None, 4096, useAsync: true))
                using (var writer = new StreamWriter(stream, new UTF8Encoding(false)))
                    await writer.WriteAsync(serializer.Serialize(document)).ConfigureAwait(false);

                if (File.Exists(destination))
                    File.Replace(temporaryPath, destination, null);
                else
                    File.Move(temporaryPath, destination);
            }
            finally
            {
                File.Delete(temporaryPath);
            }
        }
    }

    public sealed class Executable
    {
        public Executable(string fullPath)
        {
            FullPath = fullPath;
        }

        public string FullPath { get; private set; }
        public string Name { get { return Path.GetFileName(FullPath); } }
    }
}
