using CrapsSimulator;
using OscarsGrindSimulator;
using System;
using System.Collections.Generic;
using System.Text;

namespace CrapsSimulator.Strategies;

public interface IBettingStrategy
{
    string Name { get; }

    int CurrentBet { get; }

    void RecordResult(BetResult result);

    void Reset();
}
