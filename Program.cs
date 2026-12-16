using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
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

//Load Previous Routes
List<PreviousRoute> savedRoutes = new List<PreviousRoute>();
string[] routes = File.ReadAllLines("savedRoutes.txt");
foreach (string r in routes)
{
    string[] parts = r.Split('|');

    if (parts.Length != 5)
    {
        Console.WriteLine($"Invalid route: {r}");
        continue;
    }

    PreviousRoute route = new PreviousRoute();

    route.Name = parts[0].Trim();
    route.Holds = parts[1].Trim();
    if (!double.TryParse(parts[2], out route.Difficulty))
    {
        Console.WriteLine($"{route.Name} Invalid Difficulty");
    }
    route.Grade = parts[3].Trim();
    if (!bool.TryParse(parts[4], out route.Sent))
    {
        Console.WriteLine($"{route.Name} Invalid Sent Status");
    }

    savedRoutes.Add(route);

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


bool going = true;
while (going)
{
    Console.Clear();
    Console.WriteLine("What would you like to do next?");
    Console.WriteLine("1 - Generate New Route");
    Console.WriteLine(@"2 - Load An Existing Route
(You can mark a route completed or change a route's grade here.)
3 - Quit");
    Console.Write("This program uses a switch. Please use a number only. ");
    string input = Console.ReadLine()!;
    bool isValid = int.TryParse(input, out int action);
    while(!isValid ||(action < 1 || action > 3))
    {
        Console.Write("That was an invalid input. Please try again. ");
        input = Console.ReadLine()!;
        isValid = int.TryParse(input, out action);
    }

    switch (action)
    {
        case 1:
        int requestedGrade;

        Console.Write("What V-grade would you like? (4-14): V");

        while (!int.TryParse(Console.ReadLine(), out requestedGrade) || requestedGrade < 4 || requestedGrade > 14)
        {
            Console.Write("Enter a V-grade between 4 and 14: V");
        }

        Route newRoute = GenerateCompleteRoute(holds, requestedGrade);
        if (IsRouteComplete(newRoute))
        {
        Console.WriteLine("\nGenerated Route:");

        Console.WriteLine($"Start: {newRoute.Holds[0].Name} + {newRoute.Holds[1].Name}");

        for(int i = 2; i < newRoute.Holds.Count; i++)
        {
            string hand;

            if (newRoute.MoveHands[i - 2])
            {
                hand = "Left";
            }
            else
            {
                hand = "Right";
            }

            Console.WriteLine($"Move {i - 1}: {hand} hand → {newRoute.Holds[i].Name}");
            }

        double maxAverageDistance = GetMaxAverageDistance(requestedGrade);

        Console.WriteLine($"Grade: {newRoute.Grade}");
        Console.WriteLine($"Difficulty Score: {newRoute.Difficulty:F2}");
        Console.WriteLine($"Average Move Distance: {CalculateAverageMoveDistance(newRoute):F2} units");
        Console.WriteLine($"Allowed Move Distance: {Math.Max(1, maxAverageDistance - 2):F1} to {maxAverageDistance + 2:F1} units");

        Console.WriteLine("Press any key to comtinue.");
        Console.ReadKey(true);
        Console.WriteLine(@"Would you like to save this route?
Y = Yes  N = No");
        string saveAnswer = Console.ReadLine()!;
        while (saveAnswer.ToUpper() != "Y" && saveAnswer.ToUpper() != "N")
        {
            Console.WriteLine(@"Please enter a valid answer.
Y = Yes  N = No");
            saveAnswer = Console.ReadLine()!;
        }

        if (saveAnswer.ToUpper() == "Y")
        {
            SaveRoute(newRoute, savedRoutes);
            //savedRoutes.Add(newRoute);
            Console.WriteLine("Route Saved");
        }
        else Console.WriteLine("Route not saved.");

        }
        else
        {
            Console.WriteLine("Unable to generate a complete route.");
        }
        Console.WriteLine("Press any key to continue.");
        Console.ReadKey(true);
        break;

        case 2:
            Console.Write("What grade would you like to load? V");
            while (!int.TryParse(Console.ReadLine(), out requestedGrade) || requestedGrade < 4 || requestedGrade > 14)
        {
            Console.Write("Enter a V-grade between 4 and 14: V");
        }

        bool routesFound = false;
        Console.WriteLine("The names of the routes in that grade are:");
        foreach (PreviousRoute climb in savedRoutes)
        {
            if (climb.Grade == "V" + requestedGrade) 
            {
                Console.WriteLine(climb.Name);
                routesFound = true;
            }
        }

        if (!routesFound)
        {
            Console.WriteLine("You don't have any routes at that grade!");
            Console.WriteLine("Press any key to continue.");
            Console.ReadKey(true);
            break;
        }

        Console.WriteLine("Which route would you like to load?");
        string requestedRoute = Console.ReadLine()!;

        PreviousRoute? loadedRoute = null;

        while (loadedRoute == null)
        {
            foreach (PreviousRoute climb in savedRoutes)
            {
                if (requestedRoute.ToUpper() == climb.Name.ToUpper() && climb.Grade == "V" + requestedGrade)
                {
                    loadedRoute = climb;
                    break;
                }
            }

            if (loadedRoute == null)
            {
                Console.WriteLine("That is not a route in this list. Please try again.");

                requestedRoute = Console.ReadLine()!;
            }
        }

        Console.Clear();
        Console.WriteLine(@$"Route Name: {loadedRoute.Name}
Route Holds (first two are the start holds):
{loadedRoute.Holds}
Difficulty Rating: {loadedRoute.Difficulty}
Grade: {loadedRoute.Grade}
Sent? {loadedRoute.Sent}
Press any key to continue.");

        Console.ReadKey(true);

        Console.WriteLine();
        Console.WriteLine(@"Did you send (complete) the route?
Y = Yes  N = No");
        string sentAnswer = Console.ReadLine()!;
        while (sentAnswer.ToUpper() != "Y" && sentAnswer.ToUpper() != "N")
        {
            Console.WriteLine(@"Please enter a valid answer.
Y = Yes  N = No");
            sentAnswer = Console.ReadLine()!;
        }

        if (sentAnswer.ToUpper() == "Y")
        {
            loadedRoute.Sent = true;
            Console.WriteLine("Marked as sent.");
            Console.WriteLine("Press any key to continue.");
            Console.ReadKey(true);
        }
        if (loadedRoute.Sent == true)
        {
            Console.WriteLine();
            Console.WriteLine(@"Would you like to adjust the grade of the route?
Y = Yes  N = No");
            string changeAnswer = Console.ReadLine()!;
            while (changeAnswer.ToUpper() != "Y" && changeAnswer.ToUpper() != "N")
            {
                Console.WriteLine(@"Please enter a valid answer.
Y = Yes  N = No");
                changeAnswer = Console.ReadLine()!;
            }

            if (changeAnswer.ToUpper() == "Y")
            {
                Console.WriteLine(@"What do you think the grade should be?
Enter your answer as a V grade between 4 and 14 (e.g. V7).");
                string newGrade = Console.ReadLine()!;
                while (newGrade.ToUpper() != "V4" &&
                newGrade.ToUpper() != "V5" &&
                newGrade.ToUpper() != "V6" &&
                newGrade.ToUpper() != "V7" &&
                newGrade.ToUpper() != "V8" &&
                newGrade.ToUpper() != "V9" &&
                newGrade.ToUpper() != "V10" &&
                newGrade.ToUpper() != "V11" &&
                newGrade.ToUpper() != "V12" &&
                newGrade.ToUpper() != "V13" &&
                newGrade.ToUpper() != "V14")
                {
                    Console.WriteLine(@"Please enter a valid answer.
Enter your answer as a V grade between 4 and 14 (e.g. V7).");

                    newGrade = Console.ReadLine()!;
                }
                loadedRoute.Grade = newGrade;
                Console.WriteLine($"Grade has been changed to {newGrade}");
            }
        }

        List<string> lines = new List<string>();

        foreach (PreviousRoute route in savedRoutes)
        {
            string line = $"{route.Name}|{route.Holds}|{route.Difficulty:F2}|{route.Grade}|{route.Sent}";
            lines.Add(line);
        }

        File.WriteAllLines("savedRoutes.txt", lines);

        Console.WriteLine("Press any key to continue.");

        Console.ReadKey(true);

            break;

        case 3:
            going = false;

            List<string> finalLines = new List<string>();

            foreach (PreviousRoute route in savedRoutes)
            {
                string line = $"{route.Name}|{route.Holds}|{route.Difficulty:F2}|{route.Grade}|{route.Sent}";
                finalLines.Add(line);
            }

            File.WriteAllLines("savedRoutes.txt", finalLines);


            break;

}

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



static (double, double) GetDifficultyRange(int grade)
{
    if (grade <= 4)
    {
        return (0, 35);
    }

    double minDifficulty = 35 + (grade - 5) * 15;

    double maxDifficulty = minDifficulty + 15;

    return (minDifficulty, maxDifficulty);
}



static double CalculateRouteDifficulty(Route route, double maxDistance)
{
    if (route.Holds.Count < 3)
    {
        return -1;
    }

    Route partialRoute = new Route();

    // Initialize both starting hands
    partialRoute.LeftHand = route.Holds[0];
    partialRoute.RightHand = route.Holds[1];

    partialRoute.Holds.Add(route.Holds[0]);
    partialRoute.Holds.Add(route.Holds[1]);

    partialRoute.LeftHandRating = partialRoute.LeftHand.StartRating;

    partialRoute.RightHandRating = partialRoute.RightHand.StartRating;

    double hardestMove = 0;
    double totalDifficulty = 0;

    for (int i = 2; i < route.Holds.Count; i++)
    {
        bool moveLeftHand = route.MoveHands[i - 2];

        Hold next = route.Holds[i];

        double difficulty =
            CalculateMoveDifficulty(
                partialRoute,
                next,
                moveLeftHand,
                maxDistance);

        if (difficulty < 0)
        {
            return -1;
        }

        totalDifficulty += difficulty;

        if (difficulty > hardestMove)
        {
            hardestMove = difficulty;
        }

        // Update hand position and grip rating
        if (moveLeftHand)
        {
            partialRoute.LeftHandRating = GetDirectionalRating(partialRoute.LeftHand!, next, true);

            partialRoute.LeftHand = next;
        }
        else
        {
            partialRoute.RightHandRating = GetDirectionalRating(partialRoute.RightHand!, next, false);

            partialRoute.RightHand = next;
        }

        partialRoute.Holds.Add(next);
        partialRoute.MoveHands.Add(moveLeftHand);
    }

    double averageMove =
        totalDifficulty / (route.Holds.Count - 2);

    return hardestMove * 0.7 +
           averageMove * 0.3;
}

static double CalculateMoveDifficulty(Route route, Hold next, bool moveLeftHand, double maxDistance = 7)
{
    if (route.LeftHand == null ||
        route.RightHand == null)
    {
        return -1;
    }

    Hold movingHand;
    Hold stayingHand;

    if (moveLeftHand)
    {
        movingHand = route.LeftHand;
        stayingHand = route.RightHand;
    }
    else
    {
        movingHand = route.RightHand;
        stayingHand = route.LeftHand;
    }

    // Don't move to a hold already occupied
    if (next == stayingHand || next == movingHand)
    {
        return -1;
    }

    // Check how far apart the hands would be
    double handSpan = CalculateDistance(next, stayingHand);

    if (handSpan > 7)
    {
        return -1;
    }
    double spanMultiplier = 1;

    if (handSpan > 4)
    {
        spanMultiplier += (handSpan - 4) * 0.2;
    }

    // Calculate distance from the actual moving hand
    double distance =
        CalculateDistance(movingHand, next);

    double minDistance = Math.Max(1, maxDistance - 4);

    if (distance < minDistance || distance > maxDistance)
    {
        return -1;
    }

    // Calculate destination hold quality
    double directionalRating =
        GetDirectionalRating(movingHand, next, moveLeftHand);

    if (directionalRating <= 0)
    {
        return -1;
    }

    // Hold difficulty
    double holdDifficulty =
        25 - directionalRating;

    // Exponential distance difficulty
    double distanceDifficulty =
        Math.Pow(2.5, Math.Max(0, distance - 3)) - 1;

    // Combination penalty
    double combinationPenalty =
        holdDifficulty * distanceDifficulty / 10;

    double baseDifficulty =
        holdDifficulty +
        distanceDifficulty +
        combinationPenalty;

    // Supporting hand quality
    double stayingHandRating =
        GetCurrentHandRating(route, !moveLeftHand);

    double handMultiplier =
        1 + (25 - stayingHandRating) / 25.0;

    // Keep existing foothold calculations
    double footScore = GetFootScore(route);

    double footMultiplier =
        1 + (25 - footScore) / 50.0;

    double crossingMultiplier =
    GetCrossingPenalty(next, stayingHand, moveLeftHand);

    return baseDifficulty * handMultiplier * footMultiplier * crossingMultiplier * spanMultiplier;
}



static (bool, double) ChooseBestHand(Route route, Hold next, double maxDistance)
{
    double leftDifficulty =
        CalculateMoveDifficulty(
            route, next, true, maxDistance);

    double rightDifficulty =
        CalculateMoveDifficulty(
            route, next, false, maxDistance);

    // Neither hand can make the move
    if (leftDifficulty < 0 && rightDifficulty < 0)
    {
        return (true, -1);
    }

    // Only the right hand can move
    if (leftDifficulty < 0)
    {
        return (false, rightDifficulty);
    }

    // Only the left hand can move
    if (rightDifficulty < 0)
    {
        return (true, leftDifficulty);
    }

    // Both hands can move: choose the easier one
    if (leftDifficulty < rightDifficulty)
    {
        return (true, leftDifficulty);
    }
    else if (rightDifficulty < leftDifficulty)
    {
        return (false, rightDifficulty);
    }
    else
    {
        // Randomly choose if both hands are equally good
        Random random = new Random();

        bool moveLeft = random.Next(2) == 0;
        return (moveLeft, leftDifficulty);
    }
}

static double GetCrossingPenalty(Hold next, Hold stayingHand, bool moveLeftHand)
{
    int crossingDistance = 0;

    if (moveLeftHand)
    {
        crossingDistance =
            next.Column - stayingHand.Column;
    }
    else
    {
        crossingDistance =
            stayingHand.Column - next.Column;
    }

    // No crossing
    if (crossingDistance <= 0)
    {
        return 1;
    }

    // Penalize crossing hands
    return 1 + crossingDistance * 0.25;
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



static double GetCurrentHandRating(Route route, bool leftHand)
{
    if (leftHand)
    {
        return route.LeftHandRating;
    }
    else
    {
        return route.RightHandRating;
    }
}

static double GetDirectionalRating(Hold current, Hold next, bool moveLeftHand)
{
    int x = next.Column - current.Column;
    int y = next.Row - current.Row;

    // Get the rating for the hand being used
    int handRating;

    if (moveLeftHand)
    {
        handRating = next.LeftRating;
    }
    else
    {
        handRating = next.RightRating;
    }

    if (handRating == 0)
    {
        return 0;
    }

    // Determine vertical rating
    int verticalRating = 0;

    if (y > 0)
    {
        verticalRating = next.UpRating;
    }
    else if (y < 0)
    {
        verticalRating = next.DownRating;
    }

    // Reject impossible vertical directions
    if (y != 0 && verticalRating == 0)
    {
        return 0;
    }

    // Horizontal movement only
    if (y == 0)
    {
        return handRating;
    }

    // Combine vertical and hand-specific ratings
    int horizontalDistance = Math.Abs(x);
    int verticalDistance = Math.Abs(y);

    double rating =
        (handRating * (horizontalDistance + 1) +
         verticalRating * verticalDistance)
        / (horizontalDistance + verticalDistance + 1.0);

    return rating;
}



static Route GenerateRoute(List<Hold> holds, double maxDistance)
{
    Random random = new Random();

    Route route = new Route();

    // Find valid starting pairs
    List<(Hold, Hold)> startingPairs =
        GetStartingPairs(holds);

    if (startingPairs.Count == 0)
    {
        return route;
    }

    // Choose a random starting pair
    (Hold first, Hold second) =
        startingPairs[random.Next(startingPairs.Count)];

    // Put the leftmost hold in the left hand
    if (first.Column <= second.Column)
    {
        route.LeftHand = first;
        route.RightHand = second;
    }
    else
    {
        route.LeftHand = second;
        route.RightHand = first;
    }

    // Store starts in left-to-right order
    route.Holds.Add(route.LeftHand);
    route.Holds.Add(route.RightHand);

    // Set the starting hand ratings
    route.LeftHandRating = route.LeftHand.StartRating;
    route.RightHandRating = route.RightHand.StartRating;

    // Generate up to 12 moves
    for (int move = 0; move < 12; move++)
    {
        Hold current =
            route.Holds[route.Holds.Count - 1];

        if (current.TopRating > 0)
        {
            break;
        }

        List<(Hold, bool, double)> possibleMoves =
            new List<(Hold, bool, double)>();

        foreach (Hold next in holds)
        {
            // Don't reuse holds
            if (route.Holds.Contains(next))
            {
                continue;
            }

            // Keep routes generally moving upward
            if (next.Row <= current.Row)
            {
                continue;
            }

            // Determine which hand makes the easier move
            (bool moveLeft, double difficulty) =
                ChooseBestHand(route, next, maxDistance);

            if (difficulty < 0)
            {
                continue;
            }

            possibleMoves.Add(
                (next, moveLeft, difficulty));
        }

        if (possibleMoves.Count == 0)
        {
            break;
        }

        // Randomly choose a valid move
        (Hold chosen, bool moveLeftHand, double difficultyScore) =
            possibleMoves[random.Next(possibleMoves.Count)];

        // Record the move
        route.Holds.Add(chosen);
        route.MoveHands.Add(moveLeftHand);

        // Update the correct hand and its grip rating
        if (moveLeftHand)
        {
            route.LeftHandRating = GetDirectionalRating(route.LeftHand!, chosen, true);

            route.LeftHand = chosen;
        }
        else
        {
            route.RightHandRating = GetDirectionalRating(route.RightHand!, chosen, false);

            route.RightHand = chosen;
        }
        route.Difficulty += difficultyScore;
    }

    return route;
}

static Route GenerateCompleteRoute(List<Hold> holds, int requestedGrade)
{
    int maxAttempts = 100000;

    // Get difficulty limits
    (double minDifficulty, double maxDifficulty) =
        GetDifficultyRange(requestedGrade);

    // Get distance limits
    double maxAverageDistance =
        GetMaxAverageDistance(requestedGrade);

    double maxDistance = maxAverageDistance + 2;

    for (int attempt = 0; attempt < maxAttempts; attempt++)
    {
        Route route = GenerateRoute(holds, maxDistance);

        // Make sure the route finishes
        if (!IsRouteComplete(route))
        {
            continue;
        }

        // Check average move distance
        double averageDistance =
            CalculateAverageMoveDistance(route);

        if (averageDistance > maxAverageDistance)
        {
            continue;
        }

        // Calculate difficulty score
        double difficulty =
            CalculateRouteDifficulty(route, maxDistance);

        if (difficulty >= minDifficulty &&
            difficulty <= maxDifficulty)
        {
            route.Difficulty = difficulty;
            route.Grade = $"V{requestedGrade}";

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

static double GetMaxAverageDistance(int grade)
{
    if (grade <= 5)
    {
        return 5;
    }
    else if (grade <= 6)
    {
        return 5;
    }
    else if (grade <= 7)
    {
        return 5.25;
    }
    else if (grade <= 8)
    {
        return 5.5;
    }
    else if (grade <= 9)
    {
        return 5.75;
    }
    else if (grade <= 10)
    {
        return 6;
    }
    else if (grade <= 11)
    {
        return 6.25;
    }
    else
    {
        return 6.5;
    }
}

static double CalculateAverageMoveDistance(Route route)
{
    if (route.Holds.Count < 3)
    {
        return 0;
    }

    Hold leftHand = route.Holds[0];
    Hold rightHand = route.Holds[1];

    double totalDistance = 0;
    int moveCount = 0;

    for (int i = 2; i < route.Holds.Count; i++)
    {
        bool moveLeft = route.MoveHands[i - 2];

        Hold next = route.Holds[i];

        if (moveLeft)
        {
            totalDistance += CalculateDistance(leftHand, next);
            leftHand = next;
        }
        else
        {
            totalDistance += CalculateDistance(rightHand, next);
            rightHand = next;
        }

        moveCount++;
    }

    return totalDistance / moveCount;
}



static void SaveRoute(Route route, List<PreviousRoute> savedRoutes)
{
    Console.Write("What would you like to name this route? ");
    string name = Console.ReadLine()!;

    string start = $"{route.Holds[0].Name} + {route.Holds[1].Name}";

    string savedRoute = start;

    for (int i = 2; i < route.Holds.Count; i++)
    {
        savedRoute += ", " + route.Holds[i].Name;
    }

    // Format the difficulty rating
    string difficulty = route.Difficulty.ToString("F2");

    Console.WriteLine(@"Did you send the route?
Y = Yes  N = No");
     string answer = Console.ReadLine()!;
        while (answer.ToUpper() != "Y" && answer.ToUpper() != "N")
        {
            Console.WriteLine(@"Please enter a valid answer.
Y = Yes  N = No");
            answer = Console.ReadLine()!;
        }
    
    bool sent = false;
    if (answer.ToUpper() == "Y")
    {
        sent = true;
    }

    string line = $"{name}|{savedRoute}|{difficulty}|{route.Grade}|{sent}";

    PreviousRoute preRoute = new PreviousRoute();
    preRoute.Name = name;
    preRoute.Holds = savedRoute;
    if (!double.TryParse(difficulty, out preRoute.Difficulty))
    {
        Console.WriteLine("Route Difficulty did not save successfully.");
        preRoute.Difficulty = 0;
    }
    preRoute.Grade = route.Grade;
    preRoute.Sent = sent;

    savedRoutes.Add(preRoute);
    File.AppendAllText("savedRoutes.txt", line + Environment.NewLine);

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

    public Hold? LeftHand;
    public Hold? RightHand;

    public List<bool> MoveHands = new List<bool>();

    public double LeftHandRating;
    public double RightHandRating;  

    public double Difficulty;

    public string Grade = "";
}

class PreviousRoute
{
    public string Name = "";
    public string Holds = "";
    public double Difficulty = 0;
    public string Grade = "";
    public bool Sent = false;

}

