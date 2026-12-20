# UnityCSharp-ProofLayer

Non-invasive, comment-based formal verification for C# and Unity, with zero dependencies in target projects.

**Status: specification and test fixtures; verifier not implemented.**

Independent CLI, ordinary C# and optional inline formal contracts. Removing the verifier must not change target compilation or runtime behavior. Unity is the first integration target.

- [Specification](docs/SPECIFICATION.md)
- [Architecture](docs/ARCHITECTURE.md)
- [Annotation language draft](docs/ANNOTATION_STANDARD.md)
- [Prior art](docs/PRIOR_ART.md)
- [Roadmap](docs/ROADMAP.md)
- [Agent instructions](AGENTS.md)
- [Examples](examples/README.md)
- [Unity benchmark candidates](benchmarks/UnityGames/README.md)
- [Test plan](tests/README.md)

## Example (proposed syntax)
```csharp
/*@ requires hp >= 0; requires damage >= 0;
    ensures \result >= 0; ensures \result <= hp; */
int Damage(int hp, int damage) => System.Math.Max(0, hp - damage);
```
Ordinary compilation remains independent. Missing or weak specifications produce advisory warnings; counterexamples are verification errors, not C# compilation errors. Optional CI policy may gate release.
