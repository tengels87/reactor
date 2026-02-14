using System;

public static class GameEvents {
    public static Action<int> PlayerWon;
    public static Action<int> PlayerLost;
    public static Action RoundDraw;
}