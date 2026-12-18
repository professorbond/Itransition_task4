using Rps.Domain;

namespace Rps.Contracts;

public sealed record RevealResponse(int ComputerIndex, string ComputerMove, string Key, Outcome Outcome);
