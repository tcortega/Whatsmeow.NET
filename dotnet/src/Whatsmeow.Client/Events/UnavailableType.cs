namespace Whatsmeow.Events;

/// <summary>Why WhatsApp sent this device no ciphertext for a message.</summary>
public enum UnavailableType
{
	/// <summary>WhatsApp named no reason, or one this version does not know. A copy that decrypts may still come.</summary>
	Unknown,

	/// <summary>A view-once message. whatsmeow does not ask the phone for it, so no copy that decrypts is expected.</summary>
	ViewOnce,

	/// <summary>
	/// A message its sender dropped. whatsmeow does not ask the phone for it either; what makes a sender drop one is
	/// not known. An external sidecar older than protocol 3 reports it as <see cref="Unknown"/>.
	/// </summary>
	SenderDrop,
}
