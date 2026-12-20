public static class Contracts {
    /*@ requires hp >= 0; requires damage >= 0; ensures \result >= 0; */
    public static int DamageBad(int hp, int damage) => hp - damage;
    /*@ requires hp >= 0; requires damage >= 0; ensures \result >= 0; */
    public static int DamageGood(int hp, int damage) => damage >= hp ? 0 : hp - damage;
    /*@ requires x > 0; requires x < 0; ensures \result == 42; */
    public static int Vacuous(int x) => x;
    // Missing contract: warning under coverage policy.
    public static int Unspecified(int x) => x;
}