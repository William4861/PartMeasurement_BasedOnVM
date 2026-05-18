using System;
using System.Collections.Generic;

namespace PartMeasurement.Models
{
    public class MeasurementResult
    {
        public string Id { get; set; } = Guid.NewGuid().ToString("N").Substring(0, 8);

        public DateTime MeasureTime { get; set; } = DateTime.Now;

        public string SolutionName { get; set; } = string.Empty;

        public string ImageName { get; set; } = string.Empty;

        public List<MeasureItem> Items { get; set; } = new List<MeasureItem>();

        public bool IsPassed { get; set; }

        public string ResultSummary
        {
            get
            {
                var sb = new System.Text.StringBuilder();
                foreach (var item in Items)
                {
                    sb.AppendLine($"{item.Name}: {item.Value:F4} {item.Unit}");
                }
                return sb.ToString().TrimEnd();
            }
        }
    }

    public class MeasureItem
    {
        public string Name { get; set; } = string.Empty;

        public double Value { get; set; }

        public double NominalValue { get; set; }

        public double UpperTolerance { get; set; }

        public double LowerTolerance { get; set; }

        public string Unit { get; set; } = "mm";

        public bool IsPassed
        {
            get
            {
                if (UpperTolerance == 0 && LowerTolerance == 0)
                    return true;
                return Value >= NominalValue - LowerTolerance &&
                       Value <= NominalValue + UpperTolerance;
            }
        }

        public string StatusText => IsPassed ? "OK" : "NG";

        public double Deviation => Value - NominalValue;
    }
}