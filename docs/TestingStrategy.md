---
title: Testing Strategy for Vocabulary Messaging
status: draft
lastUpdated: 2025-10-30
tags:
    - host
    - testing
review_passes:
    vocabulary-review: 2025-10-30
---

# TestingStrategy: Validating Executors, Providers & Vocabulary Messages

This document outlines a pragmatic testing strategy for components built on the MFD host messaging architecture, including Command Executors, Data Providers, and schema-bound vocabulary messages.

The goal is to ensure **message-level correctness**, **component behavior**, and **system resilience**—without incurring brittle or redundant test overhead.

---

## 🎯 Core Testing Goals

| Layer      | What to Validate                                      |
| ---------- | ----------------------------------------------------- |
| Vocabulary | Schema correctness, required fields, enum enforcement |
| Executors  | Command routing, side effects, bus emission           |
| Providers  | External event handling, message publication          |
| MessageBus | Topic routing, fan-out delivery, error isolation      |

---

## 🧪 Vocabulary Schema Tests

Vocabulary messages must conform to their declared JSON schema.

### ✅ Unit Test: Schema Validation

Use a JSON Schema validator (e.g. Ajv for JS/TS or System.Text.Json for C#) to test conformance:

```csharp
[Fact]
public void CommandPayload_ShouldMatchVocabularySchema()
{
    // ARRANGE
    var expected = true;
    var schema = LoadSchema("connect.json");
    var payload = new
    {
        command = "codepic.commandexecutors.clustercomms:connect",
        payload = new
        {
            parameters = new { hubUrl = "https://example" },
            timestamp = DateTime.Parse("2025-06-30T22:40:00Z")
        }
    };

    // ACT
    var actual = Validate(schema, payload);

    // ASSERT
    Assert.Equal(expected, actual);
}
```

Validate real sample messages and assert:

- Missing required fields → Fail
- Extra fields (if disallowed) → Fail
- All values within allowed enums → Pass

---

## 🛠 Command Executor Tests

### ✅ Unit Test: Executor Logic

Inject mock dependencies (e.g. `IMessageBus`, `ILogger`) and verify:

- Correct deserialization of payload
- Expected bus messages are published
- Connection logic is invoked (if applicable)

```csharp
[Fact]
public async Task Executor_ShouldPublishConnectedEvent()
{
    // ARRANGE
    var expectedTopic = "codepic.events.clustercomms:connected";
    var expected = true;
    var publishMatched = false;
    var bus = new Mock<IMessageBus>();
    bus.Setup(b => b.Publish(It.IsAny<string>(), It.IsAny<object>()))
       .Callback<string, object>((topic, payload) =>
       {
           publishMatched = topic == expectedTopic && MatchesConnectedPayload(payload);
       });
    var logger = new Mock<ILogger<SignalRConnectionExecutor>>();
    var executor = new SignalRConnectionExecutor(bus.Object, logger.Object, serviceProvider);

    // ACT
    await executor.ConnectAsync(samplePayload);
    var actual = publishMatched;

    // ASSERT
    Assert.Equal(expected, actual);
}
```

`MatchesConnectedPayload` is a helper that inspects the anonymous object for the expected `parameters` and `timestamp` values.

---

## 🌐 Provider Tests

### ✅ Integration Test: Simulated SignalR Events

- Inject a fake/mock `HubConnection` that triggers event handlers with known payloads
- Assert that message(s) are published into the bus correctly

### ✅ Unit Test: Payload Formation

Verify that incoming data transforms into the correct vocabulary payload structure (parameters + timestamp) before publishing.

---

## 🔁 MessageBus Tests

### ✅ Unit Test: Subscriber Invocation

- Register multiple handlers to a topic
- Publish a message
- Assert that all handlers were called exactly once

### ✅ Unit Test: Error Isolation

- One handler should throw
- Others should still receive the message
- No global crash should occur

---

## 📊 End-to-End Tests (Optional)

For fully integrated environments:

- Simulate `connect` command
- Assert SignalR connection is made
- Emit mock `clusterFound` from hub
- Assert bus messages are received and validated

These tests validate wiring between Executor → Provider → Bus → Subscriber.

---

## 📌 Notes

- Schema validation can be run offline in CI, or enforced during runtime message parsing
- Tests should cover happy paths and negative paths (malformed payloads, invalid events)
- Use in-memory or fake `IMessageBus` implementations to avoid external dependencies

---

## ✅ Summary

MFD components are modular and predictable—which means testable.  
A mix of schema validation, unit logic tests, and message flow assertions provides confidence without fragile mocks or full-stack simulation.
