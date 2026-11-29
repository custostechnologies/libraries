using spgsWebTools.XrmHelpers.Domain.Dtos;
using spgsWebTools.XrmHelpers.Domain.Enums;

namespace spgsWebTools.XrmHelpers.Domain.Contracts
{
    public interface INotificationMapper<TDto>
    {
        Guid CreateNotification(
            TDto dto,
            OperationType type, 
            string recipientEmail, 
            string recipientName,
            string cc,
            IReadOnlyDictionary<string, string?>? customTags = null
        );
        Guid CreateSummaryNotification(
            IReadOnlyCollection<TDto> dtos,
            OperationType type, 
            string recipientEmail, 
            string recipientName,
            string cc,
            string? metricsTableHtml,
            IReadOnlyDictionary<string, string?>? customTags = null
        );
        (
            string html, 
            NotificationRequestDto request
        ) Render(
            NotificationContext context, 
            OperationType type, 
            string recipientEmail, 
            string recipientName,
            IReadOnlyDictionary<string, string?>? customTags = null
        );
    }
}