using Microsoft.Xrm.Sdk;

namespace spgsWebTools.XrmHelpers.Domain.Contracts
{
    public interface IReviewQuery
    {
        EntityCollection GetItemsPendingTaskAssignment();
    }
}