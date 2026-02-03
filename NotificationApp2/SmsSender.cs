public class SmsSender : ISmsSender
// Implementation av ISmsSender för att skicka SMS-meddelanden
{
    // Metod för att skicka ett SMS-meddelande
    public void Send(string phoneNumber, string message)
    {
        Console.WriteLine($"📱 SMS skickat till {phoneNumber}: {message}");
    }
}
