

int profit = 0;
Random random = new Random();
int gamesWon = 0;
int gamesLost = 0;
double winPercentage = 0.0;
int RollDice()
{
    
    int dice1 = random.Next(1, 7);
    int dice2 = random.Next(1, 7);
    return dice1 + dice2; // Returns the sum of two dice rolls
}

bool PassLineBet()
{
    
    int number = RollDice();
    if(number == 7 || number == 11)
    {
        return true; // Win on first roll
    }
    else if (number == 2 || number == 3 || number == 12)
    {
        return false; // Lose on first roll
    }
    else
    {
        int point = number;
        while (true)
        {
            number = RollDice();
            if (number == point)
            {
                return true; // Win by hitting the point
            }
            else if (number == 7)
            {
                return false; // Lose by rolling a 7
            }
        }
    }
}

for (int i = 0; i < 10000; i++)
{
    bool result = PassLineBet();
    if (result)
    {
        profit += 1; // Win $10
        gamesWon++;
    }
    else
    {
        profit -= 1; // Lose $10
        gamesLost++;
    }
}

winPercentage = (double)gamesWon / (gamesWon + gamesLost) * 100;

Console.WriteLine($"Profit/Loss Result: {profit}");
Console.WriteLine($"Games Won: {gamesWon}");
Console.WriteLine($"Games Lost: {gamesLost}");
Console.WriteLine($"Win Percentage: {winPercentage:F2}%");