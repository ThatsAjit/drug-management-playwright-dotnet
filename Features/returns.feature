@returns
Feature: Returns and searching the dispense log
  As a pharmacist
  I want to take back a dispensed item and find past dispenses
  So that the stock stays right and I can answer what was handed out to whom

  Background:
    Given I open the pharmacy app

  Scenario: A new log entry is marked Dispensed and can be returned
    When I dispense:
      | drug     | Paracetamol |
      | quantity | 5           |
      | patient  | Asha Rao    |
    And I open the dispense log
    Then the log entry for "Asha Rao" has the status "Dispensed"
    And the log entry for "Asha Rao" can be returned
    And the log summary reads "1 dispensed (5 units), 0 returned (0 units)"

  Scenario: Returning a dispense puts the units back in stock
    When I dispense:
      | drug     | Paracetamol |
      | quantity | 5           |
      | patient  | Asha Rao    |
    Then the stock of "Paracetamol" is 235
    When I return the log entry for "Asha Rao"
    Then the log message is "Returned 5 x Paracetamol from Asha Rao. 240 in stock."
    And the stock of "Paracetamol" is 240

  Scenario: A returned entry is marked Returned and cannot be returned again
    When I dispense:
      | drug     | Paracetamol |
      | quantity | 5           |
      | patient  | Asha Rao    |
    And I return the log entry for "Asha Rao"
    Then the log entry for "Asha Rao" has the status "Returned"
    And the log entry for "Asha Rao" cannot be returned
    And the dispense log has 1 entry
    And the log summary reads "0 dispensed (0 units), 1 returned (5 units)"

  Scenario: Returning restores the inventory totals
    When I dispense:
      | drug     | Paracetamol |
      | quantity | 40          |
      | patient  | Asha Rao    |
    Then the inventory summary shows 10 drugs, 821 units and a stock value of "10150.80"
    When I return the log entry for "Asha Rao"
    Then the inventory summary shows 10 drugs, 861 units and a stock value of "10210.80"

  Scenario: Returning a drug takes it back off the low stock list
    When I dispense:
      | drug         | Amoxicillin |
      | quantity     | 25          |
      | patient      | Ravi Menon  |
      | prescription | RX-1001     |
    And I open the alerts tab
    Then the low stock list is:
      | Amoxicillin      |
      | Ibuprofen        |
      | Insulin Glargine |
      | Azithromycin     |
    And the alert badge shows 6
    When I return the log entry for "Ravi Menon"
    And I open the alerts tab
    Then the low stock list is:
      | Ibuprofen        |
      | Insulin Glargine |
      | Azithromycin     |
    And the alert badge shows 5

  Scenario: Only the chosen entry is returned
    When I dispense:
      | drug     | Paracetamol |
      | quantity | 5           |
      | patient  | Asha Rao    |
    And I dispense:
      | drug     | Cough Syrup DX |
      | quantity | 2              |
      | patient  | Ravi Menon     |
    And I return the log entry for "Asha Rao"
    Then the log entry for "Asha Rao" has the status "Returned"
    And the log entry for "Ravi Menon" has the status "Dispensed"
    And the log summary reads "1 dispensed (2 units), 1 returned (5 units)"
    And the stock of "Cough Syrup DX" is 33

  Scenario: Searching the log by patient shows only that patient's entries
    When I dispense:
      | drug     | Paracetamol |
      | quantity | 5           |
      | patient  | Asha Rao    |
    And I dispense:
      | drug     | Cough Syrup DX |
      | quantity | 2              |
      | patient  | Ravi Menon     |
    And I search the dispense log for "asha"
    Then the dispense log has 1 entry
    And the latest log entry mentions "Paracetamol"

  Scenario: Searching the log by drug name finds who received it
    When I dispense:
      | drug     | Paracetamol |
      | quantity | 5           |
      | patient  | Asha Rao    |
    And I dispense:
      | drug     | Cough Syrup DX |
      | quantity | 2              |
      | patient  | Ravi Menon     |
    And I search the dispense log for "cough"
    Then the dispense log has 1 entry
    And the latest log entry mentions "Ravi Menon"

  Scenario: A log search with no match says so and keeps the totals
    When I dispense:
      | drug     | Paracetamol |
      | quantity | 5           |
      | patient  | Asha Rao    |
    And I search the dispense log for "zzz"
    Then the dispense log has 0 entries
    And the log search notice reads "No entries match."
    And the log summary reads "1 dispensed (5 units), 0 returned (0 units)"
