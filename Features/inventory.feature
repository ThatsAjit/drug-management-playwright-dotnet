@inventory
Feature: Inventory
  As a pharmacist
  I want to see, search and extend the drug inventory
  So that I know what is on the shelf

  Background:
    Given I open the pharmacy app

  Scenario: The inventory lists the seeded drugs
    Then 10 drugs are listed
    And the inventory counts 10 drugs
    And the stock of "Paracetamol" is 240

  Scenario: Searching by name filters the table
    When I search the inventory for "amox"
    Then the listed drugs are:
      | Amoxicillin |

  Scenario: Filtering by dosage form shows only that form
    When I filter the inventory by form "Capsule"
    Then the listed drugs are:
      | Amoxicillin |
      | Omeprazole  |

  Scenario: The prescription-only filter hides over-the-counter drugs
    When I show prescription-only drugs
    Then the listed drugs are:
      | Amoxicillin      |
      | Metformin        |
      | Insulin Glargine |
      | Azithromycin     |

  Scenario: Low stock and expiring drugs are flagged in the table
    Then "Ibuprofen" is flagged "Low stock"
    And "Cetirizine" is flagged "Expiring"
    And "Amoxicillin" is flagged "Rx"

  Scenario: Adding a drug with valid details puts it in the inventory
    When I add a drug with:
      | name     | Atorvastatin |
      | strength | 20 mg        |
      | form     | Tablet       |
      | stock    | 90           |
      | reorder  | 20           |
      | expiry   | 2028-09-30   |
      | price    | 6.5          |
      | rx       | true         |
    Then the add-drug message is "Atorvastatin added to inventory."
    And the inventory counts 11 drugs
    And the stock of "Atorvastatin" is 90
    And "Atorvastatin" is flagged "Rx"

  Scenario: Adding a drug without a name or expiry is rejected
    When I add a drug with:
      | stock | 5 |
    Then the add-drug message contains:
      | Name is required.        |
      | Expiry date is required. |
    And the inventory counts 10 drugs

  Scenario: A duplicate drug and strength is rejected
    When I add a drug with:
      | name     | Paracetamol |
      | strength | 500 mg      |
      | expiry   | 2028-01-01  |
    Then the add-drug message is "That drug and strength already exists."
