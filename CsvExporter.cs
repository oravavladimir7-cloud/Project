using System.Globalization;
using System.Text;
using RepairDesk.Application.Dto;

namespace RepairDesk.Application.Exporting;

public static class CsvExporter
{
    public static byte[] WorkOrderToCsv(WorkOrderDetailsDto wo)
    {
        // Lihtne CSV (UTF-8) - detailraport
        var sb = new StringBuilder();
        sb.AppendLine("WorkOrderNumber;Title;Status;CreatedAt;CompletedAt");
        sb.AppendLine($"{Escape(wo.Number)};{Escape(wo.Title)};{wo.Status};{wo.CreatedAt:u};{wo.CompletedAt:u}");
        sb.AppendLine();
        sb.AppendLine("Items");
        sb.AppendLine("AssetTag;DisplayName;Note");
        foreach (var i in wo.Items)
            sb.AppendLine($"{Escape(i.AssetTag)};{Escape(i.DisplayName)};{Escape(i.Note)}");
        sb.AppendLine();
        sb.AppendLine("Technicians");
        sb.AppendLine("FullName");
        foreach (var t in wo.Technicians)
            sb.AppendLine($"{Escape(t.FullName)}");

        return Encoding.UTF8.GetBytes(sb.ToString());
    }

    private static string Escape(string value)
    {
        value ??= "";
        if (value.Contains(';') || value.Contains('"') || value.Contains('\n') || value.Contains('\r'))
            return $""{value.Replace("\"", "\"\"")}"";
        return value;
    }
}
