using OscarsGrindSimulator;
using System;
using System.Collections.Generic;
using System.Text;

namespace CrapsSimulator.Strategies;

public class DAlembertStrategy : IBettingStrategy
{
    private const int BaseBet = 1;
    private const int TableMax = 1000;

    private int _bet = BaseBet;

    public string Name => "D'Alembert";

    public int CurrentBet => _bet;

    public void RecordResult(BetResult result)
    {
        if (result == BetResult.Win)
        {
            _bet = Math.Max(BaseBet, _bet - 1);
        }
        else if (result == BetResult.Loss)
        {
            _bet = Math.Min(TableMax, _bet + 1);
        }
    }

    public void Reset()
    {
        _bet = BaseBet;
    }
}
