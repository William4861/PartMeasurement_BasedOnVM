using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using PartMeasurement.Models;

namespace PartMeasurement.Services
{
    public class ExportService
    {
        public void ExportToCsv(string filePath, List<MeasurementResult> results)
        {
            var sb = new StringBuilder();

            sb.AppendLine("序号,测量时间,方案名称,图片名称,判定结果");

            for (int i = 0; i < results.Count; i++)
            {
                var r = results[i];
                sb.AppendLine($"{i + 1},{r.MeasureTime:yyyy-MM-dd HH:mm:ss},{EscapeCsv(r.SolutionName)},{EscapeCsv(r.ImageName)},{(r.IsPassed ? "OK" : "NG")}");
            }

            sb.AppendLine();
            sb.AppendLine("详细测量数据");
            sb.AppendLine();

            foreach (var r in results)
            {
                sb.AppendLine($"--- {r.MeasureTime:yyyy-MM-dd HH:mm:ss} | {r.SolutionName} ---");
                foreach (var item in r.Items)
                {
                    sb.AppendLine($"{item.Name},{item.Value:F4},{item.NominalValue:F4},{item.UpperTolerance:F4},{item.LowerTolerance:F4},{item.Unit},{item.StatusText},{item.Deviation:F4}");
                }
                sb.AppendLine();
            }

            File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);
        }

        public void ExportToTxt(string filePath, List<MeasurementResult> results)
        {
            var sb = new StringBuilder();
            sb.AppendLine("========================================");
            sb.AppendLine("    精密零件尺寸测量报告");
            sb.AppendLine("========================================");
            sb.AppendLine($"导出时间: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            sb.AppendLine($"记录数量: {results.Count}");
            sb.AppendLine("========================================");
            sb.AppendLine();

            foreach (var r in results)
            {
                sb.AppendLine($"序号: {results.IndexOf(r) + 1}");
                sb.AppendLine($"测量时间: {r.MeasureTime:yyyy-MM-dd HH:mm:ss}");
                sb.AppendLine($"方案名称: {r.SolutionName}");
                sb.AppendLine($"图片名称: {r.ImageName}");
                sb.AppendLine($"判定结果: {(r.IsPassed ? "合格 (OK)" : "不合格 (NG)")}");
                sb.AppendLine("--- 测量项 ---");
                sb.AppendLine($"{"名称",-16} {"测量值",-12} {"标称值",-12} {"偏差",-12} {"判定",-6}");
                sb.AppendLine(new string('-', 60));

                foreach (var item in r.Items)
                {
                    sb.AppendLine($"{item.Name,-16} {item.Value,10:F4}  {item.NominalValue,10:F4}  {item.Deviation,10:F4}  {item.StatusText,-6}");
                }
                sb.AppendLine();
            }

            File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);
        }

        private string EscapeCsv(string field)
        {
            if (string.IsNullOrEmpty(field))
                return string.Empty;
            if (field.Contains(",") || field.Contains("\"") || field.Contains("\n"))
                return $"\"{field.Replace("\"", "\"\"")}\"";
            return field;
        }
    }
}