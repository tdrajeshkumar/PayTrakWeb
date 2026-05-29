using System.Globalization;
using System.IO.Compression;
using System.Net;
using System.Text;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using PayTrakWeb.Business.Execution.Output.Abstractions;
using PayTrakWeb.Business.Execution.Output.Enums;
using PayTrakWeb.Business.Execution.Output.Models;
using PayTrakWeb.Common.Exceptions;

namespace PayTrakWeb.Business.Execution.Output.Services;

public sealed class DocumentExecutionService : IDocumentExecutionService
{
    public Task<DocumentExecutionResult> ExecuteAsync(
        DocumentExecutionRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (string.IsNullOrWhiteSpace(request.Title))
        {
            throw new AppException("Document title is required.");
        }

        if (request.Columns.Count == 0)
        {
            throw new AppException("At least one document column is required.");
        }

        var format = ResolveFormat(request);
        var fileName = BuildFileName(request.BaseFileName, format);

        return Task.FromResult(format switch
        {
            DocumentRenderFormat.Html => BuildHtmlResult(request, fileName),
            DocumentRenderFormat.Pdf => BuildPdfResult(request, fileName),
            DocumentRenderFormat.Excel => BuildExcelResult(request, fileName),
            _ => throw new AppException($"Render format '{format}' is not supported.")
        });
    }

    public Task<DocumentExecutionResult> CreatePackageAsync(
        DocumentPackageRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (request.Items.Count == 0)
        {
            throw new AppException("At least one document is required to create a package.");
        }

        using var memoryStream = new MemoryStream();
        using (var archive = new ZipArchive(memoryStream, ZipArchiveMode.Create, leaveOpen: true))
        {
            foreach (var item in request.Items)
            {
                var entry = archive.CreateEntry(item.FileName, CompressionLevel.Fastest);
                using var entryStream = entry.Open();
                entryStream.Write(item.Content, 0, item.Content.Length);
            }
        }

        return Task.FromResult(new DocumentExecutionResult
        {
            FileName = SanitizeFileName(request.PackageFileName, ".zip"),
            ContentType = "application/zip",
            Content = memoryStream.ToArray(),
            RenderFormat = DocumentRenderFormat.Zip,
            DeliveryKind = DocumentDeliveryKind.Download
        });
    }

    private static DocumentRenderFormat ResolveFormat(DocumentExecutionRequest request)
    {
        if (request.RenderFormat != DocumentRenderFormat.Auto)
        {
            return request.RenderFormat;
        }

        return request.DeliveryKind switch
        {
            DocumentDeliveryKind.Preview => DocumentRenderFormat.Html,
            DocumentDeliveryKind.Download when string.Equals(request.Definition.ExportStrategy, "DirectDownload", StringComparison.OrdinalIgnoreCase)
                => DocumentRenderFormat.Excel,
            DocumentDeliveryKind.Download => DocumentRenderFormat.Pdf,
            DocumentDeliveryKind.Attachment => DocumentRenderFormat.Pdf,
            _ => DocumentRenderFormat.Pdf
        };
    }

    private static DocumentExecutionResult BuildHtmlResult(DocumentExecutionRequest request, string fileName)
    {
        var html = BuildPreviewHtml(request);
        return new DocumentExecutionResult
        {
            FileName = fileName,
            ContentType = "text/html; charset=utf-8",
            Content = Encoding.UTF8.GetBytes(html),
            PreviewHtml = html,
            RenderFormat = DocumentRenderFormat.Html,
            DeliveryKind = request.DeliveryKind
        };
    }

    private static DocumentExecutionResult BuildPdfResult(DocumentExecutionRequest request, string fileName)
    {
        var lines = BuildPdfLines(request);
        return new DocumentExecutionResult
        {
            FileName = fileName,
            ContentType = "application/pdf",
            Content = BuildSimplePdf(lines),
            RenderFormat = DocumentRenderFormat.Pdf,
            DeliveryKind = request.DeliveryKind
        };
    }

