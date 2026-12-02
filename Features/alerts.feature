@alerts
Feature: Stock and expiry alerts
  As a pharmacist
  I want low-stock and expiring drugs called out
  So that I reorder and rotate stock in time

  Background:
    Given I open the pharmacy app

  Scenario: Low stock and expiring drugs are listed with a badge count
    When I open the alerts tab
    Then the low stock list is:
      | Ibuprofen        |
      | Insulin Glargine |
      | Azithromycin     |
    And the expiring list is:
      | Cetirizine       |
      | Insulin Glargine |
    And the alert badge shows 5

  Scenario: Dispensing a drug below its reorder level adds it to the low stock list
    When I dispense:
      | drug     | Omeprazole   |
      | quantity | 50           |
      | patient  | Sunita Patel |
    And I open the alerts tab
    Then the low stock list is:
      | Ibuprofen        |
      | Insulin Glargine |
      | Azithromycin     |
      | Omeprazole       |
    And the alert badge shows 6
