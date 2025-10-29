---
title: Relay-Mediated Request/Response Flow
status: draft
lastUpdated: 2025-10-29
tags:
  - relay
  - adaptive-cards
  - xapi
---

# Draft: Relay-Mediated Request/Response Flow

_Status_: Draft exploratory design (return to refine before implementation)
_Last updated_: 2025-10-29

## Goals
- Allow a relay participant to broadcast a long-lived request for data (e.g., shop inventory updates).
- Deliver an Adaptive Card payload so connected MFD clients render a structured submission form.
- Capture acknowledgements or responses as xAPI statements that correlate with the original request.
- Provide moderation hooks so the initiating party can approve or reject submissions before writing to an external data store.

## Host-to-Relay Publishing Pipeline

Local-only messaging in the host runs on the minimal payload contract (SignalR hub → MessageBus → CommandExecutor) with no envelope adapter. That keeps the entry point lightweight and aligns with the first rung of **The Arc of Stewardship**: you can build useful automation without thinking about federation.

When a host decides to share messages with peer rigs or an organizational relay, it opts into the envelope path instead of rewriting its core logic. The `CommandExecutor` that handles the outbound topic invokes a registered `IMessageEnvelopeAdapter`, wraps the vocabulary payload in an agreed xAPI-style envelope, and republishes it to the bus on a relay-facing topic. From there the relay infrastructure fans the statement out to other hosts.

| Component                  | Type           | Responsibility |
| -------------------------- | -------------- | --------------- |
| `IMessageEnvelopeAdapter`  | Interface      | Accept payloads from `CommandExecutor` implementations and return validated envelopes that satisfy the shared vocabulary contract. |
| `XApiEnvelopeAdapter`      | Implementation | Translate raw payloads into xAPI envelopes (namespace, label, actor, verb, object, timestamp, data) and run schema validation before publishing. |
| `ICommandExecutor`         | Interface      | Handle a single vocabulary-driven command (namespace + label) and execute the required business logic. |
| `BroadcastCommandExecutor` | Implementation | Subscribe to the broadcast namespace, call the adapter to wrap payloads, and republish on the host bus for relay consumption. |
| `RelayConnector`           | Component      | Long-lived subscriber that listens to outbound envelope topics, ships envelopes to the relay via the transport client, and injects relay-sourced envelopes back onto the host bus. |
| `RelayTransportClient`     | Component      | Maintains the physical connection to the organizational relay, sending outbound envelopes and streaming inbound envelopes to the connector. |

Once republished on the host message bus:
- Local subscribers (dashboards, automation jobs, logging sinks) consume the envelope immediately.
- Connected client sessions receive the envelope via SignalR broadcast if they subscribe to that topic.
- If the `RelayConnector` is active, it forwards the envelope upstream where relay pipelines or bridges continue processing for other hosts.

`RelayConnector` flow when active:
1. Subscribes to the host bus outbound envelope topic (for example `codepic.events.broadcast:enveloped`).
2. Sends each envelope to the organizational relay using its `RelayTransportClient`.
3. Listens for inbound envelopes from other hosts over the same transport.
4. Reinjects those inbound envelopes onto the host bus so local subscribers receive shared traffic.

This staged path makes the envelope requirement optional until the operator deliberately moves from local scope to federation, preserving the manifesto’s promise of a paved escalation route.

## Envelope Templates
Minimal statements that stay within xAPI while carrying the Adaptive Card JSON.

### Request (broadcast)
```json
{
  "id": "urn:uuid:REQUEST-UUID",
  "timestamp": "2025-10-29T18:40:12.904Z",
  "actor": {
    "objectType": "Agent",
    "name": "requester-handle",
    "account": {
      "homePage": "https://discord.gg/CSTONE",
      "name": "requester-handle"
    }
  },
  "verb": {
    "id": "https://vocab.codepic.mfd/verbs/requested-support"
  },
  "object": {
    "id": "https://vocab.codepic.mfd/objects/shop-inventory",
    "objectType": "Activity"
  },
  "context": {
    "extensions": {
      "https://data.codepic.mfd/extensions/uiAdaptiveCard": {
        "type": "AdaptiveCard",
        "$schema": "https://adaptivecards.io/schemas/adaptive-card.json",
        "version": "1.5",
        "body": [
          { "type": "Input.Text", "id": "location", "label": "Location", "isRequired": true },
          { "type": "Input.Text", "id": "item", "label": "Item Name", "isRequired": true },
          { "type": "Input.Number", "id": "price", "label": "Unit Price (aUEC)" },
          { "type": "ActionSet", "actions": [ { "type": "Action.Submit", "title": "Submit" } ] }
        ]
      }
    }
  }
}
```

### Response (acknowledgement)
```json
{
  "id": "urn:uuid:RESPONSE-UUID",
  "timestamp": "2025-10-29T18:42:05.118Z",
  "actor": {
    "objectType": "Agent",
    "name": "responder-handle",
    "account": {
      "homePage": "https://discord.gg/CSTONE",
      "name": "responder-handle"
    }
  },
  "verb": {
    "id": "https://vocab.codepic.mfd/verbs/request-responded"
  },
  "object": {
    "objectType": "StatementRef",
    "id": "urn:uuid:REQUEST-UUID"
  },
  "context": {
    "extensions": {
      "https://data.codepic.mfd/extensions/uiSubmitPayload": {
        "location": "Area18 Cubby Blast",
        "item": "Pyro RYT Multi-Tool",
        "price": 4250
      }
    }
  }
}
```

## Workflow Outline
1. **Broadcast** – A host-side `CommandExecutor` publishes the request statement, pushing it to all connected hosts through the relay.
2. **Render** – Client UIs detect the Adaptive Card extension and render the form for operators to complete later.
3. **Submit** – When a submission occurs, the client posts an acknowledgement statement that references the original UUID via `StatementRef` and carries the raw form payload in `context.extensions`.
4. **Moderate** – The originator’s MFD surfaces new responses in a moderation queue; approve/reject actions are themselves statements (optional) and feed an approval `CommandExecutor`.
5. **Persist** – Upon approval, the dedicated executor validates the payload and writes the record into the external data store (e.g., CStone inventory database).

## Open Questions
- Should responses be allowed to update previously approved records (edit vs. new submission)?
- Do we need a formal TTL or status field on the request statement to indicate when the call for data closes?
- Is raw Adaptive Card JSON sufficient, or should we add hashes/attachments for integrity checks?
- How should rejected submissions be surfaced back to responders (additional verb or client-side notification only)?