    private static DocumentExecutionResult BuildExcelResult(DocumentExecutionRequest request, string fileName)
    {
        using var workbook = new XSSFWorkbook();
        var sheet = workbook.CreateSheet("Output");

        var rowIndex = 0;
        var titleRow = sheet.CreateRow(rowIndex++);
        titleRow.CreateCell(0).SetCellValue(request.Title);

        foreach (var pair in request.Metadata)
        {
            var metadataRow = sheet.CreateRow(rowIndex++);
            metadataRow.CreateCell(0).SetCellValue(pair.Key);
            metadataRow.CreateCell(1).SetCellValue(pair.Value);
        }

        rowIndex++;

        var orderedColumns = request.Columns.OrderBy(column => column.DisplayOrder).ToList();
        var headerRow = sheet.CreateRow(rowIndex++);
        for (var i = 0; i < orderedColumns.Count; i++)
        {
            headerRow.CreateCell(i).SetCellValue(orderedColumns[i].HeaderText);
        }

        foreach (var row in request.Rows)
        {
            var sheetRow = sheet.CreateRow(rowIndex++);
            for (var i = 0; i < orderedColumns.Count; i++)
            {
                var column = orderedColumns[i];
                sheetRow.CreateCell(i).SetCellValue(row.TryGetValue(column.Key, out var value) ? value : string.Empty);
            }
        }

        for (var i = 0; i < orderedColumns.Count; i++)
        {
            TryAutoSizeColumn(sheet, i);
        }

        using var stream = new MemoryStream();
        workbook.Write(stream, leaveOpen: true);

        return new DocumentExecutionResult
        {
            FileName = fileName,
            ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            Content = stream.ToArray(),
            RenderFormat = DocumentRenderFormat.Excel,
            DeliveryKind = request.DeliveryKind
        };
    }

    private static string BuildPreviewHtml(DocumentExecutionRequest request)
    {
        var orderedColumns = request.Columns.OrderBy(column => column.DisplayOrder).ToList();
        var builder = new StringBuilder();
        builder.AppendLine("<!DOCTYPE html>");
        builder.AppendLine("<html><head><meta charset=\"utf-8\" />");
        builder.AppendLine("<title>" + WebUtility.HtmlEncode(request.Title) + "</title>");
        builder.AppendLine("<style>");
        builder.AppendLine("body{font-family:Segoe UI,Arial,sans-serif;margin:24px;color:#20242b;background:#faf8f3;}");
        builder.AppendLine("h1{margin:0 0 12px;font-size:24px;} .meta{margin:0 0 18px;padding:12px 16px;background:#fff;border:1px solid #d9d2c3;border-radius:10px;}");
        builder.AppendLine("table{width:100%;border-collapse:collapse;background:#fff;border:1px solid #d9d2c3;} th,td{padding:10px 12px;border-bottom:1px solid #ece4d6;text-align:left;font-size:13px;}");
        builder.AppendLine("th{background:#f1e7d6;font-weight:600;} tr:nth-child(even) td{background:#fcfaf6;}");
        builder.AppendLine("</style></head><body>");
        builder.AppendLine($"<h1>{WebUtility.HtmlEncode(request.Title)}</h1>");
        builder.AppendLine("<div class=\"meta\">");
        builder.AppendLine($"<div><strong>Workspace:</strong> {WebUtility.HtmlEncode(request.Context.WorkspaceName)}</div>");
        builder.AppendLine($"<div><strong>Execution Mode:</strong> {WebUtility.HtmlEncode(request.Context.ExecutionMode.ToString())}</div>");
        if (request.Context.PayGroupId.HasValue)
        {
            builder.AppendLine($"<div><strong>Pay Group Id:</strong> {request.Context.PayGroupId.Value}</div>");
        }

        if (request.Context.WagePeriod.FromDate.HasValue || request.Context.WagePeriod.ToDate.HasValue)
        {
            builder.AppendLine($"<div><strong>Period:</strong> {FormatDate(request.Context.WagePeriod.FromDate)} to {FormatDate(request.Context.WagePeriod.ToDate)}</div>");
        }

        foreach (var item in request.Metadata)
        {
            builder.AppendLine($"<div><strong>{WebUtility.HtmlEncode(item.Key)}:</strong> {WebUtility.HtmlEncode(item.Value)}</div>");
        }
        builder.AppendLine("</div>");

        builder.AppendLine("<table><thead><tr>");
        foreach (var column in orderedColumns)
        {
            builder.AppendLine($"<th>{WebUtility.HtmlEncode(column.HeaderText)}</th>");
        }
        builder.AppendLine("</tr></thead><tbody>");
        foreach (var row in request.Rows)
        {
            builder.AppendLine("<tr>");
            foreach (var column in orderedColumns)
            {
                var value = row.TryGetValue(column.Key, out var cellValue) ? cellValue : string.Empty;
                builder.AppendLine($"<td>{WebUtility.HtmlEncode(value)}</td>");
            }
            builder.AppendLine("</tr>");
        }
        builder.AppendLine("</tbody></table></body></html>");
        return builder.ToString();
    }

