using System;
using System.Collections.Generic;
Console.Clear();

//Load Holds
List<Hold> holds = new List<Hold>();
string[] holdInfo = File.ReadAllLines("Holds.txt");
foreach (string line in holdInfo)
{
    string[] parts = line.Split(',');
    if (parts.Length != 7)
    {
        Console.WriteLine($"Invalid line: {line}");
        continue;
    }

    Hold hold = new Hold();

    hold.Name = parts[0];
    bool success =
    int.TryParse(parts[1], out hold.UpRating) &&
    int.TryParse(parts[2], out hold.LeftRating) &&
    int.TryParse(parts[3], out hold.RightRating) &&
    int.TryParse(parts[4], out hold.DownRating) &&
    int.TryParse(parts[5], out hold.StartRating) &&
    int.TryParse(parts[6], out hold.TopRating) &&
    int.TryParse(parts[7], out hold.FootRating);

    if (!success)
    {
        Console.WriteLine($"Error loading hold {hold.Name}");
        continue;
    }
    holds.Add(hold);
}

//Welcome
Console.WriteLine("Welcome to the Moon Board 2016 route generator! What would you like to do?");
Console.WriteLine("1 - Generate New Route");
Console.WriteLine("2 - Load An Existing Route");
Console.WriteLine("3 - Mark a Route as Completed");
Console.WriteLine("4 - Change the Grade of a Route");
Console.Write("This program uses a switch. Please use a number only. ");
string input = Console.ReadLine()!;
bool isValid = int.TryParse(input, out int result);
while(!isValid ||(result < 1 || result > 4))
{
    Console.Write("That was an invalid input. Please try again. ");
    input = Console.ReadLine()!;
    isValid = int.TryParse(input, out result);
}

foreach (Hold hold in holds)
{
    Console.WriteLine(hold.Name);
}





//Create Hold Class
class Hold
{
    public string Name = "";
    public int UpRating;
    public int LeftRating;
    public int RightRating;
    public int DownRating;
    public int StartRating;
    public int TopRating;
    public int FootRating;
}
