@dispense
Feature: Dispensing
  As a pharmacist
  I want to dispense drugs against stock and prescriptions
  So that stock stays accurate and controlled drugs are tracked

  Background:
    Given I open the pharmacy app

  Scenario: Dispensing an over-the-counter drug reduces its stock and is logged
    When I dispense:
      | drug     | Paracetamol |
      | quantity | 10          |
      | patient  | Asha Verma  |
    Then the dispense message is "Dispensed 10 x Paracetamol to Asha Verma. 230 left."
    And the stock of "Paracetamol" is 230
    When I open the dispense log
    Then the dispense log has 1 entry
    And the latest log entry mentions "Paracetamol"

  Scenario: A prescription drug cannot be dispensed without a prescription number
    When I dispense:
      | drug     | Amoxicillin |
      | quantity | 2           |
      | patient  | Ravi Kumar  |
    Then the dispense message is "Prescription number is required for Amoxicillin."
    And the stock of "Amoxicillin" is 60

  Scenario: A prescription drug is dispensed with a prescription number
    When I dispense:
      | drug         | Amoxicillin |
      | quantity     | 2           |
      | patient      | Ravi Kumar  |
      | prescription | RX-2026-001 |
    Then the dispense message contains "2 x Amoxicillin"
    And the stock of "Amoxicillin" is 58

  Scenario: Dispensing more than the available stock is refused
    When I dispense:
      | drug     | Ibuprofen |
      | quantity | 9         |
      | patient  | Neha Rao  |
    Then the dispense message is "Insufficient stock: only 8 Ibuprofen available."
    And the stock of "Ibuprofen" is 8

  Scenario: Dispensing without a patient name is refused
    When I dispense:
      | drug     | Paracetamol |
      | quantity | 1           |
    Then the dispense message is "Patient name is required."
