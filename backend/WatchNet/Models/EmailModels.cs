namespace WatchNet.Models;

public sealed record EmailRecipient(string Address, string Name);

public sealed record MessageContent(string Subject, string HtmlBody, string TextBody);

//pozostałe modele takie jak dto do wysyłki newsletterów
