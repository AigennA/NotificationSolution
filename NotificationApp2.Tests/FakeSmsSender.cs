using NotificationApp;

public class FakeSmsSender : ISmsSender
// Falsk implementation av ISmsSender för teständamål
{
    // Lista för att lagra skickade meddelanden
    public List<(string Phone, string Message)> SentMessages { get; } = new();

    // Metod för att "skicka" ett SMS-meddelande genom att lagra det i listan
    public void Send(string phoneNumber, string message)
    // Lägg till meddelandet i listan istället för att skicka det
    {
        SentMessages.Add((phoneNumber, message));
    }
}
