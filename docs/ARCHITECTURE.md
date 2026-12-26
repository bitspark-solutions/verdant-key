# Architecture

## Current proof-of-concept boundary

The first prototype proves only that a Windows host can communicate with the registered ESP32 and verify a cryptographic response. It does not unlock Windows, authenticate to websites, or implement FIDO2.

## Logical components

1. **Host client (.NET / C# 10)** — discovers serial ports, connects to the selected device, sends framed requests, verifies signed challenges, and reports device state.
2. **Device firmware (Rust on ESP32-WROOM-32D)** — exposes a narrow protocol, creates or uses a device key pair, and signs fresh challenges via UART at 115200 baud over the CH340 bridge (COM6).
3. **Protocol** — defines message framing, version negotiation, request identifiers, limits, errors, and cryptographic transcript encoding (domain-separated: app/protocol domain, version, device identity, challenge, operation).
4. **Trust store** — initially local to the Windows user profile; stores public keys and enrollment metadata, never device private keys.
5. **Background service (later)** — owns device monitoring and policy decisions independently of the UI.
6. **Persistence (later)** — SQLite for a single-machine installation; PostgreSQL only if a real centralized multi-host service is justified.

## Initial data flow

1. Host enumerates serial ports (`System.IO.Ports.SerialPort.GetPortNames()`), selects COM6 (CH340) as default.
2. Host enters download mode on the ESP32 (BOOT button pressed) so `esptool` sees chip in download mode (no "wrong boot mode" error).
3. Host generates a fresh random challenge (e.g., 16-byte hex) and builds a canonical transcript: `{protocolVersion}|{deviceIdentity}|{challenge}|{operation}`.
4. ESP32 (Rust) signs the transcript with its device key pair (Ed25519 via ed25519-dalek) and writes the signature + ACK back over UART.
5. Host verifies the signature using the enrolled public key (stored locally in the trust store). If verification fails → reject (fail closed).
6. On success, host returns an authorization result.

## Known blockers

- `espup install` currently fails due to GitHub API rate limit (needs valid `GITHUB_TOKEN`). Once resolved, installs the Xtensa toolchain needed for `cargo build -target x86_64-xtensa` (or `esp32`).
- COM6 may return `UnauthorizedAccessException` ("port in use") when another process holds it; the host code handles this gracefully.
- Board must be placed in ROM download mode before flashing (press BOOT0/BOOT).
