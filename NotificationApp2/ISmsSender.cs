public interface ISmsSender
// Gränssnitt för att skicka SMS-meddelanden
{
    void Send(string phoneNumber, string message);
}
