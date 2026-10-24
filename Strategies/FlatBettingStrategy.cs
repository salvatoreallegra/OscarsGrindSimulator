using OscarsGrindSimulator;
using System;
using System.Collections.Generic;
using System.Text;

namespace CrapsSimulator.Strategies;

public class FlatBettingStrategy : IBettingStrategy
{
    public string Name => "Flat Betting";

    public int CurrentBet => 1;

    public void RecordResult(BetResult result)
    {
        // Bet never changes.
    }

    public void Reset()
    {
    }
}
