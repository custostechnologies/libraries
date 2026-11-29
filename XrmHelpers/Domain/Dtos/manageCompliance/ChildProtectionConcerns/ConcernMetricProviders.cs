using spgsWebTools.XrmHelpers.Domain.Dtos;
using spgsWebTools.XrmHelpers.Domain.Enums;
using spgsWebTools.XrmHelpers.Shared.Utilities;

namespace spgsWebTools.XrmHelpers.Domain.Contracts
{
    public sealed class ConcernStudentTypeMetricProvider<TDto> : IDigestMetricProvider<TDto> where TDto: ChildProtectionConcernDto
    {
        public List<DigestMetric> BuildMetric(IReadOnlyCollection<TDto> records)
        {
            var grouped = records
                .GroupBy(record => record.StudentType)
                .ToList();

            List<DigestMetric> metrics = new ();

            foreach (var group in grouped)
            {
                metrics.Add(new DigestMetric
                {
                    Label = $"Total for `{EnumExtensions.GetDescription(group.Key)}`",
                    Value = group.Count().ToString()
                });
            }

            return metrics;
        }
    }
}