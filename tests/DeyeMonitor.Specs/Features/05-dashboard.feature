@slice-05
Feature: Understand the energy flow at a glance
  Plain words instead of plus and minus signs, and no old values
  that look like live ones.
  Numbers are written the Czech way, with a decimal comma.

  Scenario Outline: Battery text
    Given a reading with battery power <power> W at 64 percent
    When the dashboard is shown as Connected
    Then the battery text is "<text>"

    Examples:
      | power | text                       |
      | -5000 | Charging 5,00 kW, 64 %     |
      | 3210  | Discharging 3,21 kW, 64 %  |
      | 40    | Idle, 64 %                 |
      | -40   | Idle, 64 %                 |

  Scenario Outline: Grid text
    Given a reading with grid power <power> W
    When the dashboard is shown as Connected
    Then the grid text is "<text>"

    Examples:
      | power | text              |
      | 1200  | Importing 1,20 kW |
      | -8450 | Exporting 8,45 kW |
      | 40    | Idle              |
      | -40   | Idle              |

  Scenario: Solar and load text
    Given a reading with solar power 12500 W and load power 3400 W
    When the dashboard is shown as Connected
    Then the solar text is "12,50 kW"
    And the load text is "3,40 kW"
    And the values are not marked as stale

  Scenario: Values from before a lost connection are marked as stale
    Given a reading with grid power 1200 W
    When the dashboard is shown as Disconnected with error "Cannot connect to 192.168.1.50:502"
    Then the grid text is "Importing 1,20 kW"
    And the values are marked as stale
    And the status text is "Cannot connect to 192.168.1.50:502"

  Scenario: Nothing has been read yet
    Given no reading
    When the dashboard is shown as Connecting
    Then the solar text is "-"
    And the battery text is "-"
    And the grid text is "-"
    And the load text is "-"
    And the status text is "Connecting"
