# Product specification (draft)
## Goals
Independent, read-only C# verifier, Unity-first but general-purpose. Inline formal contracts exclusively in comments; no target packages, namespace imports, attributes, runtime calls, separate specification scripts or compiler modifications. Removing verifier leaves target unchanged. Ordinary compilation is independent of verification; optional release gates are explicit policy.
## Layers
1. Automatic C# safety obligations: null, bounds, integer division, overflow, casts; later termination, concurrency and resource models.
2. Unity static asset and lifecycle analysis: serialized references, scenes, prefabs, component requirements, tags/layers, Animator parameters, destroyed-object semantics and initialization ordering. Distinguish heuristics from proofs.
3. Formal contracts: pre/postconditions, invariants, frame conditions, state transitions, gameplay and physics properties. Check callers and external assumptions, not just individual files.
## Diagnostics
Missing/weak contracts: warnings (weakness judged against explicit policy or detected obligations, not inferred intent). Malformed or contradictory contracts: specification error. Concrete counterexample: refuted. Solver timeout: unknown. Unsupported semantics: unsupported. Proven only relative to explicit assumptions and supported semantics. Unity compilation remains unaffected. Report source spans, obligation, evidence, counterexample, assumptions and coverage; JSON/SARIF and human-readable output.
## AI workflow
Audit project, annotate comments, reverify, review inferred intent, repair code only in separately authorized mode. Do not hide findings or strengthen preconditions without checking callers. Incremental dependency-aware verification and cache invalidation.
## Acceptance
No target dependency; unchanged compilation; deterministic fixture diagnostics; safe counterparts; cross-file caller checking; explicit unsupported boundaries. No blanket runtime-safety claim. External systems, native engine and compiler correctness are trust boundaries.