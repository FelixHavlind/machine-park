namespace MachinePark.Shared;

public sealed record Machine(
    Guid Id,
    string Name,
    bool Active,
    string LastData,
    DateTime LastUpdate
);