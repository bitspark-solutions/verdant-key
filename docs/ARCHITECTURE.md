# Architecture

## Current proof-of-concept boundary

The first prototype proves only that a Windows host can communicate with the registered ESP32 and verify a cryptographic response. It does not unlock Windows, authenticate to websites, or implement FIDO2.

## Logical components

1. **Host client (.NET):** discovers serial ports, connects to the selected device, sends framed requests, verifies signed challenges, and reports device state.
2. **Device firmware (ESP32):** exposes a narrow protocol, creates or uses a device key pair, and signs fresh challenges.
3. **Protocol:** defines message framing, version negotiation, request identifiers, limits, errors, and cryptographic transcript encoding.
4. **Trust store:** initially local to the Windows user profile; stores public keys and enrollment metadata, never device private keys.
5. **Background service (later):** owns device monitoring and policy decisions independently of the UI.
6. **Persistence (later):** SQLite for a single-machine installation; PostgreSQL only if a real centralized multi-host service is justified.

## Initial data flow

1. Host opens the expected serial device.
2. Host and device negotiate protocol version.
3. Host generates a fresh random challenge using a cryptographically secure RNG.
4. Device signs a domain-separated transcript containing the challenge, protocol version, device identity, and requested operation.
5. Host verifies the signature against the enrolled public key.
6. Host grants only the narrowly defined prototype authorization result.

## Important platform boundary

The photographed board appears to be a classic ESP32 module connected through a USB-to-UART bridge. USB serial is suitable for the prototype. It does not provide native USB HID functionality. Windows sign-in requires a separately designed Windows Credential Provider integration and safe recovery path. FIDO2 requires CTAP/WebAuthn-compatible implementation and a suitable transport; it is not obtained merely by signing serial challenges.
