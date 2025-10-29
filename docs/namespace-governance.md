# Namespace & Vocabulary Governance

## Why This Exists

The platform lets contributors publish vocabularies that describe message contracts. To keep experimentation easy while preventing schema collisions in shared environments, namespaces are grouped into scopes with different expectations and safeguards.

## Scope Types

| Scope    | Intended Use                                                     | Ownership Proof               | Registry Required | Runtime Guarantees                                            |
| -------- | ---------------------------------------------------------------- | ----------------------------- | ----------------- | ------------------------------------------------------------- |
| `local`  | Personal or LAN-only builds, forks, prototypes                   | None                          | No                | No uniqueness enforcement; collisions allowed                 |
| `org`    | Single-organization deployments (e.g. game orgs, internal teams) | DNS TXT record for domain     | Yes               | Unique within registry entry; trusted inside the org          |
| `global` | Cross-organization interoperability and public packs             | DNS TXT + maintainer approval | Yes (public)      | Reserved globally; clients may refuse unregistered namespaces |

### Relationship to Messages

- A **vocabulary manifest** declares the namespace, labels, schemas, and metadata for a bundle of messages.
- At runtime, messages set `Namespace = "{namespace}"` and `Label = "{label}"`; routing uses `namespace:label`.
- Multiple manifests can live under the same namespace when they describe different labels within the same bundle.

## Namespace Registry Workflow

1. **Request**: Author runs the registry CLI/tool with the desired namespace (e.g. `cornerstone.expedition.*`) and scope.
2. **Verification Token**: The registry generates a token (e.g. `mfd-namespace=cornerstone.expedition:8b3c...`).
3. **Publish Proof**: Author adds the token as a DNS TXT record for `cstone.space` (or equivalent domain).
4. **Validate**: Registry verifies the TXT record and, on success, records ownership, scope, contact info, and optional documentation links.
5. **Commit Manifest**: Author adds vocabulary files under `VocabularyManifest/` using the registered namespace.
6. **CI Enforcement**: Pull requests fail if they add `org`/`global` manifests whose namespaces are unregistered or collide with an existing entry.

> `local` namespaces skip steps 2–4. CI tolerates duplicates but emits warnings to encourage migrations when moving beyond private use.

## Progression Path for Contributors

The platform favors low-friction exploration while paving the road toward publication:

1. **Prototype Freely**: Clone the repository, run hosts and clients locally, and experiment within `local` namespaces without registry overhead.
2. **Distill the Signal**: When a concept proves valuable, translate the ad-hoc schemas into the organization’s naming conventions and vocabulary structure.
3. **Stage in the Relay**: Place the refined manifests and supporting assets inside `src/relay` as a proposal-ready package, updating documentation alongside the code so reviewers see intent and context together.
4. **Graduate via PR**: Submit a pull request that registers the namespace (if needed), promotes the vocabulary to `org` or `global` scope, and calls out any shared utilities that should migrate into `src/lib/` for reuse.

At every step, documentation should evolve in tandem so future contributors can repeat the journey with even less friction.

## Runtime Expectations

- Relays (future layer) trust the registry snapshot distributed with their deployment—no live DNS lookups during message handling.
- Hosts and clients may soft-fail or warn when encountering messages with unregistered `org` or `global` namespaces.
- Bridges that forward traffic between organizations MUST enforce that only registered `global` namespaces traverse cross-org links.

## Guidance for Contributors

- Choose a reverse-domain prefix that you control (`org.example.telemetry`).
- Decide scope early; upgrading from `local` to `org` later may require renaming to avoid conflicts.
- Publish schemas alongside manifests; document intent in `docs/` for discoverability.
- Coordinate with maintainers before modifying first-party namespaces like `codepic.*`.

## Guidance for Maintainers

- Maintain `VocabularyManifest/index.json` (or similar) capturing namespace, scope, owner, and verification status.
- Provide a CLI utility to request namespaces, generate DNS verification tokens, and lint manifests.
- Extend CI scripts to check:
  - Namespaces marked `org`/`global` exist in the registry and match their recorded scope.
  - No two registered entries share the same namespace.
  - First-party roots (e.g. `codepic.*`) are restricted to the core team.
- Distribute the registry snapshot with releases so runtime components have an authoritative list.

## Future Considerations

- Allow optional GPG signatures on manifests for additional trust.
- Expose a read-only API for namespace discovery and tooling integration.
- Provide automated migration helpers for teams graduating from `local` to `org` or `global` scope.
