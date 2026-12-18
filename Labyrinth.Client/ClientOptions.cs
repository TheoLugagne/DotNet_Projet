namespace Labyrinth.Client;

/// <summary>
/// Options de ligne de commande du client.
/// Usage : <c>Labyrinth.Client [--server &lt;url&gt; --appkey &lt;clé&gt;]</c>
/// ou en positionnel : <c>Labyrinth.Client &lt;url&gt; &lt;clé&gt;</c>.
/// Sans argument, le client lance la démo locale.
/// </summary>
/// <param name="Server">Adresse du serveur, null pour la démo locale.</param>
/// <param name="AppKey">Clé d'application, obligatoire si un serveur est donné.</param>
public sealed record ClientOptions(Uri? Server, string? AppKey)
{
    public const string Usage = "Usage : Labyrinth.Client [--server <url> --appkey <clé>] | [<url> <clé>]";

    public bool IsLocal => Server is null;

    /// <summary>Analyse les arguments de la ligne de commande.</summary>
    /// <exception cref="ArgumentException">Arguments invalides ou incomplets.</exception>
    public static ClientOptions Parse(string[] args)
    {
        string? server = null, appKey = null;
        var positional = new List<string>();

        for (var i = 0; i < args.Length; i++)
        {
            switch (args[i])
            {
                case "--server" or "-s":
                    server = ValueAfter(args, ref i);
                    break;
                case "--appkey" or "-k":
                    appKey = ValueAfter(args, ref i);
                    break;
                case var arg when arg.StartsWith('-'):
                    throw new ArgumentException($"Option inconnue : {arg}");
                default:
                    positional.Add(args[i]);
                    break;
            }
        }
        if (positional.Count > 2)
        {
            throw new ArgumentException("Trop d'arguments.");
        }
        server ??= positional.ElementAtOrDefault(0);
        appKey ??= positional.ElementAtOrDefault(1);

        if (server is null)
        {
            return appKey is null
                ? new ClientOptions(null, null)
                : throw new ArgumentException("Une clé d'application sans serveur n'a pas de sens.");
        }
        if (!Uri.TryCreate(server, UriKind.Absolute, out var uri)
            || (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
        {
            throw new ArgumentException($"Adresse de serveur invalide : {server}");
        }
        if (string.IsNullOrWhiteSpace(appKey))
        {
            throw new ArgumentException("La clé d'application est obligatoire avec un serveur.");
        }
        return new ClientOptions(uri, appKey);
    }

    private static string ValueAfter(string[] args, ref int i) =>
        ++i < args.Length && !args[i].StartsWith('-')
            ? args[i]
            : throw new ArgumentException($"Valeur manquante après {args[i - 1]}");
}
