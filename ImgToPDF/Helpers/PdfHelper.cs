using Microsoft.AspNetCore.Components.Forms;
using System.Diagnostics;

namespace ImgToPDF.Helpers
{
    public static class PdfHelper
    {
        public static byte[] ConvertPDF(string? inputFilePath, byte[]? inputFileBytes) 
        {
            if(string.IsNullOrEmpty(inputFilePath) && inputFileBytes == null)
                throw new ArgumentException("Nenhum dado foi fornecido.");

            if(inputFileBytes != null)
            {
                inputFilePath = Path.GetTempFileName();
                File.WriteAllBytes(inputFilePath, inputFileBytes);
            }

            string outputFilePath = Path.ChangeExtension(inputFilePath, ".pdf");

            var processInfo = new System.Diagnostics.ProcessStartInfo
            {
                FileName = "libreoffice",
                Arguments = $"--headless --convert-to pdf --outdir {Path.GetDirectoryName(outputFilePath)} {Path.GetDirectoryName(inputFilePath)} ",
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            using (var process = Process.Start(processInfo))
            {
                process.WaitForExit();
                if (process.ExitCode != 0)
                {
                    string error = process.StandardError.ReadToEnd();
                    throw new Exception($"Erro ao converter para PDF: {error}");
                }
            }

            var pdfBytes = File.ReadAllBytes(outputFilePath);

            if (inputFileBytes != null && File.Exists(inputFilePath))
            {
                File.Delete(inputFilePath);
            }

            if (File.Exists(outputFilePath))
            {
                File.Delete(outputFilePath);
            }

            return pdfBytes;
        }
    }
}
