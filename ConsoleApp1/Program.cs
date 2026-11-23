/*
- Name: Dax.S.Brahmbhatt
- Course: CSCI 1250, Section 201
- Assignment: Lab 08, Game Night
- Date: November 18, 2026
- Description: Keeps a game night leaderboard in three text files. Shows the
- season so far, records tonight's points, saves the new totals,
- and adds tonight's result to a history that grows every week.
*/


const string PLAYERS_FILE = "players.txt";
const string POINTS_FILE = "points.txt";
const string HISTORY_FILE = "history.txt";
const int MAX_POINTS = 20;

string projectFolder = Path.GetFullPath(
    Path.Combine(AppContext.BaseDirectory, "..", "..", ".."));
Directory.SetCurrentDirectory(projectFolder);

Console.WriteLine("=== GAME NIGHT LEADERBOARD ===");
Console.WriteLine();

// Part 3
string[] history = File.ReadAllLines(HISTORY_FILE);
int tonightNumber = history.Length + 1;

if (history.Length == 0)
{
    Console.WriteLine("No nights played yet.");
}
else
{
    Console.WriteLine($"Nights played: {history.Length}");

    foreach (string pastNight in history)
    {
        Console.WriteLine($"  {pastNight}");
    }
}

Console.WriteLine($"Tonight is Night {tonightNumber}.");
Console.WriteLine();

// Part 1
string[] players = File.ReadAllLines(PLAYERS_FILE);
string[] points = File.ReadAllLines(POINTS_FILE);

Console.WriteLine("PLAYER".PadRight(11) + "POINTS");

for (int i = 0; i < players.Length; i++)
{
    Console.WriteLine(players[i].PadRight(11) + points[i]);
}

Console.WriteLine();

int leader = LeaderIndex(points);
int seasonTotal = TotalPoints(points);

Console.WriteLine($"Leader: {players[leader]} with {points[leader]}");
Console.WriteLine($"Season total: {seasonTotal}");
Console.WriteLine();

// Part 2
string winnerTonight = "";
int bestTonight = -1;

for (int i = 0; i < players.Length; i++)
{
    Console.Write($"Points tonight for {players[i]}: ");
    int tonight = Convert.ToInt32(Console.ReadLine());

    while (tonight < 0 || tonight > MAX_POINTS)
    {
        Console.WriteLine($"Points must be from 0 to {MAX_POINTS}.");
        Console.Write($"Points tonight for {players[i]}: ");
        tonight = Convert.ToInt32(Console.ReadLine());
    }

    int season = Convert.ToInt32(points[i]) + tonight;
    points[i] = season.ToString();

    if (tonight > bestTonight)
    {
        bestTonight = tonight;
        winnerTonight = players[i];
    }
}

Console.WriteLine();
Console.WriteLine($"Tonight's winner: {winnerTonight} with {bestTonight}");
Console.WriteLine();

File.WriteAllLines(POINTS_FILE, points);
Console.WriteLine($"Saved {POINTS_FILE}.");

// Part 3
string[] entry = { HistoryEntry(tonightNumber, winnerTonight, bestTonight) };
File.AppendAllLines(HISTORY_FILE, entry);
Console.WriteLine($"Added to {HISTORY_FILE}: {entry[0]}");

static int LeaderIndex(string[] points)
{
    int bestIndex = 0;
    int highestScore = Convert.ToInt32(points[0]);

    for (int i = 1; i < points.Length; i++)
    {
        int currentScore = Convert.ToInt32(points[i]);
        if (currentScore > highestScore)
        {
            highestScore = currentScore;
            bestIndex = i;
        }
    }

    return bestIndex;
}

static int TotalPoints(string[] points)
{
    int total = 0;

    foreach (string score in points)
    {
        total += Convert.ToInt32(score);
    }

    return total;
}

static string HistoryEntry(int night, string winner, int points)
{
    return $"Night {night}: {winner} won with {points} points";
}