using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using Shared.Events;
using System.IO;
using System.Threading.Tasks;

namespace PDFWorker.Services
{
    public class PdfGenerator
    {
        public async Task<string> GenerateAsync(NoteCreatedEvent evt)
        {
            QuestPDF.Settings.License = LicenseType.Community;

            var fileName = $"{evt.Title}.pdf";
            var outputDir = Path.Combine(AppContext.BaseDirectory, "GeneratedPdfs");
            var fullPath = Path.Combine(outputDir, fileName);

            Directory.CreateDirectory(outputDir);

            var document = new NoteDocument(evt);
            document.GeneratePdf(fullPath);

            // ✅ IMPORTANT: return ONLY filename
            return fileName;
        }
    }
}
