using OscarsGrindSimulator;
using System;
using System.Collections.Generic;
using System.Text;

namespace CrapsSimulator.Strategies;

public class MartingaleStrategy : IBettingStrategy
{
    private const int BaseBet = 1;
    private const int TableMax = 1000;

    private int _bet = BaseBet;

    public string Name => "Martingale";

    public int CurrentBet => _bet;

    public void RecordResult(BetResult result)
    {
        if (result == BetResult.Win)
        {
            _bet = BaseBet;
        }
        else if (result == BetResult.Loss)
        {
            _bet = _bet > TableMax / 2
                ? BaseBet
                : _bet * 2;
        }
    }

    public void Reset()
    {
        _bet = BaseBet;
    }
}
