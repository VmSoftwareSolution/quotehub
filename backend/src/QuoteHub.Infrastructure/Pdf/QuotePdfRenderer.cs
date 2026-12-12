using System.Globalization;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using QuoteHub.Application.Interfaces;
using QuoteHub.Domain.Enums;

namespace QuoteHub.Infrastructure.Pdf;

internal sealed class QuotePdfRenderer : IQuotePdfRenderer
{
    private const string _supportDocumentNotice =
        "Documento soporte de operaciones con personas naturales no obligadas a facturar " +
        "(Art. 616-2 y Par. 3 Art. 437 del Estatuto Tributario; Art. 1.6.1.4.2 del Decreto 1625 de 2016)";

    private const string _withoutDeductions =
        "NO he tomado ni tomaré costos o deducciones asociados a las rentas de trabajo / honorarios percibidos " +
        "(solicito aplicar la tabla de retención del Art. 383 E.T. cuando proceda legalmente).";

    private const string _withDeductions =
        "SÍ tomaré costos y deducciones procedentes asociados a mi actividad económica en renta " +
        "(aplica tarifa general de retención en la fuente por honorarios o servicios).";

    private const string _accent = "#1E3A8A";
    private const string _muted = "#475569";
    private const string _border = "#CBD5E1";
    private const string _shade = "#F1F5F9";

    private static readonly CultureInfo _colombia = new("es-CO");

    private static readonly ImageGenerationSettings _previewSettings = new() { ImageFormat = ImageFormat.Png, RasterDpi = 110 };

    public byte[] Render(QuotePdfContent content) => Compose(content).GeneratePdf();

    public IReadOnlyList<byte[]> RenderPages(QuotePdfContent content) => Compose(content).GenerateImages(_previewSettings).ToList();

    private static Document Compose(QuotePdfContent content) =>
        Document.Create(document => document.Page(page =>
        {
            page.Size(PageSizes.Letter);
            page.MarginHorizontal(1.8f, Unit.Centimetre);
            page.MarginVertical(1.4f, Unit.Centimetre);
            page.DefaultTextStyle(text => text.FontSize(9).FontColor(Colors.Black));

            if (content.IsDraft)
            {
                page.Background().AlignCenter().AlignMiddle().Rotate(-35)
                    .Text("BORRADOR").FontSize(80).Bold().FontColor("#EEF2F7");
            }

            page.Header().Element(header => ComposeHeader(header, content));
            page.Content().PaddingTop(8).Column(column => ComposeBody(column, content));
            page.Footer().AlignRight().Text(text =>
            {
                text.DefaultTextStyle(style => style.FontSize(8).FontColor(_muted));
                text.Span("Página ");
                text.CurrentPageNumber();
                text.Span(" de ");
                text.TotalPages();
            });
        }));

    private static void ComposeHeader(IContainer container, QuotePdfContent content) =>
        container.BorderBottom(1.5f).BorderColor(_accent).PaddingBottom(8).Column(column =>
        {
            column.Item().AlignCenter().Text($"CUENTA DE COBRO N.º {content.Number}").FontSize(16).Bold().FontColor(_accent);
            if (content.IsNaturalPerson)
            {
                column.Item().PaddingTop(3).AlignCenter().Text(_supportDocumentNotice).FontSize(7.5f).Italic().FontColor(_muted);
            }
        });

    private static void ComposeBody(ColumnDescriptor column, QuotePdfContent content)
    {
        column.Spacing(9);

        column.Item().Element(c => Section(c, "1. LUGAR, FECHA Y DATOS DEL CONTRATANTE (PAGADOR)", table =>
        {
            Row(table, "Ciudad y fecha de emisión:", $"{content.IssueCity}, {LongDate(content.IssueDate)}");
            Row(table, "Señores (razón social / nombre):", content.Client.Name);
            Row(table, "NIT / C.C.:", content.Client.Document);
            Row(table, "Dirección y ciudad:", content.Client.Address ?? string.Empty);
            if (content.ClientContact is { } contact)
            {
                Row(table, "Contacto de tesorería / facturación:", contact);
            }
        }));

        column.Item().Element(c => Section(c, "2. DATOS DEL BENEFICIARIO (PRESTADOR DEL SERVICIO)", table =>
        {
            Row(table, "Debe a (nombre completo):", content.Issuer.Name.ToUpper(_colombia), bold: true);
            Row(table, "Documento de identidad:", content.Issuer.Document);
            Row(table, "Actividades económicas (RUT):", content.Profile.EconomicActivities);
            Row(table, "Calidad tributaria:", content.Profile.TaxRegime);
            Row(table, "Dirección de notificación:", content.Issuer.Address ?? string.Empty);
            Row(table, "Teléfono y correo electrónico:", $"Cel: {content.Profile.Phone}  —  Correo: {content.Profile.Email}");
        }));

        column.Item().Element(c => ComposeAmount(c, content));

        column.Item().Element(c => Section(c, "4. DATOS BANCARIOS PARA CONSIGNACIÓN O TRANSFERENCIA", table =>
        {
            Row(table, "Entidad financiera:", content.Profile.BankName.ToUpper(_colombia));
            Row(table, "Tipo de cuenta:", content.Profile.BankAccountType == BankAccountType.Ahorros ? "Cuenta de Ahorros" : "Cuenta Corriente");
            Row(table, "Número de cuenta:", content.Profile.BankAccountNumber, bold: true);
            Row(table, "Titular de la cuenta:", $"{content.Issuer.Name} — {content.Issuer.Document}");
        }));

        column.Item().Element(c => ComposeDeclarations(c, content));
        column.Item().Element(c => ComposeSignature(c, content));
    }

