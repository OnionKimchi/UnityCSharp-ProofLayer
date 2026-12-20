using System;
public static class SafetyCases {
    public static int NullBad() { int[] a = null; return a.Length; }
    public static int NullGood() { int[] a = new int[1]; return a.Length; }
    public static int BoundsBad() { return new int[1][1]; }
    public static int BoundsGood() { return new int[1][0]; }
    public static int DivideBad(int x) { int zero = 0; return x / zero; }
    public static int DivideGood(int x) { return x / 1; }
    public static int OverflowBad() { int x = int.MaxValue; return checked(x + 1); }
    public static int OverflowGood() { int x = int.MaxValue; return checked(x - 1); }
    public static int CastBad() { object x = "text"; return (int)x; }
    public static int CastGood() { object x = 1; return (int)x; }
}