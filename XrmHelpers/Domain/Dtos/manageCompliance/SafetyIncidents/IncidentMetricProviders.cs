using spgsWebTools.XrmHelpers.Domain.Dtos;
using spgsWebTools.XrmHelpers.Domain.Enums;
using spgsWebTools.XrmHelpers.Shared.Utilities;

namespace spgsWebTools.XrmHelpers.Domain.Contracts
{
    public sealed class IncidentTypeMetricProvider<TDto> : IDigestMetricProvider<TDto> where TDto : SafetyIncidentDto
    {
        public List<DigestMetric> BuildMetric(IReadOnlyCollection<TDto> records)
        {
            List<DigestMetric> metrics = new List<DigestMetric>();
            var groups = records
                .GroupBy(dto => dto.IncidentType)
                .ToList();

            foreach (var group in groups)
            {
                metrics.Add(
                    new DigestMetric
                    {
                        Label = $"Total for '{EnumExtensions.GetDescription(group.Key)}'",
                        Value = group.Count().ToString()
                    }
                );
            }

            return metrics;
        }
    }
    public sealed class PersonTypeMetricProvider<TDto> : IDigestMetricProvider<TDto> where TDto : SafetyIncidentDto
    {
        public List<DigestMetric> BuildMetric(IReadOnlyCollection<TDto> records)
        {
            List<DigestMetric> metrics = new List<DigestMetric>();
            var groups = records
                .GroupBy(dto => dto.WhoWasInjured)
                .ToList();

            foreach (var group in groups)
            {
                metrics.Add(
                    new DigestMetric
                    {
                        Label = $"Total for '{EnumExtensions.GetDescription(group.Key)}'",
                        Value = group.Count().ToString()
                    }
                );
            }

            return metrics;
        }
    }
}