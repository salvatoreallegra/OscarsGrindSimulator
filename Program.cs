using OscarsGrindSimulator;

const int totalBets = 10000;
const int tableMax = 1000;

int tableMaxReached = 0;
int betAmount = 1;
int profit = 0;
int gamesWon = 0;
int gamesLost = 0;
int gamesPushed = 0;
int largestWagerSoFar = betAmount;

int currentWinStreak = 0;
int longestWinStreak = 0;
int currentLossStreak = 0;
int longestLossStreak = 0;

Random random = new Random();

BetResult[] betResults = new BetResult[totalBets];

// Choose betting strategy
Console.WriteLine("CRAPS SIMULATOR");
Console.WriteLine("----------------");
Console.WriteLine("1. Pass Line");
Console.WriteLine("2. Don't Pass");
Console.Write("Choose your bet (1 or 2): ");

string? selection = Console.ReadLine();

while (selection != "1" && selection != "2")
{
    Console.Write("Invalid selection. Enter 1 or 2: ");
    selection = Console.ReadLine();
}

string betType = selection == "1" ? "Pass Line" : "Don't Pass";

Console.WriteLine($"\nSimulating {totalBets:N0} {betType} bets...\n");

// Run simulation
for (int i = 0; i < totalBets; i++)
{
    BetResult result = selection == "1"
        ? PassLineBet()
        : DontPassBet();

    betResults[i] = result;

    if (betAmount > largestWagerSoFar)
    {
        largestWagerSoFar = betAmount;
    }

    if (result == BetResult.Win)
    {
        profit += betAmount;
        gamesWon++;
        betAmount = 1;
    }
    else if (result == BetResult.Loss)
    {
        profit -= betAmount;
        gamesLost++;

        betAmount *= 2;

        if (betAmount > tableMax)
        {
            betAmount = 1;
            tableMaxReached++;
        }
    }
    else
    {
        // Push: No money won or lost.
        // Keep the same wager for the next bet.
        gamesPushed++;
    }
}

// Analyze winning and losing streaks
foreach (BetResult result in betResults)
{
    if (result == BetResult.Win)
    {
        currentWinStreak++;
        currentLossStreak = 0;

        if (currentWinStreak > longestWinStreak)
        {
            longestWinStreak = currentWinStreak;
        }
    }
    else if (result == BetResult.Loss)
    {
        currentLossStreak++;
        currentWinStreak = 0;

        if (currentLossStreak > longestLossStreak)
        {
            longestLossStreak = currentLossStreak;
        }
    }

    // Push does not interrupt either streak.
}

double winPercentage = gamesWon + gamesLost > 0
    ? (double)gamesWon / (gamesWon + gamesLost) * 100
    : 0;

// Display results
Console.WriteLine("SIMULATION RESULTS");
Console.WriteLine("------------------------------");
Console.WriteLine($"Bet Type:             {betType}");
Console.WriteLine($"Total Bets:           {totalBets:N0}");
Console.WriteLine($"Profit/Loss:          ${profit:N0}");
Console.WriteLine($"Games Won:            {gamesWon:N0}");
Console.WriteLine($"Games Lost:           {gamesLost:N0}");
Console.WriteLine($"Games Pushed:         {gamesPushed:N0}");
Console.WriteLine($"Win Percentage:       {winPercentage:F2}%");
Console.WriteLine($"Table Max Reached:    {tableMaxReached:N0}");
Console.WriteLine($"Largest Wager:        ${largestWagerSoFar:N0}");
Console.WriteLine($"Longest Win Streak:   {longestWinStreak}");
Console.WriteLine($"Longest Loss Streak:  {longestLossStreak}");


// ---------------- FUNCTIONS ----------------

int RollDice()
{
    int dice1 = random.Next(1, 7);
    int dice2 = random.Next(1, 7);

    return dice1 + dice2;
}

BetResult PassLineBet()
{
    int number = RollDice();

    // Come-out roll
    if (number == 7 || number == 11)
    {
        return BetResult.Win;
    }

    if (number == 2 || number == 3 || number == 12)
    {
        return BetResult.Loss;
    }

    // Establish point
    int point = number;

    while (true)
    {
        number = RollDice();

        if (number == point)
        {
            return BetResult.Win;
        }

        if (number == 7)
        {
            return BetResult.Loss;
        }
    }
}

BetResult DontPassBet()
{
    int number = RollDice();

    // Come-out roll
    if (number == 2 || number == 3)
    {
        return BetResult.Win;
    }

    if (number == 7 || number == 11)
    {
        return BetResult.Loss;
    }

    if (number == 12)
    {
        return BetResult.Push;
    }

    // Establish point
    int point = number;

    while (true)
    {
        number = RollDice();

        if (number == 7)
        {
            return BetResult.Win;
        }

        if (number == point)
        {
            return BetResult.Loss;
        }
    }
}