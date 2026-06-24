namespace Lab4_FactoryMethod
{
    public abstract class Report{
        public abstract void Generate();}
    public class PdfReport : Report{
        public override void Generate() => Console.WriteLine("Звіт успішно згенеровано у форматі PDF.");}
    public class HtmlReport : Report{
        public override void Generate() => Console.WriteLine("Звіт успішно згенеровано у форматі HTML.");}
    public class CsvReport : Report{
        public override void Generate() => Console.WriteLine("Звіт успішно згенеровано у форматі CSV.");}
    public abstract class ReportFactory{
        public abstract Report CreateReport();}
    public class PdfReportFactory : ReportFactory{
        public override Report CreateReport() => new PdfReport();}
    public class HtmlReportFactory : ReportFactory{
        public override Report CreateReport() => new HtmlReport();}
    public class CsvReportFactory : ReportFactory{
        public override Report CreateReport() => new CsvReport();}
    class Program{
        static void Main(string[] args){
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("--- Тестування патерну Factory Method ---");
            ReportFactory pdfFactory = new PdfReportFactory();
            Report pdf = pdfFactory.CreateReport();
            pdf.Generate();
            ReportFactory csvFactory = new CsvReportFactory();
            Report csv = csvFactory.CreateReport();
            csv.Generate();}}}
