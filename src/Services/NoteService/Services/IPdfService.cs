using NoteService.Models;

namespace NoteService.Services
{
    public interface IPdfService
    {
        Task<string> GeneratePdfAsync(Note note);
        void DeletePdf(string? pdfPath);
    }
}
