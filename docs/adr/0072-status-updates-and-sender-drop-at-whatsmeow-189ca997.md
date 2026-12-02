# 0072. At whatsmeow 189ca997 no status update is delivered, and a sender-dropped message says so, protocol 3

- Status: Accepted, 2026-12-02
- Date: 2026-12-02
- Evidence: whatsmeow at `c88388f983b4` and `189ca997a8a8` (lines below), tulir/whatsmeow#1323 and #1355, the PR 220 bump report, and the tests named below
- Amends: ARCHITECTURE §1 (status updates), §14 (the pin), the media and external-mode guides

## Context

The weekly bump (PR 220, ADR 0043) moves whatsmeow from `c88388f983b4` to `189ca997a8a8`.
Two of its changes reach what the client sees.

**Status stanzas.**
At `c88388f983b4` a `status` stanza went to `handleUnencryptedMessage`, which acked and dropped one whose sender is not a newsletter [observed: source, message.go:71-86 there].
At `189ca997a8a8` it goes to `handleEncryptedMessage`, so a status in one is decrypted and dispatched as an `events.Message`, or an `UndecryptableMessage` when that fails, in `status@broadcast` [observed: source, client.go:323; commit `06b1c299bba3`, which closes tulir/whatsmeow#1323 and #1355].
WhatsApp sends most contacts' statuses in `status` stanzas and some in `message` stanzas: one account logged 29 of the first and 3 of the second from `status@broadcast` in 24 hours, and another saw 36 of 160 statuses missing, all from Android phones [observed: tulir/whatsmeow#1323 and #1355; not measured here].
The sidecar recorded every one that came as a `message` stanza: the Events mapper had no check on the chat [observed: `sidecar/internal/events/mapping.go` at main], and the samples' tests delivered a status and saw the handler get it [observed: `EchoBotTests`, `EchoConsoleTests` at main].
That was against what this repository says: status updates are a non-goal (§1), the delivery guide says they "are not delivered at all", a status update's receipt is not recorded (`messaging.Receipt`), and history counts statuses as skipped (§7.7).

**Unavailable types.**
At `189ca997a8a8` whatsmeow names a second unavailable type, `sender_drop`, and asks the phone for neither it nor a view-once; at `c88388f983b4` it asked the phone for every unavailable message [observed: source, message.go:318-320 and types/events/events.go:290-294 at the new pin, message.go:333-336 at the old].
What makes a sender drop a message is [unknown].
The contract had `UNAVAILABLE_TYPE_VIEW_ONCE` only, so a sender-dropped message reached the client as `Unknown`, which reads as "a copy may still come" [observed: `events.unavailableType`, `UnavailableType.Unknown`'s doc].

## Decision

- **The Events slice records no message and no undecryptable message in `status@broadcast`.** whatsmeow answers it, as any event the sidecar does not record (ADR 0057).
  The check sits in `events.toEvent`, beside the History slice's own skip and `messaging.Receipt`'s.
- **The samples keep their skip of a chat on the `broadcast` server**, now for a broadcast list's message: whatsmeow sets a received broadcast list message's chat to the list (message.go:82-84), and a send to one fails, in the sidecar (`messaging.recipient`, a chat on the `broadcast` server is "not a user or a group") and in whatsmeow (`ErrBroadcastListUnsupported`, broadcast.go:21-24) [observed: source].
  Their tests deliver a broadcast list's message instead of a status.
- **`UNAVAILABLE_TYPE_SENDER_DROP` (2)** joins `UnavailableType`, and `Whatsmeow.Events.UnavailableType.SenderDrop` the public enum.
  `protocol` becomes 3 (ADR 0015); `MinProtocol` stays 1 and `MaxProtocol` becomes 3, so an external sidecar of protocol 1 or 2 still connects, and reports a sender-dropped message as `Unknown`, as before.
- The view-once docs (the enum, `UndecryptableMessageReceived`, the media guide) say whatsmeow does not ask the phone for it, so no copy that decrypts is expected [inferred: message.go:318-320; no live run].

## Consequences

- An app that read live statuses from `MessageReceived` gets none; there was no supported way to, and the guides said so.
- A status whose handler failed no longer withholds its ack: none reaches a handler.
- Tests: `TestAStatusUpdateIsNotRecorded` and `TestAViewOnceMessageAndAnUnavailableOneSayWhatTheyAre` in `internal/events`; the FullCycles `EventTests.AStatusUpdate_IsNotDeliveredAndIsStillAnswered` and `MediaMessageTests.Receive_AMessageArrivingUnavailable_IsUndecryptableMarkedWithItsType`; the protocol checks in `sidecar_test.go`, `SidecarBinaries`, `ExternalTests`, `SidecarTests` and AotSmoke.
- No live run has seen a `status` stanza or a `sender_drop` at this pin; both rest on the source and the upstream reports.
