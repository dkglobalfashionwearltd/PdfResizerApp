//using System;
//using System.Collections.Generic;
//using System.IO;
//using System.Linq;
//using PdfSharpCore.Drawing;
//using PdfSharpCore.Pdf;
//using PdfSharpCore.Pdf.IO;

//class Program
//{
//    static readonly Dictionary<string, (double w, double h)> Sizes = new(StringComparer.OrdinalIgnoreCase)
//    {
//        ["A4"] = (595, 842),
//        ["A5"] = (420, 595),
//        ["Letter"] = (612, 792),
//        ["Legal"] = (612, 1008),
//    };

//    static int Main(string[] args)
//    {
//        string folderPath;

//        // Ask user for folder if no arguments
//        if (args.Length == 0)
//        {
//            Console.WriteLine("Enter folder path to scan for PDFs:");
//            folderPath = Console.ReadLine() ?? "";
//            if (!Directory.Exists(folderPath))
//            {
//                Console.WriteLine("Folder does not exist!");
//                return 1;
//            }
//        }
//        else
//        {
//            folderPath = args[0];
//            if (!Directory.Exists(folderPath))
//            {
//                Console.WriteLine($"Folder does not exist: {folderPath}");
//                return 1;
//            }
//        }

//        // Scan for PDFs in folder
//        var pdfFiles = Directory.GetFiles(folderPath, "*.pdf");
//        if (pdfFiles.Length == 0)
//        {
//            Console.WriteLine("No PDF files found in the folder!");
//            return 2;
//        }

//        Console.WriteLine("Found the following PDFs:");
//        for (int i = 0; i < pdfFiles.Length; i++)
//        {
//            Console.WriteLine($"{i + 1}. {Path.GetFileName(pdfFiles[i])} ({new FileInfo(pdfFiles[i]).Length / 1024} KB)");
//        }

//        Console.WriteLine("Select a PDF by number (or press Enter to choose the largest):");
//        string? choice = Console.ReadLine();
//        string inputPath;

//        if (string.IsNullOrWhiteSpace(choice))
//        {
//            // Pick largest by default
//            inputPath = pdfFiles.OrderByDescending(f => new FileInfo(f).Length).First();
//            Console.WriteLine($"Automatically selected largest PDF: {Path.GetFileName(inputPath)}");
//        }
//        else if (int.TryParse(choice, out int index) && index >= 1 && index <= pdfFiles.Length)
//        {
//            inputPath = pdfFiles[index - 1];
//        }
//        else
//        {
//            Console.WriteLine("Invalid selection!");
//            return 3;
//        }

//        // Ask for desired size
//        Console.WriteLine("Enter target size (A4, A5, Letter, Legal) [default A4]:");
//        string? sizeInput = Console.ReadLine();
//        string sizeName = string.IsNullOrWhiteSpace(sizeInput) ? "A4" : sizeInput;

//        if (!Sizes.TryGetValue(sizeName, out var target))
//        {
//            Console.WriteLine($"Invalid size '{sizeName}', defaulting to A4.");
//            target = Sizes["A4"];
//            sizeName = "A4";
//        }

//        // Ask if landscape
//        Console.WriteLine("Landscape? (y/N):");
//        string? landscapeInput = Console.ReadLine();
//        bool landscape = !string.IsNullOrWhiteSpace(landscapeInput) && landscapeInput.Trim().ToLower() == "y";

//        double targetW = landscape ? target.h : target.w;
//        double targetH = landscape ? target.w : target.h;

//        // Output path
//        string outputPath = Path.Combine(folderPath, Path.GetFileNameWithoutExtension(inputPath) + $"_{sizeName}{(landscape ? "_landscape" : "")}.pdf");

//        try
//        {
//            using var srcDoc = PdfReader.Open(inputPath, PdfDocumentOpenMode.Import);
//            using var form = XPdfForm.FromFile(inputPath);
//            using var outDoc = new PdfDocument();

//            for (int i = 0; i < srcDoc.Pages.Count; i++)
//            {
//                form.PageNumber = i + 1;

//                var newPage = outDoc.AddPage();
//                newPage.Width = targetW;
//                newPage.Height = targetH;

//                using var gfx = XGraphics.FromPdfPage(newPage);

