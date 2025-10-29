# Vocabulary Conventions

This document defines the standards and best practices for designing, naming, structuring, and versioning vocabulary manifests used in the MFD message routing system.

Vocabulary manifests are JSON-based message schemas that act as **machine-readable contracts** for how commands and events should be shaped.

---

## 📚 Vocabulary Structure

Each vocabulary entry includes:

| Field               | Description                                                         |
| ------------------- | ------------------------------------------------------------------- |
| `vocabulary`        | The scoped namespace, e.g., `codepic.commandexecutors.clustercomms` |
| `label`             | A short, unique action or event name, e.g., `connect`               |
| `description`       | Human-readable summary of the vocabulary message                    |
| `payloadSchemaType` | Type of schema, e.g. `xapi`, `regolith`, or `xapi+regolith`         |
| `payloadSchema`     | A self-contained JSON Schema defining the message’s payload         |
| `version`           | Semantic version string (`major.minor.patch`)                       |

Example manifest file names follow the pattern:  
👉 `VocabularyManifest/{label}.json`

---

## ✳️ Naming Conventions

### Namespace

- Use **reverse-domain notation**: `codepic.commandexecutors.[domain]` or `codepic.events.[domain]`
- Keep it **consistent with message topics**: e.g., if message is routed via `codepic.events.clustercomms:clusterFound`, the vocabulary should match

### Label

- Must match exactly the `label` used at runtime in `MessageEnvelope.Label`
- Use lowercase camelCase if multiple words (`clusterFound`, `pingRequest`)

### File Naming

Use `<label>.json` in the correct namespace folder. For example:

```bash
VocabularyManifest/
├── connect.json
├── clusterFound.json
└── scanRequest.json

---

## 🧪 Schema Conventions

### Payload Structure

To ensure message consistency and enforce validation, all `payloadSchema` definitions should follow these best practices:

- ✅ Use `type`, `required`, and `properties` explicitly
- ✅ Inline all schema definitions (avoid `$ref` when possible)
- ✅ Use `camelCase` for property names
- ✅ Apply `format`, `enum`, and `pattern` to restrict fields
- ✅ Mark all required fields explicitly and limit over-optionalization
- ✅ Prefer `string`, `number`, `boolean`, `object`, and `array` with clear constraints

### Example: Enforced URI ID Format

```json
{
  "object": {
    "type": "object",
    "required": ["id"],
    "properties": {
      "id": {
        "type": "string",
        "format": "uri",
        "pattern": "^https://codepic-mfd.azurewebsites.net/cluster/[^\\s]+$"
      }
    }
  }
}
```

---

## 🔁 Versioning Semantics

Each vocabulary schema includes a semantic version string:

```json
"version": "1.0.0"
```

Use version bumps to indicate:

- **MAJOR**: Breaking changes (e.g. renaming a required field)
- **MINOR**: Backward-compatible additions (e.g. new optional field)
- **PATCH**: Metadata fixes, comments, formatting

We recommend version-locking consumers to specific schema versions.

---

## 🛠 Vocabulary Evolution
When updating a schema:

- Never modify `required` fields without a version bump
- Avoid silent type changes (e.g., from `string` to `number`)
- When deprecating fields, mark them clearly in documentation and avoid hard removal before the next major version
- Validate all example messages using schema test runners (e.g. AJV, Newtonsoft, System.Text.Json)

---

Follow [SemVer](https://semver.org/) rules:

- `MAJOR`: Breaking schema changes (e.g. renamed or removed fields)
- `MINOR`: Additions that are backward-compatible (e.g. optional new fields)
- `PATCH`: Internal doc or constraint tweaks (e.g. fixed typo, clarified enum)

**Only bump `MAJOR` if consumers must change their deserialization or message structure to stay compatible.**

---

## 📂 File Naming and Registry

All vocabulary manifests must be stored in:

```
VocabularyManifest/
 ├── connect.json
 ├── clusterFound.json
 ├── clusterScanned.json
 └── dispatchCommand.json
```


You may also define a `vocabulary-index.json` registry that maps vocabularies by topic for runtime lookup or validation tooling.

---

## 🧪 Schema Validation Tips

Use automated validation in:

- ✅ CI pipelines (e.g. [Ajv CLI](https://ajv.js.org/cli.html), [JSON Schema Validator](https://json-schema.org))
- ✅ Integration tests: Ensure all outbound messages conform to active schemas
- ✅ Development tooling: Surface errors early in editor extensions or CLI

---

## 🧠 Vocabulary Best Practices

- 🔁 **Avoid reuse**: Even if payloads are similar, don't recycle vocabularies across domains
- 🔒 **Lock your contract**: Schemas are a promise—keep them backwards compatible
- 🧼 **Keep it minimal**: Avoid excessive nesting or over-generalization
- 🚫 **No business logic**: Schema should only describe structure, not behavior

---

## ✅ Summary

The vocabulary layer is the connective tissue between clients, servers, and long-lived providers. By enforcing naming conventions, validation rules, and version discipline, we enable a stable, evolvable contract for communication across distributed systems.
