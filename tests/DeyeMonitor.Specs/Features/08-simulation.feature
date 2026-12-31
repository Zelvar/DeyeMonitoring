@slice-08
Feature: Try the app without an inverter
  Started with --simulate, the app reads a simulated inverter on this computer
  instead of the real one. A whole day passes in two minutes.

  Scenario: The simulated inverter is read like a real one
    Given the simulated inverter is running
    When the app reads the simulated inverter
    Then the app is connected to an inverter rated 30000 W
    And the app has a reading

  Scenario: A simulated day shows everything the dashboard can show
    When a whole simulated day passes
    Then solar power is 0 W at night and more than 15000 W at its peak
    And the battery both charges and discharges
    And the grid both imports and exports
    And the battery level stays between 0 and 100 percent

  Scenario: The simulated powers add up
    When a whole simulated day passes
    Then solar, battery and grid power together always equal the load
