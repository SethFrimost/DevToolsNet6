using System;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

namespace DevToolsNet
{
    public static class CsDocToMarkdown
    {
        private static string ExtractSummary(string xmlDoc)
        {
            var match = Regex.Match(xmlDoc, @"<summary>([\s\S]*?)</summary>");
            return match.Success ? match.Groups[1].Value.Trim().Replace("\n", " ").Replace("\r", " ") : "";
        }

        public static string ConvertClassDocToMarkdown(string filePath)
        {
            string fileContent = File.ReadAllText(filePath);

            // Extraer la documentación XML de la clase principal
            var classDocMatch = Regex.Match(
                fileContent,
                @"/// <summary>([\s\S]*?)</summary>([\s\S]*?)(public|internal|protected|private)?\s*(class|struct|interface)\s+(\w+)",
                RegexOptions.Multiline);

            if (!classDocMatch.Success)
            {
                return "No se encontró documentación XML de clase en el archivo.";
            }

            string summary = classDocMatch.Groups[1].Value.Trim();
            string className = classDocMatch.Groups[5].Value.Trim();

            // Buscar <typeparam> y <param> opcionales de la clase
            var typeParamMatches = Regex.Matches(fileContent, @"/// <typeparam name=""([^""]+)"">([\s\S]*?)</typeparam>");
            var paramMatches = Regex.Matches(fileContent, @"/// <param name=""([^""]+)"">([\s\S]*?)</param>");

            var sb = new StringBuilder();
            sb.AppendLine($"# {className}");
            sb.AppendLine();
            sb.AppendLine(summary);
            sb.AppendLine();

            if (typeParamMatches.Count > 0)
            {
                sb.AppendLine("**Parámetros de tipo:**");
                foreach (Match m in typeParamMatches)
                    sb.AppendLine($"- `{m.Groups[1].Value}`: {m.Groups[2].Value.Trim()}");
                sb.AppendLine();
            }

            // --- PROPIEDADES ---
            var propertyMatches = Regex.Matches(
                fileContent,
                @"(/// <summary>[\s\S]*?</summary>[\s\S]*?)(public|protected|internal|private)\s+([\w<>\[\], ]+)\s+(\w+)\s*\{",
                RegexOptions.Multiline);

            if (propertyMatches.Count > 0)
            {
                sb.AppendLine("## Propiedades");
                sb.AppendLine();
                sb.AppendLine("| Nombre | Tipo | Descripción |");
                sb.AppendLine("|--------|------|-------------|");
                foreach (Match m in propertyMatches)
                {
                    string propDoc = ExtractSummary(m.Groups[1].Value);
                    string propType = m.Groups[3].Value.Trim();
                    string propName = m.Groups[4].Value.Trim();
                    sb.AppendLine($"| `{propName}` | `{propType}` | {propDoc} |");
                }
                sb.AppendLine();
            }

            // --- MÉTODOS ---
            var methodMatches = Regex.Matches(
                fileContent,
                @"(/// <summary>[\s\S]*?</summary>[\s\S]*?)(public|protected|internal|private)\s+([\w<>\[\], ]+)\s+(\w+)\s*\(([^\)]*)\)\s*(\{?|=>)",
                RegexOptions.Multiline);

            if (methodMatches.Count > 0)
            {
                sb.AppendLine("## Métodos");
                sb.AppendLine();
                sb.AppendLine("| Nombre | Retorno | Descripción |");
                sb.AppendLine("|--------|---------|-------------|");
                foreach (Match m in methodMatches)
                {
                    string methodDoc = ExtractSummary(m.Groups[1].Value);
                    string returnType = m.Groups[3].Value.Trim();
                    string methodName = m.Groups[4].Value.Trim();
                    sb.AppendLine($"| `{methodName}` | `{returnType}` | {methodDoc} |");
                }
                sb.AppendLine();
            }

            // Copiar al portapapeles
            //return  (sb.ToString());
            return sb.ToString();
        }
    }
}