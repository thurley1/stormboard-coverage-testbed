# coverage-testbed

A tiny, purpose-built .NET solution for verifying **Spec 171 — coverage-report ingest** end-to-end.
Like `testedness-testbed/` and `rpg-testbed/`, it is **not** part of `StormBoard.slnx` and is never
compiled by the main build. It exists to be:

1. **Ingested into StormBoard** (4 known production types), and
2. **Run under coverage** (`dotnet test --collect:"XPlat Code Coverage"`) to produce a real
   cobertura report you can upload on the Testing tab → Runtime Coverage panel.

Because every class is deliberate, we know exactly what the overlay should show.

## Structure

```
src/CoverageTestbed/            # 4 production classes (net10.0 classlib)
  PricingCalculator.cs          # well tested + well asserted
  TaxCalculator.cs              # executed by a smoke test that asserts nothing
  DiscountPolicy.cs             # no test references it
  LegacyReport.cs               # no test references it
tests/CoverageTestbed.Tests/    # xUnit + coverlet.collector
  PricingCalculatorTests.cs     # thorough asserts
  TaxCalculatorSmokeTests.cs    # calls TaxCalculator, asserts nothing
coverage.cobertura.xml          # committed sample report (regenerate as below)
```

## Expected coverage (from the committed report)

| Type | Covered / Total | % |
|------|-----------------|---|
| PricingCalculator | 30 / 32 | 93.8% (the `cost < 0` throw is left uncovered) |
| TaxCalculator | 14 / 14 | 100% (executed by the smoke test) |
| DiscountPolicy | 0 / 12 | 0% |
| LegacyReport | 0 / 16 | 0% |
| **Overall (matched)** | **44 / 74** | **59.5%** |

## Expected StormBoard overlay (after ingest + Testing → Generate + upload)

- **4 matched types, 0 unmatched** — every report file base-name maps to an ingested type.
- **Overall line coverage 59.5%**, badged **`Ingested · Cobertura`**.
- **One divergence:** `TaxCalculator` → **ExecutedButWeaklyAsserted** (100% covered at runtime, but its
  only test asserts nothing → Weak assertion band). `DiscountPolicy`/`LegacyReport` are 0%-and-Weak
  (both signals agree they're untested) so they do **not** raise a divergence.

These exact numbers are asserted by `CoverageTestbedIntegrationTests` in `StormBoard.CodeAnalysis.Tests`.

## Regenerate the report

```bash
cd coverage-testbed
dotnet test tests/CoverageTestbed.Tests/CoverageTestbed.Tests.csproj \
  --collect:"XPlat Code Coverage" --results-directory ./TestResults
cp TestResults/*/coverage.cobertura.xml ./coverage.cobertura.xml
```

If you change the testbed classes/tests, regenerate and update the tables above + the integration test.

## Optional: demonstrate the other divergence

`AssertedButNotExecuted` (Good band but zero runtime coverage) needs the coverage report and the tests
to disagree — e.g. add a well-asserted `RefundPolicyTests`, then regenerate coverage with a filter that
excludes it (`--filter "FullyQualifiedName!~RefundPolicy"`) so `RefundPolicy` shows 0% while StormBoard
still sees it as well-asserted.
