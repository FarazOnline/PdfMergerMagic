using PdfSharpCore.Pdf;
using PdfSharpCore.Pdf.IO;

string[] filesToMerge = { @"D:\eLab\PdfMerger\PdfMergerMagic\Sample\Faraz Jazz.pdf", @"D:\eLab\PdfMerger\PdfMergerMagic\Sample\Faraz Ufone.pdf" };
string outputPath = @"D:\eLab\PdfMerger\PdfMergerMagic\Sample\JazzUfone.pdf";

using (PdfDocument outputDocument = new PdfDocument())
{
    foreach (string file in filesToMerge)
    {
        using (PdfDocument inputDocument = PdfReader.Open(file, PdfDocumentOpenMode.Import))
        {
            for (int i = 0; i < inputDocument.PageCount; i++)
            {
                outputDocument.AddPage(inputDocument.Pages[i]);
            }
        }
    }
    outputDocument.Save(outputPath);
}
