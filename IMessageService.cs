namespace RepairDesk.UI.Services;

public interface IMessageService
{
    void Info(string message);
    void Error(string userMessage);
}