//                double scale = Math.Min(targetW / form.PointWidth, targetH / form.PointHeight);
//                double dx = (targetW - form.PointWidth * scale) / 2.0;
//                double dy = (targetH - form.PointHeight * scale) / 2.0;

//                gfx.DrawImage(form, dx, dy, form.PointWidth * scale, form.PointHeight * scale);
//            }

//            outDoc.Save(outputPath);
//            Console.WriteLine($"✅ Resized PDF saved to: {outputPath}");
//        }
//        catch (Exception ex)
//        {
//            Console.WriteLine("Error while resizing PDF:");
//            Console.WriteLine(ex);
//            return 4;
//        }

//        Console.WriteLine("Press any key to exit...");
//        Console.ReadKey();
//        return 0;
//    }
//}

using System;
using System.Diagnostics;
using System.IO;

class Program
{
    static void Main()
    {
        Console.WriteLine("Enter folder path containing PDFs:");
        string folder = Console.ReadLine() ?? "";
        if (!Directory.Exists(folder))
        {
            Console.WriteLine("Folder does not exist!");
            return;
        }

        var pdfFiles = Directory.GetFiles(folder, "*.pdf");
        if (pdfFiles.Length == 0)
        {
            Console.WriteLine("No PDF files found in folder!");
            return;
        }

        Console.WriteLine("Found PDFs:");
        for (int i = 0; i < pdfFiles.Length; i++)
        {
            Console.WriteLine($"{i + 1}. {Path.GetFileName(pdfFiles[i])} ({new FileInfo(pdfFiles[i]).Length / 1024 / 1024} MB)");
        }

        Console.WriteLine("Choose PDF by number (or press Enter to pick largest):");
        string? choice = Console.ReadLine();
        string inputPdf;

        if (string.IsNullOrWhiteSpace(choice))
        {
            inputPdf = pdfFiles.OrderByDescending(f => new FileInfo(f).Length).First();
        }
        else if (int.TryParse(choice, out int idx) && idx >= 1 && idx <= pdfFiles.Length)
        {
            inputPdf = pdfFiles[idx - 1];
        }
        else
        {
            Console.WriteLine("Invalid selection");
            return;
        }

        Console.WriteLine("Target size (A4, A5, Letter) [default A4]:");
        string sizeInput = Console.ReadLine() ?? "A4";

        double width = 595, height = 842; // default A4 points
        switch (sizeInput.ToUpper())
        {
            case "A5": width = 420; height = 595; break;
            case "LETTER": width = 612; height = 792; break;
        }

        Console.WriteLine("Landscape? (y/N):");
        string? landscapeInput = Console.ReadLine();
        bool landscape = !string.IsNullOrWhiteSpace(landscapeInput) && landscapeInput.Trim().ToLower() == "y";
        if (landscape) (width, height) = (height, width);

        string outputPdf = Path.Combine(folder, Path.GetFileNameWithoutExtension(inputPdf) + $"_{sizeInput}{(landscape ? "_landscape" : "")}.pdf");

        // Ghostscript path (update if different)
        string gsPath = @"C:\Program Files\gs\gs10.05.1\bin\gswin64c.exe";
        if (!File.Exists(gsPath))
        {
            Console.WriteLine($"Ghostscript not found at: {gsPath}");
            return;
        }

        // Build Ghostscript arguments
        string gsArgs = $"-sDEVICE=pdfwrite -dCompatibilityLevel=1.4 -dPDFSETTINGS=/ebook " +
                        $"-dDEVICEWIDTHPOINTS={width} -dDEVICEHEIGHTPOINTS={height} -dFIXEDMEDIA -dPDFFitPage " +
                        $"-dNOPAUSE -dQUIET -dBATCH -sOutputFile=\"{outputPdf}\" \"{inputPdf}\"";

        Console.WriteLine("Processing PDF...");

        try
        {
            var psi = new ProcessStartInfo
            {
                FileName = gsPath,
                Arguments = gsArgs,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            using var process = Process.Start(psi);
            process.WaitForExit();

            Console.WriteLine($"✅ Done! Resized & compressed PDF saved to: {outputPdf}");
            Console.WriteLine($"Original size: {new FileInfo(inputPdf).Length / 1024 / 1024} MB");
            Console.WriteLine($"New size: {new FileInfo(outputPdf).Length / 1024 / 1024} MB");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error processing PDF:");
            Console.WriteLine(ex);
        }

        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
    }
}

