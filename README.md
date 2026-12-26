# Verdant Key

A personal, hardware-backed authentication project built around an ESP32 device and a Windows host application.

> **Status:** Phase 1 — Proof of communication (USB serial handshake). Not yet production authentication.

## Vision

Verdant Key explores using a specifically enrolled physical device to prove its identity to a computer. The initial prototype uses USB serial communication and cryptographic challenge–response. Later milestones may explore Windows sign-in integration and FIDO2/WebAuthn compatibility.

## Technology Stack

| Layer | Language / Framework | Target |
|-------|----------------------|--------|
| ESP32 firmware | **Rust** (esp-idf-hal / esp-idf-sys, Xtensa target) | ESP32-WROOM-32D |
| Windows host | **C# / .NET 10** (console app) | Windows 10/11 |
| Protocol | Versioned framed messages over USB serial (UART bridge) | — |

## Current Hardware (confirmed)

| Attribute | Value |
|-----------|-------|
| Board | ESP32-WROOM-32D-family module |
| USB-to-UART bridge | CH340 (`VID_1A86&PID_7523`) |
| Serial port | **COM6** (USB-SERIAL CH340) |
| Baud | 115200, 8N1 |

See `docs/HARDWARE.md` for full hardware inspection results and `docs/DEVELOPMENT-ENVIRONMENT.md` for toolchain versions and build commands.

## Planned Components

- `firmware/`: ESP32 firmware (C++ / PlatformIO initially). Currently migrating to Rust.
- `host/`: Windows host software (.NET / C#).
- `protocol/`: versioned host-device protocol specification.
- `docs/`: architecture, threat model, security decisions, and roadmap.
- `tests/`: unit, protocol, and hardware-in-the-loop tests.
- `tools/`: development and diagnostic utilities.

## Development Milestones

1. **M0 / Phase 1:** Verify board, USB-UART bridge, serial port, and firmware upload workflow. Build minimal .NET serial diagnostic client and ESP32 echo firmware.
2. M2: Specify versioned message framing; choose signature algorithm supported by ESP32 Rust toolchain.
3. M3: Device key generation, challenge-response, explicit enrollment, local trust storage, revocation.
4. M4: Windows background service and desktop management UI.
5. M5: Production hardening (secure boot, flash encryption review).
6. M6: OS and passkey research (Windows Credential Provider, FIDO2/CTAP2).

## Security Principles

- Never treat USB presence, COM port name, USB serial number, or MAC address as cryptographic proof.
- Keep the device private key on the device; send only signatures and public information.
- Use fresh, unpredictable challenges and bind signatures to protocol version, device identity, and intended operation.
- Require explicit enrollment and provide revocation and recovery.
- Fail closed when the device is absent, unrecognized, or cannot be verified.
- Do not claim resistance to physical extraction until the hardware's capabilities and threat model have been evaluated.

## Important Limitations

The current ESP32 development board appears to use a USB-to-UART bridge, not native USB. It can communicate with a Windows application over a serial COM port, but it is not automatically a USB HID or FIDO2 authenticator. Native Windows sign-in and passkey support are separate engineering milestones.

This project is experimental. Do not use it as the sole protection for valuable accounts or production systems. Maintain a tested independent recovery method throughout development.
