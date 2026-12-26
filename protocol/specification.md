# Protocol Specification — Draft

**Status:** Draft only; not approved for security use.

## Transport

Initial transport: serial COM port over USB-to-UART. Baud rate and framing parameters will be selected during M1 and recorded here.

## Framing

The wire format must define a fixed synchronization marker, protocol version, message type, request identifier, payload length, payload, and integrity/error handling. The parser must reject invalid lengths, unknown mandatory message types, truncated frames, and unsupported versions.

Do not implement security decisions based on a device-reported serial number or other unauthenticated identifier.

## Planned message families

- HELLO / HELLO_RESPONSE — protocol negotiation and non-secret device metadata.
- CHALLENGE — fresh host-generated challenge and requested operation context.
- SIGNATURE — device signature over the canonical transcript.
- STATUS — bounded status response.
- ERROR — stable error code without sensitive details.

## Authentication transcript

The final transcript format must be canonical and domain-separated. It should bind at minimum:
- application/protocol domain string,
- protocol version,
- enrolled device identity,
- fresh host challenge,
- requested operation,
- relevant session/request identifier.

The host must generate challenges using a cryptographically secure random generator. A response must be accepted only once for the corresponding outstanding request.

## Open decisions

- Exact frame encoding.
- Baud rate and serial settings.
- Signature algorithm and library compatibility.
- Device identity format.
- Maximum payload size.
- Physical-presence confirmation behavior.
