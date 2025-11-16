namespace HelloChat_PraktiskExamination_Love_Brandon_Sys25d;

using SocketIOClient;
using System.IO;
using System.Linq;

public static class SocketManager
{
    private static SocketIO _client = null!;
    private static readonly string Path = "/sys25d";
    private static readonly string EventName = "love_message";

    public static bool IsConnected => _client?.Connected ?? false;

    private static readonly string HistoryFile = "chat_history.txt";

    private static readonly string[] KnownRooms = { "general", "gaming", "music" };

    private static readonly HashSet<string> ActiveUsers = new();
    private static readonly Dictionary<string, string> UserRooms = new();

    private static readonly Dictionary<string, ConsoleColor> UserColors = new();
    private static readonly ConsoleColor[] ColorPool =
    {
        ConsoleColor.White,
        ConsoleColor.Green,
        ConsoleColor.Blue,
        ConsoleColor.DarkCyan,
        ConsoleColor.DarkGreen,
        ConsoleColor.Gray
    };
    private static int ColorIndex = 0;

    private static string CurrentRoom = "general";
    private static string CurrentUser = "";

    public static List<string> Messages { get; } = new();

    public static async Task Connect(string username)
    {
        CurrentUser = username;
        LoadHistory();

        _client = new SocketIO("wss://api.leetcode.se", new SocketIOOptions
        {
            Path = Path
        });

        _client.On(EventName, response =>
        {
            string raw = response.GetValue<string>();
            HandleIncoming(raw);
        });

        await _client.ConnectAsync();
        await Task.Delay(300);

        if (_client.Connected)
        {
            await SendJoin(username);
            ActiveUsers.Add(username);
            UserRooms[username] = CurrentRoom;
        }
    }

    public static async Task SendChatMessage(string user, string text)
    {
        string payload = $"MSG|{user}|{CurrentRoom}|{text}";
        await _client.EmitAsync(EventName, payload);

        var color = GetColorForUser(user);
        AddLocal($"{DateTime.Now:HH:mm:ss} du: {text}", color);
    }

    public static async Task SendJoin(string user)
    {
        string payload = $"JOIN|{user}|{CurrentRoom}";
        await _client.EmitAsync(EventName, payload);

        ActiveUsers.Add(user);
        UserRooms[user] = CurrentRoom;
    }

    public static async Task SendLeave(string user)
    {
        string payload = $"LEAVE|{user}|{CurrentRoom}";
        await _client.EmitAsync(EventName, payload);

        ActiveUsers.Remove(user);
        UserRooms.Remove(user);
    }

    public static async Task SendDM(string from, string to, string text)
    {
        string payload = $"DM|{from}|{to}|{text}";
        await _client.EmitAsync(EventName, payload);

        AddLocal($"{DateTime.Now:HH:mm:ss} [DM till {to}] {text}", ConsoleColor.Magenta);
    }

    public static async Task SendTyping(string user)
    {
        if (_client == null || !IsConnected) return;

        string payload = $"TYPING|{user}|{CurrentRoom}";
        await _client.EmitAsync(EventName, payload);
    }

    public static async Task SwitchRoom(string user, string newRoom)
    {
        string oldRoom = CurrentRoom;
        CurrentRoom = newRoom;

        string payload = $"SWITCH|{user}|{oldRoom}|{newRoom}";
        await _client.EmitAsync(EventName, payload);

        UserRooms[user] = newRoom;

        AddLocal($"[System] Du har gått till #{newRoom}", ConsoleColor.Yellow);
    }

    public static async Task Disconnect()
    {
        if (_client != null)
            await _client.DisconnectAsync();
    }