    private static IReadOnlyList<string> BuildPdfLines(DocumentExecutionRequest request)
    {
        var orderedColumns = request.Columns.OrderBy(column => column.DisplayOrder).ToList();
        var lines = new List<string>
        {
            request.Title,
            $"Workspace: {request.Context.WorkspaceName}",
            $"Execution: {request.Context.ExecutionMode}"
        };

        if (request.Context.PayGroupId.HasValue)
        {
            lines.Add($"Pay Group Id: {request.Context.PayGroupId.Value}");
        }

        if (request.Context.WagePeriod.FromDate.HasValue || request.Context.WagePeriod.ToDate.HasValue)
        {
            lines.Add($"Period: {FormatDate(request.Context.WagePeriod.FromDate)} to {FormatDate(request.Context.WagePeriod.ToDate)}");
        }

        foreach (var item in request.Metadata)
        {
            lines.Add($"{item.Key}: {item.Value}");
        }

        lines.Add(string.Join(" | ", orderedColumns.Select(column => column.HeaderText)));
        lines.Add(new string('-', 90));

        foreach (var row in request.Rows)
        {
            lines.Add(string.Join(" | ", orderedColumns.Select(column => row.TryGetValue(column.Key, out var value) ? value : string.Empty)));
        }

        return lines;
    }

    private static byte[] BuildSimplePdf(IReadOnlyList<string> lines)
    {
        var streamBuilder = new StringBuilder();
        streamBuilder.AppendLine("BT");
        streamBuilder.AppendLine("/F1 11 Tf");
        streamBuilder.AppendLine("50 790 Td");
        foreach (var line in lines.Take(55))
        {
            streamBuilder.AppendLine($"({EscapePdfText(line)}) Tj");
            streamBuilder.AppendLine("0 -14 Td");
        }
        streamBuilder.AppendLine("ET");

        var streamText = streamBuilder.ToString();
        var objects = new List<string>
        {
            "1 0 obj << /Type /Catalog /Pages 2 0 R >> endobj",
            "2 0 obj << /Type /Pages /Kids [3 0 R] /Count 1 >> endobj",
            "3 0 obj << /Type /Page /Parent 2 0 R /MediaBox [0 0 595 842] /Resources << /Font << /F1 4 0 R >> >> /Contents 5 0 R >> endobj",
            "4 0 obj << /Type /Font /Subtype /Type1 /BaseFont /Helvetica >> endobj",
            $"5 0 obj << /Length {Encoding.ASCII.GetByteCount(streamText)} >> stream\n{streamText}endstream\nendobj"
        };

        using var memoryStream = new MemoryStream();
        using var writer = new StreamWriter(memoryStream, Encoding.ASCII, leaveOpen: true);
        writer.Write("%PDF-1.4\n");
        writer.Flush();

        var offsets = new List<long> { 0 };
        foreach (var obj in objects)
        {
            offsets.Add(memoryStream.Position);
            writer.Write(obj);
            writer.Write('\n');
            writer.Flush();
        }

        var xrefPosition = memoryStream.Position;
        writer.Write($"xref\n0 {objects.Count + 1}\n");
        writer.Write("0000000000 65535 f \n");
        foreach (var offset in offsets.Skip(1))
        {
            writer.Write($"{offset:D10} 00000 n \n");
        }

        writer.Write($"trailer << /Size {objects.Count + 1} /Root 1 0 R >>\n");
        writer.Write($"startxref\n{xrefPosition}\n%%EOF");
        writer.Flush();
        return memoryStream.ToArray();
    }

    private static string BuildFileName(string baseFileName, DocumentRenderFormat format)
    {
        var extension = format switch
        {
            DocumentRenderFormat.Html => ".html",
            DocumentRenderFormat.Pdf => ".pdf",
            DocumentRenderFormat.Excel => ".xlsx",
            DocumentRenderFormat.Zip => ".zip",
            _ => ".bin"
        };

        return SanitizeFileName(baseFileName, extension);
    }

    private static string SanitizeFileName(string baseFileName, string extension)
    {
        var safeName = string.IsNullOrWhiteSpace(baseFileName) ? "document-output" : baseFileName.Trim();
        foreach (var invalid in Path.GetInvalidFileNameChars())
        {
            safeName = safeName.Replace(invalid, '-');
        }

        return safeName.EndsWith(extension, StringComparison.OrdinalIgnoreCase)
            ? safeName
            : safeName + extension;
    }

    private static string FormatDate(DateTime? value)
    {
        return value?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) ?? string.Empty;
    }

    private static string EscapePdfText(string value)
    {
        return value
            .Replace("\\", "\\\\", StringComparison.Ordinal)
            .Replace("(", "\\(", StringComparison.Ordinal)
            .Replace(")", "\\)", StringComparison.Ordinal);
    }

    private static void TryAutoSizeColumn(ISheet sheet, int columnIndex)
    {
        try
        {
            sheet.AutoSizeColumn(columnIndex);
        }
        catch (FileNotFoundException)
        {
            sheet.SetColumnWidth(columnIndex, 20 * 256);
        }
        catch (TypeLoadException)
        {
            sheet.SetColumnWidth(columnIndex, 20 * 256);
        }
    }
}
