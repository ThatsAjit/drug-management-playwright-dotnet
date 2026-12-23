using NUnit.Framework;
using PharmacyTests.Pages;
using PharmacyTests.Support;
using Reqnroll;

namespace PharmacyTests.Steps;

/// <summary>Inventory totals, the dispense stock hint, the empty-log notice and resetting the demo data.</summary>
[Binding]
public sealed class DashboardSteps
{
    private readonly ScenarioState _state;

    public DashboardSteps(ScenarioState state)
    {
        _state = state;
    }

    private Dashboard Dash => new(_state.Page);

    [When("I pick {string} on the dispense form")]
    public Task WhenIPickOnTheDispenseForm(string drug) => Dash.PickForDispenseAsync(drug);

    [When("I reset the demo data")]
    public Task WhenIResetTheDemoData() => Dash.ResetDemoDataAsync();

    [Then("the inventory summary shows {int} drugs, {int} units and a stock value of {string}")]
    public async Task ThenTheInventorySummaryShows(int drugs, int units, string value)
    {
        var d = Dash;
        await d.OpenSummaryAsync();
        Assert.That(new[] { await d.DrugsAsync(), await d.UnitsAsync(), await d.StockValueAsync() },
            Is.EqualTo(new[] { drugs.ToString(), units.ToString(), value }), "Summary drugs, units, value");
    }

    [Then("the stock hint reads {string}")]
    public async Task ThenTheStockHintReads(string hint) => Assert.That(await Dash.StockHintAsync(), Is.EqualTo(hint), "Stock hint");

    [Then("the log notice reads {string}")]
    public async Task ThenTheLogNoticeReads(string notice) => Assert.That(await Dash.LogNoticeAsync(), Is.EqualTo(notice), "Log notice");
}
