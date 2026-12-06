using Spectre.Console;
using System.Globalization;
using CsvHelper;

Console.OutputEncoding = System.Text.Encoding.UTF8;

AnsiConsole.Write(new FigletText("HERO FORGE").Color(Color.Cyan1));
AnsiConsole.MarkupLine("[grey]Kreator bohatera RPG[/]");
AnsiConsole.WriteLine();

var name = AnsiConsole.Ask<string>("Podaj imię bohatera:");

var heroClass = AnsiConsole.Prompt(
    new SelectionPrompt<string>()
        .Title("Wybierz [green]klasę[/] bohatera")
        .AddChoices("Wojownik", "Mag", "Łotrzyk"));

var race = AnsiConsole.Prompt(
    new SelectionPrompt<string>()
        .Title("Wybierz [green]rasę[/] bohatera")
        .AddChoices("Człowiek", "Elf", "Krasnolud"));

var skills = AnsiConsole.Prompt(
    new MultiSelectionPrompt<string>()
        .Title("Wybierz umiejętności")
        .NotRequired()
        .AddChoices("Odwaga", "Magia", "Skradanie", "Alchemia"));

var hero = new Hero(
    name,
    heroClass,
    race,
    skills,
    Health: 20,
    Strength: heroClass == "Wojownik" ? 8 : 5,
    Agility: heroClass == "Łotrzyk" ? 8 : 5,
    Intelligence: heroClass == "Mag" ? 8 : 5);

var heroPanel = new Panel(
    $"[bold cyan]{Markup.Escape(hero.Name)}[/]\n" +
    $"[grey]Rasa:[/] {hero.Race}\n" +
    $"[grey]Klasa:[/] [yellow]{hero.ClassName}[/]\n" +
    $"[grey]Umiejętności:[/] {string.Join(", ", hero.Skill)}")
{
    Header = new PanelHeader(" [bold]BOHATER[/] "),
    Border = BoxBorder.Rounded,
    Expand = true
};

AnsiConsole.Write(heroPanel);
var stats = new Table()
    .Border(TableBorder.Rounded)
    .AddColumn("[bold]Cecha[/]")
    .AddColumn("[bold]Wartość[/]")
    .AddColumn("[bold]Opis[/]");

stats.AddRow("Zdrowie", hero.Health.ToString(), "Punkty życia");
stats.AddRow("Siła", hero.Strength.ToString(), "Obrażenia fizyczne");
stats.AddRow("Zręczność", hero.Agility.ToString(), "Szybkość i unik");
stats.AddRow("Inteligencja", hero.Intelligence.ToString(), "Moc zaklęć");
AnsiConsole.Write(stats);

var chart = new BarChart()
    .Width(60)
    .Label("STATYSTYKI BOHATERA")
    .CenterLabel();

chart.AddItem("Siła", hero.Strength, Color.Red);
chart.AddItem("Zręczność", hero.Agility, Color.Green);
chart.AddItem("Inteligencja", hero.Intelligence, Color.Blue);

AnsiConsole.Write(chart);

AnsiConsole.MarkupLine(
    $"Bohater [bold cyan]{Markup.Escape(hero.Name)}[/] " +
    $"jest gotowy jako [yellow]{hero.ClassName}[/].");

AnsiConsole.MarkupLine("[grey]Następny krok: przygotowanie statystyk...[/]");

AnsiConsole.Progress()
    .Start(ctx =>
    {
        var identity = ctx.AddTask("Tożsamość");
        var statistics = ctx.AddTask("Statystyki");
        var equipment = ctx.AddTask("Wyposażenie");

        identity.Increment(100);
        statistics.Increment(100);
        equipment.Increment(100);
    });

var monsters = LoadMonsters();

static List<Monster> LoadMonsters()
{
    var path = Path.Combine(
        AppContext.BaseDirectory,
        "Data",
        "monsters.csv");

    using var reader = new StreamReader(path);
    using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);

    return csv.GetRecords<Monster>().ToList();
}

var enemyCards = monsters
    .Select(monster => new Panel(
        $"[bold]{Markup.Escape(monster.Symbol.ToString())}[/] " +
        $"[bold]{Markup.Escape(monster.Name)}[/]\n" +
        $"[grey]HP:[/] {monster.Health}\n" +
        $"[grey]Zagrożenie:[/] {Markup.Escape(monster.Threat)}")
    {
        Header = new PanelHeader($" [bold]{Markup.Escape(monster.Name)}[/] "),
        Border = BoxBorder.Rounded,
        Expand = true
    })
    .ToList();

AnsiConsole.Write(new Columns(enemyCards));

var canvas = new Canvas(30, 10);

for (var y = 0; y < 10; y++)
{
    for (var x = 0; x < 30; x++)
    {
        var intensity = (byte)(x * 255 / 29);
        var color = new Color(intensity, intensity, 60);
        canvas.SetPixel(x, y, color);
    }
}
canvas.SetPixel(15, 5, Color.Red);
AnsiConsole.Write(canvas);