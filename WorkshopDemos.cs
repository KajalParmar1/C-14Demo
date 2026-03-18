namespace LanguageWorkshop;

public static class WorkshopRunner
{
    public static void RunAll()
    {
        Console.WriteLine("1) Records and with‑expressions");
        RecordsAndWithExpressions();

        Console.WriteLine();
        Console.WriteLine("2) Required members and init‑only props");
        RequiredMembersDemo();

        Console.WriteLine();
        Console.WriteLine("3) Rich pattern matching");
        PatternMatchingDemo();

        Console.WriteLine();
        Console.WriteLine("4) Collection expressions and list patterns");
        CollectionAndListPatternsDemo();

        Console.WriteLine();
        Console.WriteLine("5) Primary constructor types");
        PrimaryConstructorDemo();
    }

    private static void RecordsAndWithExpressions()
    {
        var attendee = new WorkshopAttendee("Kajal", "Intermediate");
        var upgraded = attendee with { Level = "Advanced" };

        Console.WriteLine($"Original attendee : {attendee}");
        Console.WriteLine($"Upgraded attendee : {upgraded}");
        Console.WriteLine($"Reference equality: {ReferenceEquals(attendee, upgraded)}");
        Console.WriteLine($"Value equality    : {attendee == upgraded}");
    }

    private static void RequiredMembersDemo()
    {
        var options = new EditorOptions
        {
            ColorScheme = "Solarized Dark",
            FontSize = 14
        };

        Console.WriteLine($"Editor theme : {options.ColorScheme}");
        Console.WriteLine($"Font size    : {options.FontSize}");
        Console.WriteLine($"Language     : {options.Language}");
    }

    private static void PatternMatchingDemo()
    {
        Console.WriteLine(ClassifySession(new Session("Intro to C#", 60)));
        Console.WriteLine(ClassifySession(new Session("Deep dive: async", 120)));
        Console.WriteLine(ClassifySession(new Session("Lightning talks", 25)));

        static string ClassifySession(Session session) => session.DurationMinutes switch
        {
            <= 30 => $"'{session.Title}' is a lightning session",
            <= 75 => $"'{session.Title}' is a standard session",
            _ => $"'{session.Title}' is an extended workshop"
        };
    }

    private static void CollectionAndListPatternsDemo()
    {
        int[] empty = [];
        int[] single = [42];
        int[] agenda = [1, 2, 3, 4, 5];

        Console.WriteLine($"Agenda (empty) : {DescribeAgenda(empty)}");
        Console.WriteLine($"Agenda (single): {DescribeAgenda(single)}");
        Console.WriteLine($"Agenda (full)  : {DescribeAgenda(agenda)}");

        static string DescribeAgenda(int[] slots) => slots switch
        {
            [] => "No sessions planned.",
            [var only] => $"Single session in slot {only}.",
            [var first, var second, .. var rest] => $"First two slots: {first}, {second}. Remaining count: {rest.Length}.",
        };

        int[] baseSet = [10, 20, 30];
        int[] extended = [.. baseSet, 40, 50];

        Console.WriteLine($"Base set     : [{string.Join(", ", baseSet)}]");
        Console.WriteLine($"Extended set : [{string.Join(", ", extended)}]");
    }

    private static void PrimaryConstructorDemo()
    {
        var registration = new WorkshopRegistration(
            101,
            "Kajal",
            199.0m,
            10);

        Console.WriteLine(registration);
    }
}

public record WorkshopAttendee(string Name, string Level);

public class EditorOptions
{
    public required string ColorScheme { get; init; }

    public int FontSize { get; init; } = 12;

    public string Language { get; init; } = "en-IN";
}

public class Session(string Title, int DurationMinutes)
{
    public string Title { get; } = Title;
    public int DurationMinutes { get; } = DurationMinutes;
}

public class WorkshopRegistration(int Id, string AttendeeName, decimal TicketPrice, int DiscountPercent)
{
    public int Id { get; } = Id;
    public string AttendeeName { get; } = AttendeeName;
    public decimal TicketPrice { get; } = TicketPrice;
    public int DiscountPercent { get; } = DiscountPercent;

    public decimal FinalPrice => TicketPrice * (100 - DiscountPercent) / 100;

    public override string ToString() =>
        $"Registration #{Id} for {AttendeeName}, Ticket={TicketPrice}, Discount={DiscountPercent}%, Final={FinalPrice}";
}

