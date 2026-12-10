@restock
Feature: Receiving stock and reorder suggestions
  As a pharmacist
  I want to book in deliveries and see what to reorder
  So that shelves stay stocked without over-ordering

  Background:
    Given I open the pharmacy app

  Scenario: Receiving stock takes a drug off the low-stock list and is logged
    When I receive stock:
      | drug     | Ibuprofen |
      | quantity | 50        |
      | supplier | MedSupply |
    Then the restock message is "Received 50 x Ibuprofen. 58 in stock."
    And the restock log has 1 entry
    And the latest restock entry mentions "MedSupply"
    And the stock of "Ibuprofen" is 58
    When I open the alerts tab
    Then the low stock list is:
      | Insulin Glargine |
      | Azithromycin     |
    And the alert badge shows 4

  Scenario: Receiving stock with a new expiry clears the expiring flag
    When I receive stock:
      | drug     | Cetirizine |
      | quantity | 10         |
      | expiry   | 2028-01-31 |
    Then the restock message is "Received 10 x Cetirizine. 130 in stock. Expiry updated to 2028-01-31."
    When I open the alerts tab
    Then the expiring list is:
      | Insulin Glargine |

  Scenario: Receiving zero quantity is refused
    When I receive stock:
      | drug     | Paracetamol |
      | quantity | 0           |
    Then the restock message is "Quantity received must be at least 1."
    And the stock of "Paracetamol" is 240

  Scenario: Reorder suggestions cover every low-stock drug
    Then the reorder suggestions are:
      | Ibuprofen        | 82 |
      | Insulin Glargine | 25 |
      | Azithromycin     | 60 |
