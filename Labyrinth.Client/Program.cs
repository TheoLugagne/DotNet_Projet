using Labyrinth.Build;
using Labyrinth.Client;
using Labyrinth.Crawl;
using Labyrinth.Tiles;

ClientOptions options;
try
{
    options = ClientOptions.Parse(args);
}
catch (ArgumentException ex)
{
    Console.Error.WriteLine(ex.Message);
    Console.Error.WriteLine(ClientOptions.Usage);
    return 1;
}

if (!options.IsLocal)
{
    // La connexion au serveur arrive à l'étape 3 (client asynchrone).
    Console.Error.WriteLine($"Connexion à {options.Server} : pas encore implémentée.");
    return 2;
}

// Démo locale : exploration aléatoire d'un labyrinthe ASCII.

var labyrinth = new Labyrinth.Labyrinth(new AsciiParser("""
    +--+--------+
    |  /        |
    |  +--+--+  |
    |     |k    |
    +--+  |  +--+
       |k  x    |
    +  +-------/|
    |           |
    +-----------+
    """));

Console.Write(labyrinth);

var crawler = labyrinth.NewCrawler();
var previousX = crawler.X;
var previousY = crawler.Y;

crawler.PositionChanged += (_, args) =>
{
    Console.SetCursorPosition(previousX, previousY);
    Console.Write(GetTileSymbol(labyrinth.GetTile(previousX, previousY)));
    previousX = args.X;
    previousY = args.Y;
    DrawCrawler(args.X, args.Y, args.Direction);
};
crawler.DirectionChanged += (_, args) => DrawCrawler(args.X, args.Y, args.Direction);

DrawCrawler(crawler.X, crawler.Y, crawler.Direction);
new Explorer(crawler).GetOut(100);
Console.SetCursorPosition(0, labyrinth.Height);
return 0;

static void DrawCrawler(int x, int y, Direction direction)
{
    var symbol = (direction.DeltaX, direction.DeltaY) switch
    {
        (0, -1) => '^',
        (1, 0) => '>',
        (0, 1) => 'v',
        (-1, 0) => '<',
        _ => throw new ArgumentOutOfRangeException(nameof(direction), "Unknown direction.")
    };

    Console.SetCursorPosition(x, y);
    Console.Write(symbol);
}

static char GetTileSymbol(Tile tile) => tile switch
{
    Room => ' ',
    Wall => '#',
    Door => '/',
    _ => throw new NotSupportedException("Unknown tile type")
};
