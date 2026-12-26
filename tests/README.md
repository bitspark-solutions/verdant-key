# Tests

Planned test layers:

- **Unit:** frame encoder/parser, protocol validation, trust-store logic.
- **Cryptographic:** known-answer tests, signature verification, wrong-key rejection, replay rejection.
- **Integration:** host client with firmware over serial.
- **Hardware-in-the-loop:** disconnect/reconnect, reset, malformed input, power interruption, firmware version mismatch.

Tests must use generated test keys and synthetic data. Never commit real private keys or credentials.
