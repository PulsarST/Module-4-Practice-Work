using System.Numerics;

namespace module4cw;

public interface IDocument
{
    void Open();
}

public class Report : IDocument
{
    public void Open()
    {
        Console.WriteLine("opening report");
    }
}

public class Letter : IDocument
{
    public void Open()
    {
        Console.WriteLine("opening letter");
    }
}

public class Resume : IDocument
{
    public void Open()
    {
        Console.WriteLine("opening resume");
    }
}

public class Invoice : IDocument
{
    public void Open()
    {
        Console.WriteLine("opening invoice");
    }
}

public interface IDocumentCreator
{
    IDocument DocumentCreator();
}

public class ReportCreator : IDocumentCreator
{
    public IDocument DocumentCreator()
    {
        return new Report();
    }
}

public class LetterCreator : IDocumentCreator
{
    public IDocument DocumentCreator()
    {
        return new Letter();
    }
}

public class ResumeCreator : IDocumentCreator
{
    public IDocument DocumentCreator()
    {
        return new Resume();
    }
}

public class InvoiceCreator : IDocumentCreator
{
    public IDocument DocumentCreator()
    {
        return new Invoice();
    }
}

public class Program
{
    public static void Main(string[] args)
    {
        Console.Write("Enter what's type of document do you want ?\n> ");
        string? choice = Console.ReadLine();

        switch (choice)
        {
            case "resume":
                var resume = new ResumeCreator().DocumentCreator();
                resume.Open();
                break;
            case "letter":
                var letter = new LetterCreator().DocumentCreator();
                letter.Open();
                break;
            case "report":
                var report = new ReportCreator().DocumentCreator();
                report.Open();
                break;
            case "invoice":
                var invoice = new InvoiceCreator().DocumentCreator();
                invoice.Open();
                break;
            default:
                Console.WriteLine("invalid input");
                break;
        }
    }
}
