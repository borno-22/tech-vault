using System.IO.Compression;
using System.Text;
using Microsoft.EntityFrameworkCore;
using TechVault.Enums;

namespace TechVault.Data.Seed
{
    public static class DigitalAssetInitializer
    {
        public static async Task EnsureSampleAssetsAsync(IServiceProvider services)
        {
            using var scope = services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<TechVaultDbContext>();
            var env = scope.ServiceProvider.GetRequiredService<IWebHostEnvironment>();
            var config = scope.ServiceProvider.GetRequiredService<IConfiguration>();

            var configuredPath = config["DigitalAssets:StoragePath"] ?? "App_Data/DigitalAssets";
            var storageRoot = Path.GetFullPath(Path.Combine(env.ContentRootPath, configuredPath));
            Directory.CreateDirectory(storageRoot);

            var downloadProducts = await context.Products
                .AsNoTracking()
                .Where(p => p.ProductType == ProductType.DigitalDownload &&
                            !string.IsNullOrWhiteSpace(p.DownloadFilePath))
                .Select(p => new { p.Name, p.SKU, p.DownloadFilePath })
                .ToListAsync();

            foreach (var item in downloadProducts)
            {
                var cleanedRelative = item.DownloadFilePath!
                    .TrimStart('/', '\\')
                    .Replace('/', Path.DirectorySeparatorChar);

                var fullPath = Path.GetFullPath(Path.Combine(storageRoot, cleanedRelative));

                // Guard against path traversal and avoid overwriting existing or admin-uploaded files
                if (!fullPath.StartsWith(storageRoot, StringComparison.OrdinalIgnoreCase) || File.Exists(fullPath))
                {
                    continue;
                }

                var dir = Path.GetDirectoryName(fullPath);
                if (!string.IsNullOrEmpty(dir))
                {
                    Directory.CreateDirectory(dir);
                }

                var ext = Path.GetExtension(fullPath).ToLowerInvariant();
                switch (ext)
                {
                    case ".pdf":
                        WriteSamplePdf(fullPath, item.Name, item.SKU);
                        break;
                    case ".zip":
                        WriteSampleZip(fullPath, item.Name, item.SKU);
                        break;
                    case ".stl":
                        WriteSampleStl(fullPath, item.Name, item.SKU);
                        break;
                    default:
                        await File.WriteAllTextAsync(
                            fullPath,
                            $"TechVault Sample Digital Asset\nProduct: {item.Name}\nSKU: {item.SKU}\nGenerated: {DateTime.UtcNow:O}\n");
                        break;
                }
            }
        }

        private static void WriteSamplePdf(string filePath, string productName, string sku)
        {
            string safeTitle = EscapePdfText(productName);
            string safeSku = EscapePdfText(sku);

            var contentStream = new StringBuilder();
            contentStream.AppendLine("BT");
            contentStream.AppendLine("/F1 18 Tf");
            contentStream.AppendLine("50 730 Td");
            contentStream.AppendLine("(TechVault Digital Asset Sample) Tj");
            contentStream.AppendLine("0 -32 Td");
            contentStream.AppendLine("/F1 13 Tf");
            contentStream.AppendLine($"(Product: {safeTitle}) Tj");
            contentStream.AppendLine("0 -22 Td");
            contentStream.AppendLine($"(SKU: {safeSku}) Tj");
            contentStream.AppendLine("0 -30 Td");
            contentStream.AppendLine("/F1 11 Tf");
            contentStream.AppendLine("(This verified sample PDF is streamed securely from App_Data/DigitalAssets.) Tj");
            contentStream.AppendLine("0 -18 Td");
            contentStream.AppendLine("(Direct public URL access is blocked outside wwwroot.) Tj");
            contentStream.AppendLine("ET");

            byte[] streamBytes = Encoding.ASCII.GetBytes(contentStream.ToString());

            using var ms = new MemoryStream();
            void WriteAscii(string text)
            {
                var bytes = Encoding.ASCII.GetBytes(text);
                ms.Write(bytes, 0, bytes.Length);
            }

            WriteAscii("%PDF-1.4\n");

            var offsets = new List<long> { 0 }; // Object 0

            offsets.Add(ms.Position);
            WriteAscii("1 0 obj\n<< /Type /Catalog /Pages 2 0 R >>\nendobj\n");

            offsets.Add(ms.Position);
            WriteAscii("2 0 obj\n<< /Type /Pages /Kids [3 0 R] /Count 1 >>\nendobj\n");

            offsets.Add(ms.Position);
            WriteAscii("3 0 obj\n<< /Type /Page /Parent 2 0 R /MediaBox [0 0 612 792] /Contents 4 0 R /Resources << /Font << /F1 5 0 R >> >> >>\nendobj\n");

            offsets.Add(ms.Position);
            WriteAscii($"4 0 obj\n<< /Length {streamBytes.Length} >>\nstream\n");
            ms.Write(streamBytes, 0, streamBytes.Length);
            WriteAscii("\nendstream\nendobj\n");

            offsets.Add(ms.Position);
            WriteAscii("5 0 obj\n<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica >>\nendobj\n");

            long xrefStart = ms.Position;
            WriteAscii($"xref\n0 {offsets.Count}\n");
            WriteAscii("0000000000 65535 f \n");
            for (int i = 1; i < offsets.Count; i++)
            {
                WriteAscii($"{offsets[i]:D10} 00000 n \n");
            }

            WriteAscii($"trailer\n<< /Size {offsets.Count} /Root 1 0 R >>\nstartxref\n{xrefStart}\n%%EOF\n");

            File.WriteAllBytes(filePath, ms.ToArray());
        }

