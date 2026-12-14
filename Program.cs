using System;
using System.Collections.Generic;
Console.Clear();

//Load Holds
List<Hold> holds = new List<Hold>();
string[] holdInfo = File.ReadAllLines("Holds.txt");
foreach (string line in holdInfo)
{
    string[] parts = line.Split(',');
    if (parts.Length != 8)
    {
        Console.WriteLine($"Invalid line: {line}");
        continue;
    }

    Hold hold = new Hold();

    hold.Name = parts[0];
    hold.Column = hold.Name[0] - 'A';
    hold.Row = int.Parse(hold.Name.Substring(1));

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

/* Check that holds loaded and have correct coordinates.
foreach (Hold hold in holds)
{
    Console.WriteLine(hold.Name);
}
foreach (Hold hold in holds)
{
    Console.WriteLine($"{hold.Name}: ({hold.Column}, {hold.Row})");
}*/


//Welcome
Console.WriteLine("Welcome to the Moon Board 2016 route generator! What would you like to do?");
Console.WriteLine("1 - Generate New Route");
Console.WriteLine("2 - Load An Existing Route");
Console.WriteLine("3 - Mark a Route as Completed");
Console.WriteLine("4 - Change the Grade of a Route");
Console.Write("This program uses a switch. Please use a number only. ");
string input = Console.ReadLine()!;
bool isValid = int.TryParse(input, out int action);
while(!isValid ||(action < 1 || action > 4))
{
    Console.Write("That was an invalid input. Please try again. ");
    input = Console.ReadLine()!;
    isValid = int.TryParse(input, out action);
}

switch (action)
{
    case 1:
        double minDifficulty;
        double maxDifficulty;

        Console.Write("Minimum difficulty score: ");
        while (!double.TryParse(Console.ReadLine(), out minDifficulty) || minDifficulty < 0)
        {
            Console.Write("Invalid input. Enter a positive number: ");
        }

        Console.Write("Maximum difficulty score: ");
        while (!double.TryParse(Console.ReadLine(), out maxDifficulty) || maxDifficulty < minDifficulty)
        {
            Console.Write("Invalid input. Enter a number greater than the minimum: ");
        }
        double maxDistance;

        Console.Write("Maximum move distance (3-7): ");
        while (!double.TryParse(Console.ReadLine(), out maxDistance) || maxDistance < 3 || maxDistance > 7)
        {
            Console.Write("Enter a number between 3 and 7: ");
        }


        Route newRoute = GenerateCompleteRoute(holds, minDifficulty, maxDifficulty, maxDistance);
        if (IsRouteComplete(newRoute))
        {
        Console.WriteLine("\nGenerated Route:");

            Console.WriteLine($"Start: {newRoute.Holds[0].Name} + {newRoute.Holds[1].Name}");
            for (int i = 2; i < newRoute.Holds.Count; i++)
            {
                Console.WriteLine($"Move {i - 1}: {newRoute.Holds[i].Name}");
            }
            Console.WriteLine($"Estimated difficulty: {CalculateRouteDifficulty(newRoute, maxDistance)}");
        }
        else
        {
            Console.WriteLine( "Could not generate a route in that difficulty range.");
        }
        break;

    case 2:
        break;

    case 3:
        break;

    case 4:
        break;
}





static List<(Hold, Hold)> GetStartingPairs(List<Hold> holds)
{
    List<(Hold, Hold)> pairs = new List<(Hold, Hold)>();

    for (int i = 0; i < holds.Count; i++)
    {
        Hold first = holds[i];

        if (first.StartRating <= 0 || first.Row > 7)
        {
            continue;
        }

        for (int j = i + 1; j < holds.Count; j++)
        {
            Hold second = holds[j];

            if (second.StartRating <= 0 || second.Row > 7)
            {
                continue;
            }

            double distance = CalculateDistance(first, second);

            int rowDifference = Math.Abs(first.Row - second.Row);

            if (distance >= 1 && distance <= 4 && rowDifference <= 2 && GetStartPairRating(first, second) >= 12)
            {
                pairs.Add((first, second));
            }
        }
    }

    return pairs;
}

static double GetStartPairRating(Hold first, Hold second)
{
    return (first.StartRating + second.StartRating) / 2.0;
}

static double CalculateRouteDifficulty(Route route, double maxDistance)
{
    if (route.Holds.Count < 3)
    {
        return 0;
    }

    double hardestMove = 0;
    double totalDifficulty = 0;

    Route partialRoute = new Route();

    partialRoute.Holds.Add(route.Holds[0]);
    partialRoute.Holds.Add(route.Holds[1]);

    for (int i = 2; i < route.Holds.Count; i++)
    {
        double moveDifficulty =
            CalculateMoveDifficulty(partialRoute, route.Holds[i], maxDistance);

        if (moveDifficulty < 0)
        {
            return -1;
        }

        totalDifficulty += moveDifficulty;

        if (moveDifficulty > hardestMove)
        {
            hardestMove = moveDifficulty;
        }

        partialRoute.Holds.Add(route.Holds[i]);
    }

    double averageMove = totalDifficulty / (route.Holds.Count - 1);

    return hardestMove * 0.7 + averageMove * 0.3;
}

static double CalculateMoveDifficulty(Route route, Hold next, double maxDistance = 7)
{
    if (route.Holds.Count == 0)
    {
        return -1;
    }

    Hold current = route.Holds[route.Holds.Count - 1];

    double distance = CalculateDistance(current, next);

    if (distance < 2 || distance > maxDistance)
    {
        return -1;
    }

    double directionalRating =
        GetDirectionalRating(current, next);

    if (directionalRating <= 0)
    {
        return -1;
    }

    double holdDifficulty = 25 - directionalRating;

    double distanceDifficulty = Math.Pow(2.5, Math.Max(0, distance - 3)) - 1;

    double combinationPenalty = holdDifficulty * distanceDifficulty / 10;

    double baseDifficulty = holdDifficulty + distanceDifficulty + combinationPenalty;

    double handMultiplier = GetCurrentHandMultiplier(route);

    double footScore = GetFootScore(route);

    double footMultiplier = 1 + (25 - footScore) / 50.0;

    //Total difficulty
    double totalDifficulty = baseDifficulty * handMultiplier * footMultiplier;

    return totalDifficulty;
}

static double GetCurrentHandMultiplier(Route route)
{
    if (route.Holds.Count == 0)
    {
        return 1;
    }

    Hold current = route.Holds[route.Holds.Count - 1];

    double rating = current.UpRating;

    return 1 + (25 - rating) / 25.0;
}

static double CalculateFootScore(Hold foot, Hold hand)
{
    int separation = hand.Row - foot.Row;

    if (separation < 0)
    {
        return -1;
    }
    double penalty = 0;
    penalty = Math.Abs(separation - 6) * 2;
    double score = foot.FootRating - penalty;
    return Math.Max(0, score);
}

static double GetFootScore(Route route)
{
    if (route.Holds.Count == 0)
    {
        return 16;
    }
    Hold currentHand = route.Holds[route.Holds.Count - 1];

    double bestFoot = 0;
    double secondBestFoot = 0;

    foreach (Hold foot in route.Holds)
    {
        double score = CalculateFootScore(foot, currentHand);

        if (score > bestFoot)
        {
            secondBestFoot = bestFoot;
            bestFoot = score;
        }
        else if (score > secondBestFoot)
        {
            secondBestFoot = score;
        }
    }

    if (currentHand.Row <= 9)
    {
        bestFoot = Math.Max(bestFoot, 16);
        secondBestFoot = Math.Max(secondBestFoot, 16);
    }

    return (bestFoot + secondBestFoot) / 2;
}

static double GetDirectionalRating(Hold current, Hold next)
{
    int x = next.Column - current.Column;
    int y = next.Row - current.Row;

    int horizontalRating = 0;
    int verticalRating = 0;

    if (x > 0)
    {
        horizontalRating = next.RightRating;
    }
    else if (x < 0)
    {
        horizontalRating = next.LeftRating;
    }

    if (y > 0)
    {
        verticalRating = next.UpRating;
    }
    else if (y < 0)
    {
        verticalRating = next.DownRating;
    }

    if (x != 0 && horizontalRating == 0)
    {
        return 0;
    }

    if (y != 0 && verticalRating == 0)
    {
        return 0;
    }

    int horizontalDistance = Math.Abs(x);
    int verticalDistance = Math.Abs(y);

    int totalDistance = horizontalDistance + verticalDistance;

    if (totalDistance == 0)
    {
        return 0;
    }

    double rating =
        (horizontalRating * horizontalDistance +
         verticalRating * verticalDistance)
        / (double)totalDistance;

    return rating;
}

static Route GenerateRoute(List<Hold> holds, double maxDistance)
{
    Random random = new Random();

    Route route = new Route();

    // Find valid starting pairs
    List<(Hold, Hold)> startingPairs = GetStartingPairs(holds);

    if (startingPairs.Count == 0)
    {
        return route;
    }

    // Choose a random starting pair
    (Hold first, Hold second) = startingPairs[random.Next(startingPairs.Count)];

    // Add both starting holds
    route.Holds.Add(first);
    route.Holds.Add(second);


    // Generate up to 12 moves
    for (int move = 0; move < 12; move++)
    {
        Hold current = route.Holds[route.Holds.Count - 1];

        // Stop if we've reached a finish hold
        if (current.TopRating > 0)
        {
            break;
        }

        List<Hold> possibleHolds = new List<Hold>();

        foreach (Hold next in holds)
        {
            // Don't reuse holds
            if (route.Holds.Contains(next))
            {
                continue;
            }

            // Only move upward
            if (next.Row <= current.Row)
            {
                continue;
            }

            double difficulty =
                CalculateMoveDifficulty(route, next, maxDistance);

            if (difficulty < 0)
            {
                continue;
            }

            possibleHolds.Add(next);
        }

        if (possibleHolds.Count == 0)
        {
            break;
        }

        // Choose a random possible hold
        Hold chosen = possibleHolds[random.Next(possibleHolds.Count)];

        route.Difficulty += CalculateMoveDifficulty(route, chosen, maxDistance);

        route.Holds.Add(chosen);
    }

    return route;
}

static Route GenerateCompleteRoute(List<Hold> holds, double minDifficulty, double maxDifficulty, double maxDistance)
{
    int maxAttempts = 10000;

    for (int attempt = 0; attempt < maxAttempts; attempt++)
    {
        Route route = GenerateRoute(holds, maxDistance);

        if (!IsRouteComplete(route))
        {
            continue;
        }

        double difficulty = CalculateRouteDifficulty(route, maxDistance);

        if (difficulty >= minDifficulty &&
            difficulty <= maxDifficulty)
        {
            route.Difficulty = difficulty;
            return route;
        }
    }

    return new Route();
}

static bool IsRouteComplete(Route route)
{
    if (route.Holds.Count == 0)
    {
        return false;
    }

    Hold lastHold = route.Holds[route.Holds.Count - 1];

    return lastHold.TopRating > 0;
}


static double CalculateDistance(Hold current, Hold next)
{
    int x = next.Column - current.Column;
    int y = next.Row - current.Row;

    return Math.Sqrt(x * x + y * y);
}
//Create Hold Class
class Hold
{
    public string Name = "";
    public int Row;
    public int Column;
    public int UpRating;
    public int LeftRating;
    public int RightRating;
    public int DownRating;
    public int StartRating;
    public int TopRating;
    public int FootRating;
}

class Route
{
    public List<Hold> Holds = new List<Hold>();

    public double Difficulty;

    public string Grade = "";
}