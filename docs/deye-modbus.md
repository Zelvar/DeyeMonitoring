# Deye SUN-30K-SG02HP3-EU-AM3 over Modbus

No official document for this exact model was available. This map combines public sources for the
Deye high-voltage three-phase family (HP3). **Confirm it with `tools/probe.cs` on your inverter before relying on it.**

## Connecting

The app needs a **Modbus TCP** endpoint. One of:

| Hardware | Port | Notes |
|---|---|---|
| Deye Wi-Fi/LAN logger with recent firmware | 502 | Modbus TCP may have to be enabled in the logger's web page. One user got it through a firmware update from Deye support |
| LAN logger (LSE-3) | 8899 | Reported to speak plain Modbus TCP on this port |
| RS485-to-Ethernet gateway | usually 502 | Gateway must convert Modbus TCP to RTU, not just pass bytes through. Serial side 9600 8N1 |
| Wi-Fi stick speaking Solarman V5 | 8899 | **Not supported by this version**: Modbus wrapped in another protocol |

Unit ID is usually 1. Use one client at a time where possible, e.g. pause Home Assistant while testing.

## Protocol facts

- Function 3, holding registers, big-endian words, at most 125 registers per request.
- 32-bit values: the **low** word comes first. For powers the high word sits far away (625 and 690).
- Both halves must come from the same request. Otherwise a change of direction between two requests turns -10 W into about 65 kW.
- Request blocks that respect this: 0-22 once per connection; 500-558, 586-609 and 625-694 on every poll.

## Identity

| Register | Meaning | Decode |
|---|---|---|
| 0 | Device type | 0x0006, 0x0007, 0x0008, 0x0600, 0x0601 = high-voltage three-phase; expected here: 0x0601 (20-50 kW). Refuse anything else |
| 3-7 | Serial number | ASCII, two characters per register, high byte first |
| 10-18 | Firmware versions | shown raw by the probe |
| 20, 21 | Rated power | 32-bit, low word first, x 0.1 W |

## Live values

S = signed 16-bit, U = unsigned 16-bit, S32 = signed 32-bit as low, high.

| Register | Meaning | Type | Scale |
|---|---|---|---|
| 500 | Run state: 0 standby, 1 self-test, 2 normal, 3 alarm, 4 fault | U | |
| 586 | Battery temperature | U | (raw - 1000) x 0.1 C |
| 587 | Battery voltage | U | 0.1 V |
| 588 | Battery state of charge | U | 1 % |
| 590 | Battery power, plus = discharging | S | **10 W** |
| 609 | Grid frequency | U | 0.01 Hz |
| 625, 690 | Grid power, plus = importing | S32 | 1 W |
| 653, 659 | Load power | S32 | 1 W |
| 672, 673, 674 | Solar input 1, 2, 3 | U | **10 W** |

## Energy today

| Register | Meaning |
|---|---|
| 514 / 515 | Battery charge / discharge |
| 520 / 521 | Grid import / export |
| 526 | Load |
| 529 | Solar |

**The scale depends on firmware.** Older firmware counts 0.1 kWh, newer counts whole kWh. An owner of this
exact model (control firmware 1134) confirmed whole kWh for today's solar, so the default `EnergyScale` is 1.
On another HP3 inverter, 520 and 521 stayed at 0.1 while the others changed. If the probe shows such a mix on
yours, change the spec first: the app then needs a separate scale for the grid counters.

## Useful later, not used yet

553-554 warning bits, 555-558 fault bits, 598-600 grid voltages (0.1 V), 540 / 541 temperatures
(same decode as 586), 676-681 voltage and current of the solar inputs (0.1).

## Never write

The app does not write. If that ever changes: register 80 (0x0050) is the on/off switch, and settings
registers differ between Deye families, so addresses from other models are unsafe.

## Open questions, to answer with the probe

- [ ] Is device type 0x0601?
- [ ] Do solar and battery power match the display (scale 10)?
- [ ] Is battery power positive while discharging?
- [ ] Is grid power positive while importing?
- [ ] Which energy scale matches, and is it the same for all six counters?

## Sources

- ha-solarman, `deye_p3.yaml` (MIT): https://github.com/davidrapan/ha-solarman
- This exact model, owner's findings: https://github.com/davidrapan/ha-solarman/issues/1180
- Energy scale change after a firmware update: https://github.com/davidrapan/ha-solarman/issues/782
- https://modbusmanager.com/deye-sunsynk-growatt-modbus.html
- https://marklabs.pl/en/deye-modbus-complete-register-list/
