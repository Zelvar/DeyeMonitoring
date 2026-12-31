@slice-03
Feature: Keep monitoring on an unreliable network
  The app runs for days. Losing the inverter for a while is normal:
  the app reports it, keeps the last values and recovers by itself.

  Background:
    Given a supported inverter with battery at 64 percent

  Scenario: First successful poll
    When the monitor polls
    Then the monitor is Connected
    And the monitor shows battery at 64 percent

  Scenario: Inverter not reachable at start
    Given the inverter goes offline
    When the monitor polls
    Then the monitor is Disconnected
    And the monitor reports an error containing "Cannot connect"
    And the monitor has no reading

  Scenario: Connection lost keeps the last known values
    Given the monitor polls
    When the inverter goes offline
    And the monitor polls
    Then the monitor is Disconnected
    And the monitor shows battery at 64 percent

  Scenario: Recover without a restart
    Given the monitor polls
    And the inverter goes offline
    And the monitor polls
    When the inverter comes back with battery at 70 percent
    And the monitor polls
    Then the monitor is Connected
    And the monitor shows battery at 70 percent
    And the monitor reports no error

  Scenario: A different inverter family is reported, not displayed
    Given an inverter of type 0x0500 with serial number "2412345678" and rated power 12000 W
    When the monitor polls
    Then the monitor is Disconnected
    And the monitor reports an error containing "not supported"
    And the monitor has no reading

  Scenario: Poll repeatedly until stopped
    Given the poll interval is 1 second
    When monitoring runs until 2 polls have completed
    Then monitoring stops cleanly

  Scenario: Monitoring never writes to the inverter
    When the monitor polls
    And the monitor polls
    Then the inverter has only received read requests
