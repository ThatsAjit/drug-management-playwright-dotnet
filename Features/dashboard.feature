@dashboard
Feature: Inventory totals, hints and housekeeping
  As a pharmacist
  I want the inventory totals, form hints and demo controls to reflect the stock
  So that I can trust what the dashboard tells me

  Background:
    Given I open the pharmacy app

  Scenario: The inventory summary totals the seeded stock
    Then the inventory summary shows 10 drugs, 861 units and a stock value of "10210.80"

  Scenario: Dispensing lowers the units and the stock value
    When I dispense:
      | drug     | Paracetamol |
      | quantity | 40          |
      | patient  | Asha Rao    |
    Then the inventory summary shows 10 drugs, 821 units and a stock value of "10150.80"

  Scenario: Adding a drug raises every total
    When I add a drug with:
      | name     | Loratadine |
      | strength | 10 mg      |
      | stock    | 100        |
      | reorder  | 20         |
      | expiry   | 2028-08-31 |
      | price    | 2.5        |
    Then the inventory summary shows 11 drugs, 961 units and a stock value of "10460.80"

  Scenario: The dispense form hints the stock and whether a prescription is needed
    When I pick "Amoxicillin" on the dispense form
    Then the stock hint reads "Amoxicillin: 60 in stock, prescription required"
    When I pick "Paracetamol" on the dispense form
    Then the stock hint reads "Paracetamol: 240 in stock"

  Scenario: A fresh log says nothing has been dispensed
    When I open the dispense log
    Then the dispense log has 0 entries
    And the log notice reads "No dispenses yet."

  Scenario: Resetting the demo data restores the seeded stock
    When I dispense:
      | drug     | Paracetamol |
      | quantity | 40          |
      | patient  | Asha Rao    |
    And I reset the demo data
    Then the add-drug message is "Demo data reset."
    And the stock of "Paracetamol" is 240
    And the inventory summary shows 10 drugs, 861 units and a stock value of "10210.80"

  Scenario: A past expiry and a negative price are both rejected
    When I add a drug with:
      | name   | Old Stock  |
      | expiry | 2020-01-01 |
      | price  | -1         |
    Then the add-drug message contains:
      | Expiry must be in the future. |
      | Price must be 0 or more.      |
    And the inventory counts 10 drugs