    private static void HandleIncoming(string raw)
    {
        var p = raw.Split('|');

        if (p.Length < 2) return;

        string type = p[0];

        switch (type)
        {
            case "MSG":
                {
                    string user = p[1];
                    string room = p[2];
                    string text = p[3];

                    if (!UserRooms.ContainsKey(user))
                        UserRooms[user] = room;

                    if (room == CurrentRoom)
                    {
                        var color = GetColorForUser(user);
                        AddLocal($"{DateTime.Now:HH:mm:ss} {user}: {text}", color);
                    }
                    break;
                }

            case "JOIN":
                {
                    string joinUser = p[1];
                    string room = p.Length > 2 ? p[2] : "general";

                    ActiveUsers.Add(joinUser);
                    UserRooms[joinUser] = room;

                    if (room == CurrentRoom)
                        AddLocal($"{DateTime.Now:HH:mm:ss} [System] {joinUser} anslöt.", ConsoleColor.Yellow);
                    break;
                }

            case "LEAVE":
                {
                    string leaveUser = p[1];
                    ActiveUsers.Remove(leaveUser);
                    UserRooms.Remove(leaveUser);

                    AddLocal($"{DateTime.Now:HH:mm:ss} [System] {leaveUser} lämnade.", ConsoleColor.Yellow);
                    break;
                }

            case "DM":
                {
                    string from = p[1];
                    string to = p[2];
                    string dmText = p[3];

                    if (to.Equals(CurrentUser, StringComparison.OrdinalIgnoreCase))
                        AddLocal($"{DateTime.Now:HH:mm:ss} [DM från {from}] {dmText}", ConsoleColor.Magenta);
                    break;
                }

            case "SWITCH":
                {
                    string u = p[1];
                    string oldR = p[2];
                    string newR = p[3];

                    UserRooms[u] = newR;

                    if (oldR == CurrentRoom || newR == CurrentRoom)
                        AddLocal($"{DateTime.Now:HH:mm:ss} [System] {u} gick till #{newR}", ConsoleColor.Yellow);
                    break;
                }

            case "TYPING":
                {
                    string typingUser = p[1];
                    string room = p[2];

                    if (room == CurrentRoom &&
                        !typingUser.Equals(CurrentUser, StringComparison.OrdinalIgnoreCase))
                    {
                        Console.ForegroundColor = ConsoleColor.DarkGray;
                        Console.WriteLine($"{typingUser} skriver...");
                        Console.ResetColor();
                    }
                    break;
                }
        }
    }

    private static ConsoleColor GetColorForUser(string user)
    {
        if (user.Equals(CurrentUser, StringComparison.OrdinalIgnoreCase))
            return ConsoleColor.Cyan;

        if (UserColors.TryGetValue(user, out var color))
            return color;

        color = ColorPool[ColorIndex % ColorPool.Length];
        ColorIndex++;
        UserColors[user] = color;
        return color;
    }

    private static void AddLocal(string message, ConsoleColor color)
    {
        Messages.Add(message);
        SaveHistory();

        Console.ForegroundColor = color;
        Console.WriteLine(message);
        Console.ResetColor();
    }

    public static void ShowUsers()
    {
        Console.WriteLine($"Användare i #{CurrentRoom}:");

        var usersInRoom = UserRooms
            .Where(kvp => kvp.Value.Equals(CurrentRoom, StringComparison.OrdinalIgnoreCase))
            .Select(kvp => kvp.Key)
            .Distinct()
            .OrderBy(u => u)
            .ToList();

        if (!usersInRoom.Contains(CurrentUser))
            usersInRoom.Add(CurrentUser);

        if (usersInRoom.Count == 0)
        {
            Console.WriteLine(" (inga)");
            return;
        }

        foreach (var u in usersInRoom)
            Console.WriteLine(" - " + u);
    }

    public static void ShowRooms()
    {
        Console.WriteLine("Tillgängliga rum:");
        foreach (var r in KnownRooms)
            Console.WriteLine(" - #" + r);

        Console.WriteLine($"Du är nu i #{CurrentRoom}");
    }

    public static void ShowHistory(int count)
    {
        Console.WriteLine($"--- Senaste {count} meddelandena ---");
        foreach (var msg in Messages.TakeLast(count))
            Console.WriteLine(msg);
        Console.WriteLine("-----------------------------------");
    }

    private static void SaveHistory()
    {
        try { File.WriteAllLines(HistoryFile, Messages); }
        catch { }
    }

    private static void LoadHistory()
    {
        if (!File.Exists(HistoryFile)) return;

        var lines = File.ReadAllLines(HistoryFile);
        foreach (var l in lines) Messages.Add(l);
    }
}