# Security Model

## Assets

- Device private signing key.
- Enrolled device public keys and metadata.
- Host-side trust-store integrity.
- Authentication challenges and signed responses.
- Firmware and host application update integrity.

## Initial threats to address

- Cloned USB identifiers or serial-port names.
- Replay of previously captured responses.
- Malformed or oversized serial messages.
- Unauthorized device enrollment.
- Host trust-store modification.
- Device loss or theft.
- Firmware replacement or downgrade.
- Private-key extraction from flash or debug interfaces.

## Required controls

- Cryptographic challenge–response; never rely on USB presence alone.
- Fresh unpredictable challenges and domain-separated transcript encoding.
- Strict message framing, length limits, timeouts, and protocol versioning.
- Explicit user-approved enrollment.
- Revocation of enrolled public keys.
- No private keys, credentials, or secrets in logs or source control.
- Independent OS recovery credentials during all login-integration experiments.

## Hardware caveat

The current board has not been confirmed to provide a secure element. Flash encryption and secure boot availability, configuration, and provisioning must be investigated for the exact chip and board. Software-held keys on a general-purpose development board should not be described as tamper-proof.

## Out of scope for the first prototype

- Production account protection.
- Windows sign-in enforcement.
- FIDO2 certification or interoperability claims.
- Resistance to a physically capable attacker.
