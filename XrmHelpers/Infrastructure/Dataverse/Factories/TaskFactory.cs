using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Messages;

using spgsWebTools.XrmHelpers.Domain.Contracts;
using spgsWebTools.XrmHelpers.Domain.Enums;

using System.Text.Json;

namespace spgsWebTools.XrmHelpers.Infrastructure.Dataverse.Factories
{
    public class TaskFactory
    {
        private readonly IDataverseLogger _logger;
        private readonly IDataverseMapper<ReviewTaskDto> _dataverseMapper;
        public TaskFactory(
            IDataverseLoggerFactory loggerFactory,
            IDataverseMapper<ReviewTaskDto> dataverseMapper
        )
        {
            _logger = loggerFactory.Create<TaskFactory>();
            _dataverseMapper = dataverseMapper;
        }
        public void Build(
            TaskBaseDto baseDto,
            OrganizationRequestCollection organizationRequests,
            EntityReference owner,
            //EntityReference regarding,
            DateTime nextReviewDate
        )
        {
            try
            {
                // TODO: implement task priorities
                var nextDueDate = baseDto.CalculateNextDueDate(nextReviewDate);
                var regardingRef = new EntityReference(
                    baseDto.RegardingEntityLogicalName,
                    baseDto.EntityId
                );
                var taskDto = new ReviewTaskDto()
                {
                    Description = baseDto.TaskSummary,
                    Subject = baseDto.Subject,
                    Regarding = regardingRef,
                    TaskType = baseDto.TaskType,
                    Priority = TaskPriority.Medium,
                    DueDate = nextDueDate,
                    Owner = owner
                };

                var taskLog = JsonSerializer.Serialize(taskDto, new JsonSerializerOptions{WriteIndented = true});
                _logger.WriteLog($"taskLog: {taskLog}");

                var task = _dataverseMapper.MapToTarget(taskDto);

                var entityLog = JsonSerializer.Serialize(task, new JsonSerializerOptions{WriteIndented = true});
                _logger.WriteLog($"entityLog: {entityLog}");

                organizationRequests.Add(
                    new CreateRequest { Target = task }
                );

                _logger.WriteLog(
                    $"Created task request. " +
                    $"Subject='{taskDto.Subject}', " +
                    $"Owner='{owner.Id}', " +
                    $"DueDate='{taskDto.DueDate:yyyy-MM-dd}'"
                );
            }
            catch (Exception ex)
            {
                _logger.WriteLog($"Error constructing User Sync Event: ", ex);
                throw;
            }
        }
    }
}