        private static string EscapePdfText(string input)
        {
            var sb = new StringBuilder(input.Length);
            foreach (char ch in input)
            {
                if (ch is '\\' or '(' or ')')
                {
                    sb.Append('\\').Append(ch);
                }
                else if (ch >= 32 && ch <= 126)
                {
                    sb.Append(ch);
                }
            }
            return sb.ToString();
        }

        private static void WriteSampleZip(string filePath, string productName, string sku)
        {
            using var archive = ZipFile.Open(filePath, ZipArchiveMode.Create);

            var readmeEntry = archive.CreateEntry("README.txt");
            using (var writer = new StreamWriter(readmeEntry.Open(), Encoding.UTF8))
            {
                writer.WriteLine("========================================");
                writer.WriteLine(" TechVault Digital Package (Sample ZIP) ");
                writer.WriteLine("========================================");
                writer.WriteLine($"Product : {productName}");
                writer.WriteLine($"SKU     : {sku}");
                writer.WriteLine($"Created : {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss} UTC");
                writer.WriteLine();
                writer.WriteLine("Delivered securely via TechVault Digital Library.");
            }

            var manifestEntry = archive.CreateEntry("manifest.json");
            using (var writer = new StreamWriter(manifestEntry.Open(), Encoding.UTF8))
            {
                writer.WriteLine("{");
                writer.WriteLine($"  \"sku\": \"{sku.Replace("\"", "\\\"")}\",");
                writer.WriteLine($"  \"package\": \"{productName.Replace("\"", "\\\"")}\",");
                writer.WriteLine("  \"version\": \"1.0.0\",");
                writer.WriteLine("  \"source\": \"TechVault\"");
                writer.WriteLine("}");
            }
        }

        private static void WriteSampleStl(string filePath, string productName, string sku)
        {
            // Valid ASCII STL 40x40x12 mm enclosure baseplate openable in Windows 3D Viewer / Cura / PrusaSlicer
            const string stlContent = """
                solid TechVaultSampleCase
                  facet normal 0 0 -1
                    outer loop
                      vertex 0 0 0
                      vertex 40 40 0
                      vertex 40 0 0
                    endloop
                  endfacet
                  facet normal 0 0 -1
                    outer loop
                      vertex 0 0 0
                      vertex 0 40 0
                      vertex 40 40 0
                    endloop
                  endfacet
                  facet normal 0 0 1
                    outer loop
                      vertex 0 0 12
                      vertex 40 0 12
                      vertex 40 40 12
                    endloop
                  endfacet
                  facet normal 0 0 1
                    outer loop
                      vertex 0 0 12
                      vertex 40 40 12
                      vertex 0 40 12
                    endloop
                  endfacet
                  facet normal 0 -1 0
                    outer loop
                      vertex 0 0 0
                      vertex 40 0 0
                      vertex 40 0 12
                    endloop
                  endfacet
                  facet normal 0 -1 0
                    outer loop
                      vertex 0 0 0
                      vertex 40 0 12
                      vertex 0 0 12
                    endloop
                  endfacet
                  facet normal 0 1 0
                    outer loop
                      vertex 0 40 0
                      vertex 40 40 12
                      vertex 40 40 0
                    endloop
                  endfacet
                  facet normal 0 1 0
                    outer loop
                      vertex 0 40 0
                      vertex 0 40 12
                      vertex 40 40 12
                    endloop
                  endfacet
                  facet normal -1 0 0
                    outer loop
                      vertex 0 0 0
                      vertex 0 0 12
                      vertex 0 40 12
                    endloop
                  endfacet
                  facet normal -1 0 0
                    outer loop
                      vertex 0 0 0
                      vertex 0 40 12
                      vertex 0 40 0
                    endloop
                  endfacet
                  facet normal 1 0 0
                    outer loop
                      vertex 40 0 0
                      vertex 40 40 12
                      vertex 40 0 12
                    endloop
                  endfacet
                  facet normal 1 0 0
                    outer loop
                      vertex 40 0 0
                      vertex 40 40 0
                      vertex 40 40 12
                    endloop
                  endfacet
                endsolid TechVaultSampleCase
                """;

            File.WriteAllText(filePath, stlContent + Environment.NewLine, Encoding.ASCII);
        }
    }
}