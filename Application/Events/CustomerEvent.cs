namespace Application.Events;

public abstract record CustomerEvent(
    string CustomerId,
    int Revision) : Event($"Customer:{CustomerId}", Revision);
