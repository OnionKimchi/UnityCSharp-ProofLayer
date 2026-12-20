# Annotation language (provisional)
Prefer existing ACSL/JML conventions; these are precedents, not a C# standard. Select and document exact semantics before freezing grammar. Use /*@ ... */ and optionally //@. Candidate clauses: requires, ensures, invariant, assert, assigns; expressions: \old, \result, \forall, \exists, ==>. Preserve C# integer and checked/unchecked semantics; distinguish mathematical integers and floating point. Define scope, purity, aliasing, exceptions and frame conditions. Unknown clauses must not be silently ignored. Extensions require collision review and reserved project prefix (not yet chosen).
Example:
```csharp
/*@ requires hp >= 0; requires damage >= 0;
    ensures \result >= 0; ensures \result <= hp; */
int Damage(int hp, int damage) => System.Math.Max(0, hp - damage);
```
No claim of compatibility until grammar and semantics are tested.