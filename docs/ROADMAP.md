# Roadmap

## M0 — Hardware and development environment

- [ ] Confirm exact ESP32 module and board revision.
- [ ] Identify USB-to-UART bridge and Windows COM port.
- [ ] Install .NET SDK and ESP32 toolchain.
- [ ] Upload a known-good firmware image.
- [ ] Record board details and toolchain versions.

**Exit criteria:** reproducible firmware upload and serial connection.

## M1 — USB serial proof of communication

- [ ] Create minimal .NET console diagnostic.
- [ ] Enumerate serial ports and select the device.
- [ ] Create ESP32 serial echo/test firmware.
- [ ] Implement connect, read, write, timeout, and disconnect handling.
- [ ] Add automated tests for host-side framing/parser logic.

**Exit criteria:** repeatable request/response and reliable disconnect detection.

## M2 — Protocol and cryptographic proof

- [ ] Specify versioned message framing.
- [ ] Choose a vetted signature algorithm supported by the exact ESP32 toolchain.
- [ ] Generate device key pair on-device.
- [ ] Define canonical, domain-separated signed transcript.
- [ ] Add fresh challenge generation and signature verification.
- [ ] Test replay, malformed messages, wrong keys, and timeouts.

**Exit criteria:** host verifies the enrolled device's signature and rejects negative cases.

## M3 — Enrollment and local trust

- [ ] Add explicit enrollment confirmation.
- [ ] Store public key and device metadata locally.
- [ ] Reject unregistered devices.
- [ ] Add local revocation.
- [ ] Define backup and recovery for the trust store.

**Exit criteria:** only explicitly enrolled device keys are accepted.

## M4 — Windows application and service

- [ ] Build desktop device-management UI.
- [ ] Separate device monitoring into a Windows background service.
- [ ] Define IPC between UI and service.
- [ ] Add policy configuration and audit events.
- [ ] Test unplug, reconnect, sleep, reboot, and service restart.

**Exit criteria:** robust device state management without an open UI.

## M5 — Production hardening

- [ ] Review threat model and key storage limitations.
- [ ] Investigate secure boot and flash encryption for the exact board.
- [ ] Define signed firmware update and rollback policy.
- [ ] Add SQLite persistence if needed for single-host use.
- [ ] Add PostgreSQL only if centralized multi-host management is required.
- [ ] Conduct independent security review.

**Exit criteria:** documented, tested security controls and recovery procedures.

## M6 — OS and passkey research

- [ ] Research Windows Credential Provider integration in an isolated test environment.
- [ ] Preserve an independent administrator/recovery sign-in.
- [ ] Evaluate FIDO2 CTAP2 and WebAuthn requirements.
- [ ] Determine whether this hardware can support the required transport.
- [ ] Prototype separately without weakening the working Windows sign-in path.

**Exit criteria:** a feasibility report and isolated interoperability prototype.
