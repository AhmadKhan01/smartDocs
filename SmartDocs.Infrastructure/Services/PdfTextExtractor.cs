using System.Text;
using SmartDocs.Application.Interfaces;
using UglyToad.PdfPig;
using UglyToad.PdfPig.Content;

namespace SmartDocs.Infrastructure.Services;

public class PdfTextExtractor : IPdfTextExtractor
{
    public Task<string> ExtractTextAsync(Stream pdfStream)
    {
        using var pdfDocument = PdfDocument.Open(pdfStream);
        var textBuilder = new StringBuilder();
        foreach (Page page in pdfDocument.GetPages())
        {
            textBuilder.AppendLine(page.Text);
        }
        return Task.FromResult(textBuilder.ToString());
    }
}