    private static void ComposeAmount(IContainer container, QuotePdfContent content) =>
        container.Column(column =>
        {
            column.Item().Element(SectionTitle).Text("3. VALOR Y CONCEPTO DEL COBRO");
            column.Item().Border(1).BorderColor(_accent).Background(_shade).Padding(8).Column(box =>
            {
                box.Item().Text("VALOR TOTAL DE LA PRESENTE CUENTA DE COBRO").FontSize(8).Bold().FontColor(_muted);
                box.Item().PaddingTop(2).Text(text =>
                {
                    text.Span("LA SUMA TOTAL DE:  ").Bold();
                    text.Span($"$ {Money(content.Amount)} COP").FontSize(13).Bold().FontColor(_accent);
                });
                box.Item().PaddingTop(2).Text(text =>
                {
                    text.Span("Son: ").Bold();
                    text.Span(content.AmountInWords);
                });
            });
            column.Item().PaddingTop(6).Text("POR CONCEPTO DE:").Bold();
            column.Item().PaddingTop(2).Text(content.Description).LineHeight(1.3f);

            var reference = ReferenceLine(content);
            if (reference is not null)
            {
                column.Item().PaddingTop(4).Text(reference).FontColor(_muted);
            }
        });

    private static void ComposeDeclarations(IContainer container, QuotePdfContent content) =>
        container.Column(column =>
        {
            column.Item().Element(SectionTitle)
                .Text($"5. DECLARACIONES LEGALES, TRIBUTARIAS Y DE SEGURIDAD SOCIAL (AÑO GRAVABLE {content.IssueDate.Year})");
            column.Item().Text("Declaro bajo la gravedad del juramento que:").Italic();

            var paragraphs = Paragraphs(content.Profile.Declarations);
            for (var index = 0; index < paragraphs.Count; index++)
            {
                var number = $"5.{index + 1}. ";
                var paragraph = paragraphs[index];
                column.Item().PaddingTop(3).Text(text =>
                {
                    text.Span(number).Bold();
                    text.Span(paragraph);
                });
            }

            if (content.WithholdingOption is { } option)
            {
                column.Item().PaddingTop(4).Text($"5.{paragraphs.Count + 1}. Retención en la fuente (Arts. 383 y 392 E.T.):").Bold();
                column.Item().PaddingTop(2).Text($"[ {Mark(option, WithholdingOption.WithoutDeductions)} ]  {_withoutDeductions}");
                column.Item().PaddingTop(2).Text($"[ {Mark(option, WithholdingOption.WithDeductions)} ]  {_withDeductions}");
            }
        });

    private static void ComposeSignature(IContainer container, QuotePdfContent content) =>
        container.ShowEntire().PaddingTop(4).Column(column =>
        {
            column.Item().Text("Cordialmente,");
            column.Item().PaddingTop(22).Width(250).BorderTop(1).BorderColor(Colors.Black);
            column.Item().PaddingTop(3).Text(content.Issuer.Name.ToUpper(_colombia)).Bold();
            column.Item().Text(content.Issuer.Document);
            column.Item().Text($"Celular: {content.Profile.Phone}  |  Correo: {content.Profile.Email}");
        });

    private static void Section(IContainer container, string title, Action<TableDescriptor> rows) =>
        container.Column(column =>
        {
            column.Item().Element(SectionTitle).Text(title);
            column.Item().Table(table =>
            {
                table.ColumnsDefinition(columns =>
                {
                    columns.ConstantColumn(170);
                    columns.RelativeColumn();
                });
                rows(table);
            });
        });

    private static IContainer SectionTitle(IContainer container) =>
        container.PaddingBottom(4).DefaultTextStyle(style => style.FontSize(10).Bold().FontColor(_accent));

    private static void Row(TableDescriptor table, string label, string value, bool bold = false)
    {
        table.Cell().BorderBottom(0.5f).BorderColor(_border).PaddingVertical(2).Text(label).FontColor(_muted);
        var text = table.Cell().BorderBottom(0.5f).BorderColor(_border).PaddingVertical(2).Text(value);
        if (bold)
        {
            text.Bold();
        }
    }

    private static string? ReferenceLine(QuotePdfContent content)
    {
        var parts = new List<string>();
        if (content is { PeriodStart: { } start, PeriodEnd: { } end })
        {
            parts.Add($"Periodo ejecutado: del {LongDate(start)} al {LongDate(end)}");
        }

        if (content.ContractReference is { } reference)
        {
            parts.Add($"Contrato / Orden N.º: {reference}");
        }

        return parts.Count == 0 ? null : string.Join("   |   ", parts);
    }

    private static List<string> Paragraphs(string declarations) =>
        declarations
            .Replace("\r\n", "\n", StringComparison.Ordinal)
            .Split("\n\n", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(p => p.Replace('\n', ' '))
            .ToList();

    private static string Mark(WithholdingOption selected, WithholdingOption option) => selected == option ? "X" : "  ";

    private static string LongDate(DateOnly date) => date.ToString("d 'de' MMMM 'de' yyyy", _colombia);

    private static string Money(decimal amount) =>
        amount.ToString(decimal.Truncate(amount) == amount ? "N0" : "N2", _colombia);
}
