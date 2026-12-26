# Verdant Key — Development Environment

## Tools installed

| Tool | Version | Installation | Notes |
|------|---------|--------------|-------|
| Git | 2.54.0.windows.1 | `C:\Program Files\Git\cmd\git.exe` | Already present |
| .NET SDK | 8.0.405 (LTS), plus 10.0.301/10.0.404/10.0.405 | `C:\Program Files\dotnet\dotnet.exe` | .NET 10 SDK present for host |
| PowerShell | 7.x | `C:\Program Files\PowerShell\7\pwsh.exe` | Already present |
| Python | 3.11.15 | `C:\Users\Mohsin\.hermes\hermes-agent\venv\Scripts\python.exe` | In existing venv |
| pip | 24.0 | Installed via `python -m ensurepip` | For esptool |
| esptool | 5.7.0 | `python -m pip install --upgrade esptool` | For ESP chip inspection/flash |
| Rust / rustup | rustc 1.100.0, cargo 1.100.0, rustup 1.29.3 | `C:\Users\Mohsin\.cargo\bin` | Installed via rustup-init |
| espup | 0.19.0 | `cargo install espup` | ESP Xtensa toolchain manager |

## Board connection details

- **ESP32 board**: ESP32-WROOM-32D-family module
- **USB-to-UART bridge**: CH340 (`VID_1A86&PID_7523`)
- **Serial port**: **COM6** — `USB-SERIAL CH340 (COM6)`, Status OK, Present=True
- **Serial settings**: 115200 baud, 8N1 (no parity, 1 stop bit, no hardware flow control)
- **Download mode**: Board must be placed in ROM bootloader/download mode before flashing (press BOOT0/BOOT button). esptool reports `Wrong boot mode detected (0x13)` otherwise.

## Build & flash commands

### ESP32 firmware (Rust, esp-rs / esp-idf)
- Build: `cargo build -p verdant-key-device`
- Flash: `espflash --port COM6 flash target/xtensa-espidf/release/verdant-key-device.bin`
- esptool chip info: `esptool -p COM6 -b 115200 chip-id` (after entering download mode)

### Windows host (.NET / C#)
- Build: `dotnet build host/VerdantKey.Host.sln`
- Run: `dotnet run --project host/VerdantKey.Host`

## Driver / permission notes

- No additional CH340 driver installation required on Windows 10/11 — COM6 enumerates and opens without extra software.
- Flashing requires physical interaction: press the BOOT0/BOOT button while connecting/reset to enter download mode. No administrator elevation should be required for COM6 access unless another application holds the port.

## Scope decision

- **Firmware**: Rust (esp-idf/Xtensa target), matching user request for all-Rust stack.
- **Host**: C# / .NET 10 console application for Phase 1, per .NET 10 SDK availability.
- **Protocol**: versioned framed messages over USB-serial (UART bridge), not FIDO2 HID.
