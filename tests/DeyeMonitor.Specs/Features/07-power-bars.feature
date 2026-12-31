@slice-07
Feature: See at a glance how hard the inverter works
  Each power has a bar from 0 to the rated power of the inverter.
  The text next to it already says the direction, so the bar shows only the size.

  Scenario: Bars fill up to the rated power
    Given a reading with solar power 15000 W and load power 3000 W
    When the bars are shown for an inverter rated 30000 W
    Then the solar bar is 50 percent full
    And the load bar is 10 percent full
    And the bars end at "30 kW"

  Scenario Outline: Battery bar is the same in both directions
    Given a reading with battery power <power> W at 64 percent
    When the bars are shown for an inverter rated 30000 W
    Then the battery bar is 25 percent full

    Examples:
      | power |
      | 7500  |
      | -7500 |

  Scenario Outline: Grid bar is the same in both directions
    Given a reading with grid power <power> W
    When the bars are shown for an inverter rated 30000 W
    Then the grid bar is <percent> percent full

    Examples:
      | power  | percent |
      | 7500   | 25      |
      | -7500  | 25      |
      | -36000 | 100     |

  Scenario: Nothing has been read yet
    Given no reading
    When the bars are shown for an unknown inverter
    Then the solar bar is 0 percent full
    And the battery bar is 0 percent full
    And the grid bar is 0 percent full
    And the load bar is 0 percent full
    And the bars end at "-"

  Scenario: The inverter does not report its rated power
    Given a reading with solar power 15000 W and load power 3000 W
    When the bars are shown for an inverter rated 0 W
    Then the solar bar is 0 percent full
    And the bars end at "-"
