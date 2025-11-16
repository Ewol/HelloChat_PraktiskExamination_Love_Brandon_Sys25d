namespace HelloChat_PraktiskExamination_Love_Brandon_Sys25d;
using System.Text;

class Program
{
    static async Task Main(string[] args)
    {
        Console.Title = "HelloChat";
        ShowWelcomeBanner();

        string username;
        do
        {
            Console.Write("Ange användarnamn: ");
            username = Console.ReadLine()?.Trim() ?? "";
        }
        while (string.IsNullOrWhiteSpace(username));

        Console.WriteLine("[System] Ansluter till servern...");
        await SocketManager.Connect(username);

        if (!SocketManager.IsConnected)
        {
            Console.WriteLine("[System] Kunde inte ansluta.");
            return;
        }

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("[System] Du är nu i #general");
        Console.ResetColor();

        bool running = true;

        while (running)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("> ");
            Console.ResetColor();

            string? input = ReadLineWithTyping(username);

            if (input == null)
                continue;

            input = input.Trim();
            if (input.Length == 0)
                continue;

            if (input.StartsWith("/"))
            {
                string[] parts = input.Split(' ', 2);

                switch (parts[0].ToLower())
                {
                    case "/quit":
                        running = false;
                        break;

                    case "/help":
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine("┌──────────────────────── Kommandon ─────────────────────────┐");
                        Console.WriteLine("│ /help               │ Visa denna hjälp                     │");
                        Console.WriteLine("│ /quit               │ Avsluta programmet                   │");
                        Console.WriteLine("│ /clear              │ Rensa skärmen                        │");
                        Console.WriteLine("│ /history [antal]    │ Visa historik                        │");
                        Console.WriteLine("│ /dm <user> <text>   │ Direktmeddelande                     │");
                        Console.WriteLine("│ /join <rum>         │ Byt rum (#general, #gaming, #music)  │");
                        Console.WriteLine("│ /rooms              │ Lista tillgängliga rum               │");
                        Console.WriteLine("│ /who                │ Visa användare i rummet              │");
                        Console.WriteLine("└────────────────────────────────────────────────────────────┘");
                        Console.ResetColor();
                        break;

                    case "/clear":
                        Console.Clear();
                        break;

                    case "/history":
                        int count = 50;
                        if (parts.Length > 1 && int.TryParse(parts[1], out int n))
                            count = n;
                        SocketManager.ShowHistory(count);
                        break;

                    case "/dm":
                        if (parts.Length < 2)
                        {
                            Console.WriteLine("Använd: /dm <user> <text>");
                            break;
                        }
                        var pmParts = parts[1].Split(' ', 2);
                        if (pmParts.Length < 2)
                        {
                            Console.WriteLine("Använd: /dm <user> <text>");
                            break;
                        }
                        await SocketManager.SendDM(username, pmParts[0], pmParts[1]);
                        break;

                    case "/join":
                        if (parts.Length < 2)
                        {
                            Console.WriteLine("Använd: /join <rum>");
                            break;
                        }
                        await SocketManager.SwitchRoom(username, parts[1]);
                        break;

                    case "/who":
                        SocketManager.ShowUsers();
                        break;

                    case "/rooms":
                        SocketManager.ShowRooms();
                        break;

                    default:
                        Console.WriteLine("Okänt kommando. /help");
                        break;
                }
            }
            else
            {
                await SocketManager.SendChatMessage(username, input);
            }
        }

        Console.WriteLine("[System] Lämnar chatten...");
        await SocketManager.SendLeave(username);
        await SocketManager.Disconnect();
    }


    private static void ShowWelcomeBanner()
    {
        Console.Clear();

        Console.ForegroundColor = ConsoleColor.DarkBlue;
        Console.WriteLine("=========================================");
        Console.WriteLine("               HelloChat                 ");
        Console.WriteLine("            Din nya chatt app!           ");
        Console.WriteLine("=========================================");
        Console.ResetColor();

        Console.ForegroundColor = ConsoleColor.Gray;
        Console.WriteLine(" Skriv /help efter att du joinat för att se kommandon.");
        Console.WriteLine();
        Console.ResetColor();
    }


    private static string ReadLineWithTyping(string username)
    {
        var buffer = new StringBuilder();
        bool typingSent = false;

        while (true)
        {
            var keyInfo = Console.ReadKey(intercept: true);

            if (keyInfo.Key == ConsoleKey.Enter)
            {
                Console.WriteLine();
                return buffer.ToString();
            }
            else if (keyInfo.Key == ConsoleKey.Backspace)
            {
                if (buffer.Length > 0)
                {
                    buffer.Length--;
                    Console.Write("\b \b");
                }
            }
            else
            {
                buffer.Append(keyInfo.KeyChar);
                Console.Write(keyInfo.KeyChar);

                if (!typingSent)
                {
                    typingSent = true;
                    _ = SocketManager.SendTyping(username);
                }
            }
        }
    }
}