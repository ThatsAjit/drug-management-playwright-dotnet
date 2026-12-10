using PharmacyTests.Support;
using Reqnroll;

namespace PharmacyTests.Steps;

[Binding]
public sealed class RestockSteps
{
    private readonly ScenarioState _state;

    public RestockSteps(ScenarioState state)
    {
        _state = state;
    }

    [When("I receive stock:")]
    public async Task WhenIReceiveStock(DataTable table)
    {
        var app = _state.RequireApp();
        await app.OpenRestockTabAsync();
        await app.FillRestockFormAsync(ScenarioState.KeyValues(table));
        await app.SubmitRestockAsync();
    }

    [Then("the restock message is {string}")]
    public async Task ThenTheRestockMessageIs(string expected) => Assert.That(await _state.RequireApp().RestockMessageAsync(), Is.EqualTo(expected));

    [Then("the restock log has {int} entry/entries")]
    public async Task ThenTheRestockLogHasEntries(int expected) => Assert.That(await _state.RequireApp().RestockLogCountAsync(), Is.EqualTo(expected));

    [Then("the latest restock entry mentions {string}")]
    public async Task ThenTheLatestRestockEntryMentions(string text) => Assert.That(await _state.RequireApp().FirstRestockRowAsync(), Does.Contain(text));

    [Then("the reorder suggestions are:")]
    public async Task ThenTheReorderSuggestionsAre(DataTable table)
    {
        await _state.RequireApp().OpenAlertsTabAsync();
        Assert.That(await _state.RequireApp().ReorderSuggestionsAsync(), Is.EqualTo(ScenarioState.KeyValues(table)));
    }
}
