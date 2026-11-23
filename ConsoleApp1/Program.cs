/*
* Name: Dax.S.Brahmbhatt
* Course: CSCI 1250, Section 201
* Assignment: Lab 08, Game Night
* Date: November 18, 2026
* Description: Keeps a game night leaderboard in three text files. Shows the
* season so far, records tonight's points, saves the new totals,
* and adds tonight's result to a history that grows every week.
*/


//Part 1: The Standings

const string PLAYERS_FILE = "players.txt";
const string POINTS_FILE = "points.txt";
const string HISTORY_FILE = "history.txt";
const int MAX_POINTS = 20;

string projectFolder = Path.GetFullPath(
    Path.Combine(AppContext.BaseDirectory, "..", "..", ".."));
Directory.SetCurrentDirectory(projectFolder);

Console.WriteLine("=== GAME NIGHT LEADERBOARD ===");
Console.WriteLine();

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