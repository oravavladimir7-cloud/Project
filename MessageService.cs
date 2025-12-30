using System.Windows;

namespace RepairDesk.UI.Services;

public sealed class MessageService : IMessageService
{
    public void Info(string message) => MessageBox.Show(message, "Info", MessageBoxButton.OK, MessageBoxImage.Information);

    public void Error(string userMessage) => MessageBox.Show(userMessage, "Viga", MessageBoxButton.OK, MessageBoxImage.Error);
}
