namespace PolarisStructs.Tekken.Flow;

/// <summary>The kind of online match, as the first int of the game's online match state. It is set as soon as the player starts
/// looking for a match, so it doesn't mean one is being played. The values are for 3.03.05: the December 2026 update put a new
/// one in front and moved all of them up by one, so check them again after an update. The game also has 9 and 10 for event
/// matches, which have not been seen in game.</summary>
public enum OnlineMatchKind
{
    None = 0,
    Practice = 1,
    Quick = 2,
    Ranked = 3,
    Group = 4,
    Player = 5,
    TekkenBall = 7,
    GhostVsGhost = 8,
}
