# Verdant Key Protocol

This directory contains the host-device protocol specification.

The first implementation uses USB serial through the board's USB-to-UART bridge. Serial transport is not itself an authentication mechanism.

## Design requirements

- Explicit protocol version.
- Unambiguous message framing.
- Maximum frame size and strict parser limits.
- Request identifiers and response correlation.
- Defined timeouts and error codes.
- Fresh challenge-response authentication.
- Canonical signed transcript with domain separation.
- No private-key export command.
- No secrets in diagnostic logs.

See [specification.md](specification.md). The protocol is not finalized until cryptographic review and negative tests are complete.
