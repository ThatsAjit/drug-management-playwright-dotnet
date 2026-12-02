using PharmacyTests.Pages;
using PharmacyTests.Support;
using Reqnroll;

namespace PharmacyTests.Steps;

[Binding]
public sealed class PharmacySteps
{
    private readonly ScenarioState _state;

    public PharmacySteps(ScenarioState state)
    {
        _state = state;
    }

    private PharmacyPage App => _state.RequireApp();

    [Given("I open the pharmacy app")]
    public async Task GivenIOpenThePharmacyApp() => _state.App = await new PharmacyPage(_state.Page).OpenAsync();

    [When("I search the inventory for {string}")]
    public Task WhenISearchTheInventoryFor(string text) => App.SearchAsync(text);

    [When("I filter the inventory by form {string}")]
    public Task WhenIFilterTheInventoryByForm(string form) => App.FilterFormAsync(form);

    [When("I show prescription-only drugs")]
    public Task WhenIShowPrescriptionOnlyDrugs() => App.FilterPrescriptionOnlyAsync(true);

    [When("I add a drug with:")]
    public async Task WhenIAddADrugWith(DataTable table)
    {
        await App.FillAddFormAsync(ScenarioState.KeyValues(table));
        await App.SubmitAddFormAsync();
    }

    [When("I fill the add-drug form with:")]
    public Task WhenIFillTheAddDrugFormWith(DataTable table) => App.FillAddFormAsync(ScenarioState.KeyValues(table));

    [When("I dispense:")]
    public async Task WhenIDispense(DataTable table)
    {
        await App.OpenDispenseTabAsync();
        await App.FillDispenseFormAsync(ScenarioState.KeyValues(table));
        await App.SubmitDispenseAsync();
    }

    [When("I open the alerts tab")]
    public Task WhenIOpenTheAlertsTab() => App.OpenAlertsTabAsync();

    [When("I open the dispense log")]
    public Task WhenIOpenTheDispenseLog() => App.OpenLogTabAsync();

    [When("I go back to the inventory")]
    public Task WhenIGoBackToTheInventory() => App.OpenInventoryTabAsync();

    [Then("{int} drug(s) is/are listed")]
    public async Task ThenDrugsAreListed(int expected) =>
        Assert.That(await App.DrugRowCountAsync(), Is.EqualTo(expected), "Rows: " + string.Join(", ", await App.DrugNamesAsync()));

    [Then("the listed drugs are:")]
    public async Task ThenTheListedDrugsAre(DataTable table) =>
        Assert.That(await App.DrugNamesAsync(), Is.EqualTo(ScenarioState.Column(table)));

    [Then("the inventory counts {int} drugs")]
    public async Task ThenTheInventoryCountsDrugs(int expected) => Assert.That(await App.StatDrugsAsync(), Is.EqualTo(expected));

    [Then("the stock of {string} is {int}")]
    public async Task ThenTheStockOfIs(string drug, int expected)
    {
        await App.OpenInventoryTabAsync();
        Assert.That(await App.StockOfAsync(drug), Is.EqualTo(expected.ToString()));
    }

    [Then("{string} is flagged {string}")]
    public async Task ThenIsFlagged(string drug, string flag)
    {
        await App.OpenInventoryTabAsync();
        var flags = await App.FlagsOfAsync(drug);
        Assert.That(flags, Does.Contain(flag), drug + " flags: " + string.Join(", ", flags));
    }

    [Then("the add-drug message is {string}")]
    public async Task ThenTheAddDrugMessageIs(string expected) => Assert.That(await App.AddMessageAsync(), Is.EqualTo(expected));

    [Then("the add-drug message contains:")]
    public async Task ThenTheAddDrugMessageContains(DataTable table)
    {
        var message = await App.AddMessageAsync();
        foreach (var part in ScenarioState.Column(table))
        {
            Assert.That(message, Does.Contain(part));
        }
    }

    [Then("the dispense message is {string}")]
    public async Task ThenTheDispenseMessageIs(string expected) => Assert.That(await App.DispenseMessageAsync(), Is.EqualTo(expected));

    [Then("the dispense message contains {string}")]
    public async Task ThenTheDispenseMessageContains(string part) => Assert.That(await App.DispenseMessageAsync(), Does.Contain(part));

    [Then("the low stock list is:")]
    public async Task ThenTheLowStockListIs(DataTable table) => Assert.That(await App.LowStockNamesAsync(), Is.EqualTo(ScenarioState.Column(table)));

    [Then("the expiring list is:")]
    public async Task ThenTheExpiringListIs(DataTable table) => Assert.That(await App.ExpiringNamesAsync(), Is.EqualTo(ScenarioState.Column(table)));

    [Then("the alert badge shows {int}")]
    public async Task ThenTheAlertBadgeShows(int expected) => Assert.That(await App.AlertCountAsync(), Is.EqualTo(expected));

    [Then("the dispense log has {int} entry/entries")]
    public async Task ThenTheDispenseLogHasEntries(int expected) => Assert.That(await App.LogRowCountAsync(), Is.EqualTo(expected));

    [Then("the latest log entry mentions {string}")]
    public async Task ThenTheLatestLogEntryMentions(string text) => Assert.That(await App.FirstLogRowAsync(), Does.Contain(text));
}
