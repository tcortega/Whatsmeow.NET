namespace Whatsmeow.Events;

/// <summary>
/// A message that failed to decrypt. whatsmeow asks the sender and the account's phone for it again; a copy that
/// decrypts comes later as a <see cref="MessageReceived"/> with the same <see cref="Id"/>, so this is the moment to
/// show "waiting for this message". A view-once message can come as content with <see cref="ImageContent.IsViewOnce"/>,
/// or as one that is <see cref="Unavailable"/> with <see cref="UnavailableType.ViewOnce"/>. whatsmeow does not ask the
/// phone for an unavailable view-once or <see cref="UnavailableType.SenderDrop"/> one, so no copy that decrypts is
/// expected; showing that a view-once can be opened on the phone fits.
/// </summary>
public sealed record UndecryptableMessageReceived : WhatsAppEvent
{
	/// <summary>The WhatsApp message id.</summary>
	public required MessageId Id { get; init; }

	/// <summary>Who and where.</summary>
	public required MessageSource Source { get; init; }

	/// <summary>The sender's push name; null when WhatsApp sent none.</summary>
	public required string? PushName { get; init; }

	/// <summary>The message's WhatsApp timestamp.</summary>
	public required DateTimeOffset Timestamp { get; init; }

	/// <summary>True when the sender asked not to show a "waiting for this message" placeholder.</summary>
	public required bool HidePlaceholder { get; init; }

	/// <summary>
	/// Null when a ciphertext came for this device and did not decrypt. Otherwise WhatsApp sent this device none, and
	/// this is why. Such a message is best effort: whatsmeow acknowledges it once the sidecar recorded it, and whether
	/// WhatsApp sends it again after a failed recording is not measured.
	/// </summary>
	public UnavailableType? Unavailable { get; init; }
}
