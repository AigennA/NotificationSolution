using NotificationApp;
using Xunit;

public class NotificationServiceTests
{
    
    [Fact]
    public void NotifyUser_SendsSmsWithCorrectDetails()
    {
        // Arrange förbereder testet
        var fakeSms = new FakeSmsSender();
        var service = new NotificationService(fakeSms);

        // Act - utför testet
        service.NotifyUser("0701234567", "Hej!");

        // Assert - verifierar resultatet
        // Kontrollera att ett meddelande har skickats
        Assert.Single(fakeSms.SentMessages);
        Assert.Equal("0701234567", fakeSms.SentMessages[0].Phone);
        Assert.Equal("Hej!", fakeSms.SentMessages[0].Message);
    }

    [Fact]
    // Test för att verifiera att undantag kastas vid tomt telefonnummer
    public void NotifyUser_ThrowsArgumentException_WhenPhoneNumberIsEmpty()
    {
        // Arrange förbereder testet
        var fakeSms = new FakeSmsSender();
        var service = new NotificationService(fakeSms);

        // Act & Assert - verifierar att undantag kastas
        Assert.Throws<ArgumentException>(() =>
            service.NotifyUser("", "Hej!")
        );
    }

    [Fact]
    // Test för att verifiera att undantag kastas vid tomt meddelande
    public void NotifyUser_ThrowsArgumentException_WhenMessageIsEmpty()
    {
        // Arrange förbereder testet
        var fakeSms = new FakeSmsSender();
        var service = new NotificationService(fakeSms);
        
        // Act & Assert - verifierar att undantag kastas
        Assert.Throws<ArgumentException>(() =>
            service.NotifyUser("0701234567", "")
        );
    }
}
