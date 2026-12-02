using System;

namespace SolidRefactoringLab
{
    // OCP: Abstraction for report formatting.
    // New formats (like Excel) can be added via new classes without modifying existing code.
    public interface IReportFormatter
    {
        void FormatReport();
    }

    public class PdfFormatter : IReportFormatter
    {
        public void FormatReport()
        {
            Console.WriteLine("Formatting report as a PDF...");
        }
    }

    public class WordFormatter : IReportFormatter
    {
        public void FormatReport()
        {
            Console.WriteLine("Formatting report as a Word Document...");
        }
    }

    public class PlainTextFormatter : IReportFormatter
    {
        public void FormatReport()
        {
            Console.WriteLine("Formatting report as plain text...");
        }
    }

    // SRP & OCP: Only coordinates report generation using an injected IReportFormatter.
    public class ReportManager(IReportFormatter formatter)
    {
        private readonly IReportFormatter _formatter = formatter ?? throw new ArgumentNullException(nameof(formatter));

       public string ReportData { get; set; } = string.Empty;

        public void GenerateReport()
        {
            _formatter.FormatReport();
        }
    }

    // SRP: Dedicated class solely responsible for saving report output to a file.
    public class ReportSaver
    {
        public void SaveToFile(string filename)
        {
            Console.WriteLine($"Saving report data to {filename}...");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // 1. Choose the formatter (OCP)
            IReportFormatter formatter = new PdfFormatter();

            // 2. Pass it to the manager
            ReportManager manager = new ReportManager(formatter);
            manager.GenerateReport();

            // 3. Use the dedicated saver (SRP)
            ReportSaver saver = new ReportSaver();
            saver.SaveToFile("Q1_Report.pdf");
        }
    }
}