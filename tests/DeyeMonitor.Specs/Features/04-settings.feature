@slice-04
Feature: Remember connection settings
  Settings live in one readable JSON file. No database.

  Scenario: First start uses defaults
    Given no settings file
    When I load the settings
    Then the host is ""
    And the port is 502

  Scenario: Settings survive a restart
    Given no settings file
    When I save host "192.168.1.50" with port 8899 and energy scale 0.1
    And I load the settings
    Then the host is "192.168.1.50"
    And the port is 8899
    And the loaded energy scale is 0.1

  Scenario: A damaged file does not stop the app
    Given a settings file containing "{ not json"
    When I load the settings
    Then the port is 502
    And the damaged file is kept as a backup

  Scenario: Valid settings are accepted
    Given valid settings
    When I validate the settings
    Then there are no invalid settings

  Scenario Outline: Invalid settings are named
    Given valid settings
    And <setting> is set to "<value>"
    When I validate the settings
    Then the only invalid setting is <setting>

    Examples:
      | setting        | value |
      | Host           |       |
      | Port           | 0     |
      | Port           | 65536 |
      | UnitId         | 0     |
      | UnitId         | 248   |
      | PollSeconds    | 0     |
      | TimeoutSeconds | 0     |
      | EnergyScale    | 0     |
