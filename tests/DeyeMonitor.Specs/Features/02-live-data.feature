@slice-02
Feature: Show inverter values in real units
  Raw registers become watts, volts and kilowatt-hours for the high-voltage
  three-phase family (SUN-30K-SG02HP3). Register map: docs/deye-modbus.md

  Scenario: Identify the inverter
    Given an inverter of type 0x0601 with serial number "2412345678" and rated power 30000 W
    When I identify the inverter
    Then its serial number is "2412345678"
    And its rated power is 30000 W

  Scenario Outline: Refuse an inverter that uses a different register map
    Given an inverter of type <type> with serial number "2412345678" and rated power 12000 W
    When I identify the inverter
    Then it is refused as unsupported

    Examples:
      | type   | family                   |
      | 0x0300 | single-phase hybrid      |
      | 0x0500 | low-voltage three-phase  |

  Scenario Outline: Convert a register to a real value
    Given an inverter with registers
      | register   | raw   |
      | <register> | <raw> |
    When I read the live data
    Then <reading> is <value>

    Examples:
      | register | raw   | reading            | value |
      | 672      | 812   | Pv1PowerW          | 8120  |
      | 673      | 405   | Pv2PowerW          | 4050  |
      | 674      | 33    | Pv3PowerW          | 330   |
      | 588      | 64    | BatterySocPercent  | 64    |
      | 587      | 5123  | BatteryVoltageV    | 512.3 |
      | 586      | 1253  | BatteryTemperatureC | 25.3 |
      | 586      | 950   | BatteryTemperatureC | -5.0 |
      | 590      | 500   | BatteryPowerW      | 5000  |
      | 590      | 65036 | BatteryPowerW      | -5000 |
      | 609      | 4998  | GridFrequencyHz    | 49.98 |

  Scenario: Total solar power is the sum of all three inputs
    Given an inverter with registers
      | register | raw |
      | 672      | 812 |
      | 673      | 405 |
      | 674      | 33  |
    When I read the live data
    Then SolarPowerW is 12500

  Scenario Outline: Powers stored in two separate registers
    Given an inverter with registers
      | register | raw    |
      | <low>    | <raw1> |
      | <high>   | <raw2> |
    When I read the live data
    Then <reading> is <value>

    Examples:
      | reading    | low | high | raw1  | raw2  | value |
      | GridPowerW | 625 | 690  | 1200  | 0     | 1200  |
      | GridPowerW | 625 | 690  | 65036 | 65535 | -500  |
      | GridPowerW | 625 | 690  | 40000 | 0     | 40000 |
      | LoadPowerW | 653 | 659  | 3400  | 0     | 3400  |

  Scenario: A change of grid direction never shows up as a spike
    The two halves of grid power must come from the same request.
    Given an inverter
    And grid power flips between -10 W and 10 W after every request
    When I read the live data 10 times
    Then every grid power reading is -10 W or 10 W

  Scenario Outline: Energy counters follow the scale of the inverter firmware
    Given an inverter with registers
      | register | raw |
      | 514      | 12  |
      | 515      | 9   |
      | 520      | 4   |
      | 521      | 31  |
      | 526      | 25  |
      | 529      | 57  |
    And the energy scale is <scale>
    When I read the live data
    Then BatteryChargeTodayKwh is <charge>
    And BatteryDischargeTodayKwh is <discharge>
    And GridImportTodayKwh is <import>
    And GridExportTodayKwh is <export>
    And LoadTodayKwh is <load>
    And SolarTodayKwh is <solar>

    Examples:
      | scale | charge | discharge | import | export | load | solar |
      | 1     | 12     | 9         | 4      | 31     | 25   | 57    |
      | 0.1   | 1.2    | 0.9       | 0.4    | 3.1    | 2.5  | 5.7   |

  Scenario Outline: Run state
    Given an inverter with registers
      | register | raw   |
      | 500      | <raw> |
    When I read the live data
    Then the run state is <state>

    Examples:
      | raw | state    |
      | 0   | Standby  |
      | 1   | SelfTest |
      | 2   | Normal   |
      | 3   | Alarm    |
      | 4   | Fault    |
