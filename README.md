# Drug Management UI Automation (Playwright + C#, Reqnroll BDD, AI-assisted)

[![UI tests](https://github.com/ThatsAjit/drug-management-playwright-dotnet/actions/workflows/ui-tests.yml/badge.svg)](https://github.com/ThatsAjit/drug-management-playwright-dotnet/actions/workflows/ui-tests.yml)

Playwright / Reqnroll / NUnit framework (.NET 8) for a pharmacy inventory application: the **MedStock
Pharmacy** demo at https://thatsajit.github.io/demo/pharmacy/ (a static app published with this portfolio;
its data lives in the browser and every scenario opens it with `?reset=1`, so runs are independent and
deterministic). Covers the inventory table with search and filters, adding drugs with validation,
dispensing against stock and prescriptions, the dispense log, and low-stock / expiry alerts.

The framework carries the same AI layer as [ai-assisted-playwright-dotnet](https://github.com/ThatsAjit/ai-assisted-playwright-dotnet),
built on the official Anthropic C# SDK: self-healing selectors (a broken selector plus the element's intent
and the live DOM go to Claude, the proposal is verified, cached and logged), failure triage attached to
the test results, and a scenario drafter that writes Gherkin from a plain-English requirement using only
existing steps. Without an `ANTHROPIC_API_KEY` it runs offline with heuristic fallbacks, so CI stays green.

Scenarios are written in Gherkin under `Features/`. Step definitions drive one page object (`PharmacyPage`,
the app is a single page with tabs) and share a per-scenario `ScenarioState` through Reqnroll context
injection. Failed scenarios keep a Playwright trace, a screenshot and a triage note.

Matching frameworks for the drug-management domain: `drug-management-selenium-java` and `drug-management-restassured-java`.

## Features and scenarios (38)

| Feature (tag) | Scenario |
|---|---|
| inventory (`@inventory`) | The inventory lists the seeded drugs |
| inventory | Searching by name filters the table |
| inventory | Filtering by dosage form shows only that form |
| inventory | The prescription-only filter hides over-the-counter drugs |
| inventory | Low stock and expiring drugs are flagged in the table |
| inventory | Adding a drug with valid details puts it in the inventory |
| inventory | Adding a drug without a name or expiry is rejected |
| inventory | A duplicate drug and strength is rejected |
| dispense (`@dispense`) | Dispensing an over-the-counter drug reduces its stock and is logged |
| dispense | A prescription drug cannot be dispensed without a prescription number |
| dispense | A prescription drug is dispensed with a prescription number |
| dispense | Dispensing more than the available stock is refused |
| dispense | Dispensing without a patient name is refused |
| restock (`@restock`) | Receiving stock takes a drug off the low-stock list and is logged |
| restock | Receiving stock with a new expiry clears the expiring flag |
| restock | Receiving zero quantity is refused |
| restock | Reorder suggestions cover every low-stock drug |
| alerts (`@alerts`) | Low stock and expiring drugs are listed with a badge count |
| alerts | Dispensing a drug below its reorder level adds it to the low stock list |
| ai-assisted (`@ai`) | A search field whose locator no longer matches is healed or served from cache and the filter still works |
| ai-assisted | Two broken locators on the add-drug form are healed and the drug is added |
| ai-assisted | A healed locator is cached and reused instead of being healed again |
| dashboard (`@dashboard`) | The inventory summary totals the seeded stock |
| dashboard | Dispensing lowers the units and the stock value |
| dashboard | Adding a drug raises every total |
| dashboard | The dispense form hints the stock and whether a prescription is needed |
| dashboard | A fresh log says nothing has been dispensed |
| dashboard | Resetting the demo data restores the seeded stock |
| dashboard | A past expiry and a negative price are both rejected |
| returns (`@returns`) | A new log entry is marked Dispensed and can be returned |
| returns | Returning a dispense puts the units back in stock |
| returns | A returned entry is marked Returned and cannot be returned again |
| returns | Returning restores the inventory totals |
| returns | Returning a drug takes it back off the low stock list |
| returns | Only the chosen entry is returned |
| returns | Searching the log by patient shows only that patient's entries |
| returns | Searching the log by drug name finds who received it |
| returns | A log search with no match says so and keeps the totals |

NUnit runs scenarios alphabetically and the heal cache lives for the run, so the `@ai` assertions are
written to be order-independent (cache contents rather than counts where a selector is shared).

## Running

Requirements: .NET 8 SDK; Playwright browsers (`pwsh bin/Debug/net8.0/playwright.ps1 install chromium` after the first build).

```powershell
dotnet build; dotnet test
```

By tag, or with Claude:

```powershell
dotnet test --filter "TestCategory=dispense"
$env:ANTHROPIC_API_KEY = "<your key>"; dotnet test --filter "TestCategory=ai"
```

| Setting | Env var | Default |
|---|---|---|
| Base URL, browser, headless, trace | `BASE_URL`, `BROWSER`, `HEADLESS`, `PW_TRACE` (`appsettings.json`) | demo URL, chromium, true, retain-on-failure |
| AI on/off, model | `AI_ENABLED`, `AI_MODEL` | on, `claude-opus-5-5` |

Artifacts under `bin/<config>/net8.0/test-artifacts/`: `ai/heals.json`, per-scenario heal logs and triage
notes, screenshots and traces on failure.

## Continuous integration

`.github/workflows/ui-tests.yml` builds, installs Chromium and runs the suite on every push, passing the
`ANTHROPIC_API_KEY` secret when configured, and uploads the results and artifacts.

## Layout

```
PharmacyTests.csproj             Playwright, Reqnroll.NUnit, NUnit, Anthropic
Support/AiAssistant.cs           Anthropic SDK wrapper, online/offline switch, usage summary
Support/SelfHealingLocators.cs   heal with Claude or heuristics, run cache, heals.json; DomSnapshot
Support/FailureTriage.cs         Markdown diagnosis of a failed scenario
Support/ScenarioDrafter.cs       requirement -> .feature using existing steps (Explicit NUnit test)
Support/Hooks.cs                 browser lifecycle, heal log, screenshot + trace + triage on failure
Support/ScenarioState.cs         per-scenario state and table helpers
Pages/PharmacyPage.cs            inventory, add-drug form, dispense form, alerts, log
Steps/                           PharmacySteps, AiSteps
Features/                        inventory, dispense, restock, alerts, ai-assisted
```
