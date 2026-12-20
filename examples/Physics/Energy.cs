public static class Energy {
    // Integer toy model, not a physical solver.
    /*@ requires energy >= 0; requires energy < int.MaxValue; ensures \result <= energy; */
    public static int Bad(int energy) => energy + 1;
    /*@ requires energy >= 0; ensures \result <= energy; */
    public static int Good(int energy) => energy / 2;
}