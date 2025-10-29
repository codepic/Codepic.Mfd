# Namespace Verification & Runtime Trust

This specification defines how runtime components confirm that a namespace is legitimately owned by its publisher before accepting or advertising vocabulary messages. It builds on the governance model in `namespace-governance.md` and applies to `org` and `global` scopes. Local hosts can ignore these steps; they are primarily for future relays (for example, an organization-wide bridge) or other shared transports.

## Goals

- Prevent namespace spoofing (e.g., untrusted actors emitting `space.cstone.*`).
- Let organizations host their own registries while still proving control of the namespace root.
- Avoid runtime dependence on third-party services beyond DNS.
- Provide clear failure modes so operators know why a namespace isn’t trusted.

## Artifacts

| Artifact                    | Location / Example                                        | Purpose                                |
| --------------------------- | --------------------------------------------------------- | -------------------------------------- |
| Namespace registry snapshot | `config/namespaces.json` within deployment bundle         | Declares namespaces, scopes, schemas   |
| DNS TXT record              | `_mfd.space.cstone` TXT `mfd-namespace=space.cstone:HASH` | Proves control of reverse-domain root  |
| Schema manifest files       | `VocabularyManifest/space.cstone/*.json`                  | Describe labels & link to JSON schemas |
| Schema binaries             | `Schemas/space.cstone/*.schema.json`                      | Payload validation                     |

## Boot Sequence

1. **Load Snapshot**  
   - Read the bundled registry snapshot (JSON).  
   - Validate file signature (if GPG or checksum is used).  
   - Build in-memory map: `namespace -> { scope, owner, schemas, verification }`.

2. **Resolve DNS Proof (org/global only)**  
   - For each namespace where `verification.method == "dns-txt"`, perform a DNS TXT lookup on `_mfd.{namespaceRoot}`.  
   - Match the expected token (`mfd-namespace={namespace}:{hash}`).  
   - Cache success with timestamp; tolerate transient DNS failure using previous verified state if not expired (default cache: 24h).  
   - Mark namespace as `verified=true` if TXT matches; otherwise `verified=false`.

3. **Advertise & Subscribe**  
   - Only advertise routes (SignalR hubs, discovery endpoints) for namespaces flagged `verified`.  
   - Reject incoming connections that attempt to publish unverified namespaces.  
   - Log degradations (warn for `org`, error for `global`).

## Runtime Message Validation

When a message arrives:

1. **Authentication**: Map the connection (e.g., Discord guild member, API key, client cert) to allowed namespaces. Reject if the namespace isn’t permitted for that identity.
2. **Registry Lookup**: Ensure namespace exists in the snapshot, is verified (for `org/global`), and contains the referenced label.
3. **Schema Validation**: Locate the JSON schema referenced in the manifest; validate payload. Reject malformed payloads.
4. **Optional Signature Check**: If message includes `signature` metadata and the namespace registry lists a public key, verify before dispatch.

Messages failing any step are dropped with an audit log entry. Rate limits apply to repeated offenders.

## Advertising Schema Registry

Relay deployments should expose a read-only endpoint (e.g., `/mfd/namespaces.json`) that returns:

```json
{
  "namespaces": [
    {
      "name": "space.cstone.telemetry",
      "scope": "org",
      "verified": true,
      "labels": ["clusterPing", "scanResult"],
      "schemaHash": "sha256-...",
      "lastVerified": "2025-10-28T21:00:00Z"
    }
  ]
}
```

This lets clients double-check they are speaking the same contract. The endpoint serves the exact snapshot the server loaded, avoiding drift.

## Failure Modes & Responses

| Failure                             | Impact                                             | Mitigation                                        |
| ----------------------------------- | -------------------------------------------------- | ------------------------------------------------- |
| DNS TXT missing/mismatched          | Namespace not advertised; inbound messages dropped | Notify operators; retry verification periodically |
| Registry snapshot unsigned/invalid  | Abort boot or fall back to safe mode               | Ship fallback signed snapshot; alert operators    |
| Schema file not found               | Reject label; log error                            | CI should ensure schema artifacts exist           |
| Authenticated client without rights | Reject message; warn                               | Adjust namespace-to-role mapping                  |

## Tooling Checklist

- CLI command `namespace verify` that checks DNS TXT locally and updates the cached verification timestamp.
- CI job ensuring manifests reference existing namespaces, and each namespace references a valid schema file.
- Automated task rotating registry snapshots when DNS proofs change.

## Future Enhancements

- Allow optional ACME-style HTTPS challenge as an alternative to DNS TXT.
- Support namespace-level public key distribution for message signing.
- Provide client SDK hooks to preflight namespace verification before connecting.
