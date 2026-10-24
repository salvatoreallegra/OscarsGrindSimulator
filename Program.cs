
using CrapsSimulator;
using CrapsSimulator.Strategies;
using OscarsGrindSimulator;
using System;

// ======================================
// CRAPS BETTING STRATEGY SIMULATOR
// ======================================

const int StartingBankroll = 3000;
const int TableMaximum = 1000;
const int NumberOfBets = 10000;

Random random = new Random();

// SELECT CRAPS BET
Console.WriteLine("=== CRAPS SIMULATOR ===");
Console.WriteLine();
Console.WriteLine("Choose your craps bet:");
Console.WriteLine("1. Pass Line");
Console.WriteLine("2. Don't Pass");
Console.Write("Selection: ");

string? betChoice = Console.ReadLine();

bool playDontPass = betChoice == "2";

// SELECT BETTING STRATEGY
Console.WriteLine();
Console.WriteLine("Choose your betting strategy:");
Console.WriteLine("1. Flat Betting");
Console.WriteLine("2. Martingale");
Console.WriteLine("3. Oscar's Grind");
Console.WriteLine("4. D'Alembert");
Console.Write("Selection: ");

string? strategyChoice = Console.ReadLine();

IBettingStrategy strategy = strategyChoice switch
{
    "1" => new FlatBettingStrategy(),
    "2" => new MartingaleStrategy(),
    "3" => new OscarsGrindStrategy(),
    "4" => new DAlembertStrategy(),
    _ => new FlatBettingStrategy()
};

strategy.Reset();

// STATISTICS
int bankroll = StartingBankroll;
int wins = 0;
int losses = 0;
int pushes = 0;
int betsPlayed = 0;

int largestBet = 0;
int tableMaxReached = 0;

int currentWinStreak = 0;
int currentLossStreak = 0;
int longestWinStreak = 0;
int longestLossStreak = 0;

int highestBankroll = StartingBankroll;
int lowestBankroll = StartingBankroll;

int peakBankroll = StartingBankroll;
int maximumDrawdown = 0;

// SIMULATION
for (int i = 0; i < NumberOfBets; i++)
{
    int bet = strategy.CurrentBet;

    // Safety checks
    if (bet > TableMaximum)
    {
        Console.WriteLine("Table maximum exceeded.");
        break;
    }

    if (bet > bankroll)
    {
        Console.WriteLine("Insufficient bankroll to continue.");
        break;
    }

    if (bet > largestBet)
        largestBet = bet;

    if (bet == TableMaximum)
        tableMaxReached++;

    BetResult result = playDontPass
        ? DontPassBet()
        : PassLineBet();

    betsPlayed++;

    switch (result)
    {
        case BetResult.Win:
            bankroll += bet;
            wins++;

            currentWinStreak++;
            currentLossStreak = 0;

            longestWinStreak = Math.Max(
                longestWinStreak,
                currentWinStreak);

            break;

        case BetResult.Loss:
            bankroll -= bet;
            losses++;

            currentLossStreak++;
            currentWinStreak = 0;

            longestLossStreak = Math.Max(
                longestLossStreak,
                currentLossStreak);

            break;

        case BetResult.Push:
            pushes++;
            break;
    }

    // Strategy determines the NEXT wager
    strategy.RecordResult(result);

    highestBankroll = Math.Max(highestBankroll, bankroll);
    lowestBankroll = Math.Min(lowestBankroll, bankroll);

    peakBankroll = Math.Max(peakBankroll, bankroll);

    int drawdown = peakBankroll - bankroll;

    maximumDrawdown = Math.Max(
        maximumDrawdown,
        drawdown);
}

// RESULTS
int profit = bankroll - StartingBankroll;

double winPercentage = wins + losses > 0
    ? (double)wins / (wins + losses) * 100
    : 0;

Console.WriteLine();
Console.WriteLine("========== RESULTS ==========");
Console.WriteLine($"Craps Bet: {(playDontPass ? "Don't Pass" : "Pass Line")}");
Console.WriteLine($"Strategy: {strategy.Name}");
Console.WriteLine();
Console.WriteLine($"Starting Bankroll: ${StartingBankroll:N0}");
Console.WriteLine($"Ending Bankroll:   ${bankroll:N0}");
Console.WriteLine($"Net Profit:       ${profit:N0}");
Console.WriteLine();
Console.WriteLine($"Bets Played: {betsPlayed:N0}");
Console.WriteLine($"Wins:        {wins:N0}");
Console.WriteLine($"Losses:      {losses:N0}");
Console.WriteLine($"Pushes:      {pushes:N0}");
Console.WriteLine($"Win Rate:    {winPercentage:F2}%");
Console.WriteLine();
Console.WriteLine($"Largest Bet:          ${largestBet:N0}");
Console.WriteLine($"Table Maximum Reached: {tableMaxReached:N0}");
Console.WriteLine();
Console.WriteLine($"Longest Winning Streak: {longestWinStreak}");
Console.WriteLine($"Longest Losing Streak:  {longestLossStreak}");
Console.WriteLine();
Console.WriteLine($"Highest Bankroll: ${highestBankroll:N0}");
Console.WriteLine($"Lowest Bankroll:  ${lowestBankroll:N0}");
Console.WriteLine($"Maximum Drawdown: ${maximumDrawdown:N0}");
Console.WriteLine("=============================");

// ======================================
// CRAPS GAME LOGIC
// ======================================

int RollDice()
{
    int die1 = random.Next(1, 7);
    int die2 = random.Next(1, 7);

    return die1 + die2;
}

BetResult PassLineBet()
{
    int roll = RollDice();

    // Come-out roll
    if (roll == 7 || roll == 11)
        return BetResult.Win;

    if (roll == 2 || roll == 3 || roll == 12)
        return BetResult.Loss;

    // Point established
    int point = roll;

    while (true)
    {
        roll = RollDice();

        if (roll == point)
            return BetResult.Win;

        if (roll == 7)
            return BetResult.Loss;
    }
}

BetResult DontPassBet()
{
    int roll = RollDice();

    // Come-out roll
    if (roll == 2 || roll == 3)
        return BetResult.Win;

    if (roll == 12)
        return BetResult.Push;

    if (roll == 7 || roll == 11)
        return BetResult.Loss;

    // Point established
    int point = roll;

    while (true)
    {
        roll = RollDice();

        if (roll == 7)
            return BetResult.Win;

        if (roll == point)
            return BetResult.Loss;
    }
}
