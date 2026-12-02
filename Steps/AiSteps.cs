using PharmacyTests.Support;
using Reqnroll;

namespace PharmacyTests.Steps;

/// <summary>Steps that exercise the AI-assisted parts of the framework through selectors that are broken on purpose.</summary>
[Binding]
public sealed class AiSteps
{
    private readonly ScenarioState _state;

    public AiSteps(ScenarioState state)
    {
        _state = state;
    }

    [When("I search the inventory for {string} through the legacy locator")]
    public Task WhenISearchTheInventoryThroughTheLegacyLocator(string text) => _state.RequireApp().SearchWithLegacyLocatorAsync(text);

    [When("I type the drug name {string} through the legacy locator")]
    public Task WhenITypeTheDrugNameThroughTheLegacyLocator(string name) => _state.RequireApp().TypeDrugNameWithLegacyLocatorAsync(name);

    [When("I submit the add-drug form through the legacy locator")]
    public Task WhenISubmitTheAddDrugFormThroughTheLegacyLocator() => _state.RequireApp().SubmitAddFormWithLegacyLocatorAsync();

    [Then("{int} locator(s) was/were healed in this scenario")]
    public void ThenLocatorsWereHealedInThisScenario(int expected)
    {
        var events = SelfHealingLocators.ScenarioEvents;
        Assert.That(events, Has.Count.EqualTo(expected), "Healed locators: " + string.Join("; ", events.Select(e => e.Describe())));
    }

    [Then("at most {int} locator(s) was/were healed in this scenario")]
    public void ThenAtMostLocatorsWereHealedInThisScenario(int max)
    {
        var events = SelfHealingLocators.ScenarioEvents;
        Assert.That(events.Count, Is.LessThanOrEqualTo(max), "Healed locators: " + string.Join("; ", events.Select(e => e.Describe())));
    }

    [Then("the heal cache holds a replacement for {string}")]
    public void ThenTheHealCacheHoldsAReplacementFor(string original) =>
        Assert.That(SelfHealingLocators.IsHealed(original), Is.True, "Cached replacement for " + original);

    [Then("the healed locator for {string} was decided by Claude or the heuristic")]
    public void ThenTheHealedLocatorWasDecidedByClaudeOrTheHeuristic(string intent)
    {
        var e = SelfHealingLocators.ScenarioEvents.FirstOrDefault(x => x.Intent == intent)
                ?? throw new AssertionException("No heal recorded for intent: " + intent);
        Assert.That(e.Source, Is.EqualTo(AiAssistant.IsOnline ? "claude" : "heuristic"), e.Describe());
        Assert.That(e.Healed, Is.Not.EqualTo(e.Original), "Healed locator differs from the original");
    }
}
