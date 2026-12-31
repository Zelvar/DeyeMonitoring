@slice-01
Feature: Read registers over Modbus TCP
  The app reads the inverter over the local network, straight from its
  logger or RS485 gateway. Bad links must fail clearly, never return wrong data.

  Scenario: Read a block of registers
    Given an inverter with registers
      | register | raw   |
      | 586      | 1253  |
      | 587      | 5120  |
      | 588      | 64    |
      | 589      | 65535 |
    When I read 4 registers from 586
    Then I get the raw values "1253, 5120, 64, 65535"

  Scenario: Consecutive reads share one connection
    Loggers and gateways accept only a few connections at a time.
    Given an inverter
    When I read 1 registers from 588
    And I read 1 registers from 588
    Then the inverter has seen 1 connection

  Scenario: An answer that arrives in small pieces is still read correctly
    Given an inverter with registers
      | register | raw  |
      | 587      | 5120 |
    And the inverter sends its answers one byte at a time
    When I read 1 registers from 587
    Then I get the raw values "5120"

  Scenario: The inverter rejects the request
    Given an inverter
    And the inverter rejects requests with Modbus exception 2
    When I read 1 registers from 588
    Then the read fails with "exception 2"

  Scenario: The inverter accepts the connection but stays silent
    Given an inverter
    And the inverter stops answering
    When I read 1 registers from 588
    Then the read fails with "did not respond"

  Scenario: Nothing is listening at the address
    Given an inverter
    And the inverter goes offline
    When I read 1 registers from 588
    Then the read fails with "Cannot connect"

  Scenario: A late answer is never mistaken for the next one
    Given an inverter with registers
      | register | raw |
      | 588      | 64  |
      | 600      | 231 |
    And the inverter answers the next request too late
    When I read 1 registers from 588
    And I read 1 registers from 600
    Then I get the raw values "231"
