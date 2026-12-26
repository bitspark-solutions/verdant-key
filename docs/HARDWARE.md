# Verdant Key — Hardware

## Identified Board

| Attribute | Value |
|-----------|-------|
| **Model family** | ESP32-WROOM-32D (WROOM-32 series) |
| **Chip** | ESP32 (Xtensa LX7) |
| **USB-to-UART bridge** | CH340 (VID_1A86 & PID_7523) |
| **Connected port** | **COM6** (`USB-SERIAL CH340 (COM6)`, Status OK, Present=True) |
| **Other present USB devices** | USB Root Hub (ROOT_HUB30), PCI Express controllers, generic hubs — none are the ESP32 interface. |
| **Port baud settings** | 115200 bps, 8 data bits, no parity, 1 stop bit (8N1). |
| **Firmware download mode** | Must be entered before uploading (esptool reports "Wrong boot mode detected (0x13)" when board is in ROM bootloader). Press BOOT0/BOOT button and reset. |
| **Flash size** | Not yet measured; will be obtained after successful download-mode upload. |
| **Secure element / tamper resistance** | Not confirmed on this board; it is a general-purpose development board. Flash encryption and secure boot availability require further investigation. |

### How the board was identified

1. `Get-PnpDevice -Class USB` listed many instances; the one with InstanceId `USB\VID_1A86&PID_7523...` is the **CH340** serial bridge.
2. `System.IO.Ports.SerialPort.GetPortNames()` returned COM3, COM4, COM5, COM6, COM11, COM12. Only **COM6** opened successfully (no byte read, but port is reachable).
3. esptool `-p COM6 -b 115200 chip-id` failed with *Wrong boot mode* → board is in ROM bootloader; must be placed in download mode first.
4. Device Manager shows `USB-SERIAL CH340 (COM6)` as present and OK.

## Assumptions (unconfirmed)

- The board is an **ESP32-WROOM-32D** (the "D" suffix indicates a specific revision of the WROOM-32 module).
- The CH340 bridge is the standard USB‑serial adapter used on this module.
- The board does **not** have native USB HID; communication uses the UART bridge over COM6.
- Private key stays on the ESP32; only public keys are sent to Windows.
