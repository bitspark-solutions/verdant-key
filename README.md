# Verdant Key

A personal, hardware-backed authentication project built around an ESP32 device and a Windows host application.

> **Status:** Early proof-of-concept planning. This repository does not yet implement production authentication.

## Vision

Verdant Key explores using a specifically enrolled physical device to prove its identity to a computer. The initial prototype uses USB serial communication and cryptographic challenge–response. Later milestones may explore Windows sign-in integration and FIDO2/WebAuthn compatibility.

## Initial hardware

The currently available development board appears to be an ESP32-WROOM-32D-family board with a USB-to-UART bridge and USB-C connector. Confirm the exact module, flash size, and USB bridge before finalizing firmware assumptions.

## Planned components

- `firmware/`: ESP32 firmware (C++ / PlatformIO initially).
- `host/`: Windows host software (.NET / C#).
- `protocol/`: versioned host-device protocol specification.
- `docs/`: architecture, threat model, security decisions, and roadmap.
- `tests/`: unit, protocol, and hardware-in-the-loop tests.
- `tools/`: development and diagnostic utilities.

## Development milestones

1. Verify the board, USB-UART bridge, serial port, and firmware upload workflow.
2. Build a minimal .NET serial diagnostic client and ESP32 echo firmware.
3. Specify framed, versioned messages and robust connection handling.
4. Implement device key generation and challenge–response.
5. Implement explicit device enrollment and local trust storage.
6. Add a Windows background service and desktop management UI.
7. Evaluate Windows Credential Provider integration and FIDO2/WebAuthn separately.

## Security principles

- Never treat USB presence, COM port name, USB serial number, or MAC address as cryptographic proof.
- Keep the device private key on the device; send only signatures and public information.
- Use fresh, unpredictable challenges and bind signatures to protocol version, device identity, and intended operation.
- Require explicit enrollment and provide revocation and recovery.
- Fail closed when the device is absent, unrecognized, or cannot be verified.
- Do not claim resistance to physical extraction until the hardware's capabilities and threat model have been evaluated.

## Important limitations

The current ESP32 development board appears to use a USB-to-UART bridge, not native USB. It can communicate with a Windows application over a serial COM port, but it is not automatically a USB HID or FIDO2 authenticator. Native Windows sign-in and passkey support are separate engineering milestones.

This project is experimental. Do not use it as the sole protection for valuable accounts or production systems. Maintain a tested independent recovery method throughout development.
