using OscarsGrindSimulator;
using System;
using System.Collections.Generic;
using System.Text;

namespace CrapsSimulator.Strategies;

public class OscarsGrindStrategy : IBettingStrategy
{
    private const int BaseBet = 1;
    private const int TableMax = 1000;

    private int _bet = BaseBet;
    private int _cycleProfit = 0;

    public string Name => "Oscar's Grind";

    public int CurrentBet => _bet;

    public void RecordResult(BetResult result)
    {
        if (result == BetResult.Push)
            return;

        if (result == BetResult.Win)
        {
            _cycleProfit += _bet;

            if (_cycleProfit >= BaseBet)
            {
                Reset();
                return;
            }

            _bet++;
        }
        else
        {
            _cycleProfit -= _bet;
        }

        // Don't wager more than needed to finish the cycle.
        // Respect the table maximum.
        int amountNeeded = BaseBet - _cycleProfit;

        _bet = Math.Min(_bet, Math.Min(amountNeeded, TableMax));
    }

    public void Reset()
    {
        _bet = BaseBet;
        _cycleProfit = 0;
    }
}
