# Verdant Key — Development Plan

## Stack decision (2026-12)

- **ESP32 firmware: Rust** (esp-rs ecosystem: esp-idf-hal/esp-idf-sys on the Xtensa target, flashed via espflash/esptool). Chosen because the user requested an all-Rust project where possible; the ESP32 is a classic Xtensa ESP32-WROOM-32D, which the esp-rs fork supports.
- **Windows host: C# / .NET 10** console application (upgradeable to a service and UI in later milestones). Chosen because the .NET 10 SDK is already installed and the original stack requirements specify .NET; a pure-Rust host remains an option for later phases but is not the first milestone.
- **Protocol:** versioned, framed binary messages over USB-serial (CH340 UART bridge on COM6). Not FIDO2/CTAP2.

## Phase status

- **Phase 1 — Establish USB communication** (current)
  - Windows console app enumerates serial ports and opens COM6. **Implemented** (`host/`).
  - ESP32 echo firmware scaffold created (`firmware/verdant-key-device/`). **Blocked** on the Xtensa Rust toolchain (see below).
  - Acceptance criteria pending until firmware is flashed and an echo round-trip is observed.

## Known blockers

- `espup install` (v0.19.0) currently fails: *"Failed to query GitHub API: rate limit exceeded"*. Without the Xtensa Rust toolchain, `cargo build` for the ESP32 target cannot run. Fix: set `GITHUB_TOKEN` to a valid token, or wait for the rate limit reset, then re-run `espup install`.
- COM6 sometimes returns `UnauthorizedAccessException` ("Access denied / port in use") on `SerialPort.Open()`. The board enumerates as present; likely another process (esptool/serial monitor) holds the port. Fix: close serial monitors before running the host app; the host code already handles the error gracefully.
- The board was not in ROM download mode during inspection (`esptool` reports wrong boot mode 0x13). Flashing will require pressing the BOOT button while connecting.

## Phase plan (short)

1. Phase 1 — USB serial proof of communication (host app + echo firmware).
2. Phase 2 — Device identity and cryptography (key pair on device, challenge-response over framed messages).
3. Phase 3 — Enrollment and trust store.
4. Phase 4 — Authentication client (fail-closed).
5. Phase 5 — Windows background service.
6. Phase 6 — Future platform support research (Credential Provider, FIDO2/CTAP2).

See `docs/ROADMAP.md` for the detailed milestone checklist.
