public class NotificationService
{
    // Fält för att hålla referensen till SMS-sändaren
    private readonly ISmsSender _smsSender;


    // Konstruktor som tar emot en ISmsSender-implementation
    public NotificationService(ISmsSender smsSender)
    {
        _smsSender = smsSender ?? throw new ArgumentNullException(nameof(smsSender));
    }

    // Metod för att skicka ett SMS-meddelande
    public void NotifyUser(string phoneNumber, string message)
    {
        // Enkel validering av indata -bonus tester
        if (string.IsNullOrWhiteSpace(phoneNumber))
            throw new ArgumentException("Telefonnummer krävs");

        // Kontrollera att meddelandet inte är tomt
        if (string.IsNullOrWhiteSpace(message))
            throw new ArgumentException("Meddelande krävs");
        // Använd SMS-sändaren för att skicka meddelandet
        _smsSender.Send(phoneNumber, message);
    }
}
