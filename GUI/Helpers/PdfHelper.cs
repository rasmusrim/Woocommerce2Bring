using System.IO;
using System.Net.Http;
using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;

namespace GUI.Helpers;

public class PdfHelper
{
    public async Task DownloadAndMergePdf(List<string> pdfUrls, string outputFilePath)
    {
        var mergedPdf = new PdfDocument();
        using var httpClient = new HttpClient();

        foreach (var pdfUrl in pdfUrls)
        {
            await using var pdfStream = new MemoryStream(await httpClient.GetByteArrayAsync(pdfUrl));
            var pdfDocument = PdfReader.Open(pdfStream, PdfDocumentOpenMode.Import);

            foreach (var page in pdfDocument.Pages)
            {
                mergedPdf.AddPage(page);
            }
        }

        mergedPdf.Save(outputFilePath);
    }
}
