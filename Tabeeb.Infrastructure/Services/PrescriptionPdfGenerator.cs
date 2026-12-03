using Microsoft.AspNetCore.Hosting;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using Tabeeb.Application.Common.Services;
using Tabeeb.Domain.Common;

namespace Tabeeb.Infrastructure.Services;

public class PrescriptionPdfGenerator(IWebHostEnvironment webHostEnvironment) : IPrescriptionPdfGenerator, IDocument
{
    private PrescriptionPdfDto _currentPrescription = null!;

    public byte[] GeneratePrescription(PrescriptionPdfDto prescription)
    {
        _currentPrescription = prescription;
        QuestPDF.Settings.License = LicenseType.Community;

        return this.GeneratePdf();
    }

    public DocumentMetadata GetMetadata() => DocumentMetadata.Default;

    public void Compose(IDocumentContainer container)
    {
        container.Page(page =>
        {
            page.ContentFromRightToLeft();
            page.Size(PageSizes.A4);
            page.Margin(30);
            page.PageColor(Colors.White);

            page.DefaultTextStyle(x => x.FontFamily("Cairo").FontSize(10).FontColor("#334155"));
            page.Background().Element(ComposeBackgroundPattern);

            page.Header().Element(header => ComposeHeader(header, _currentPrescription));
            page.Content().Element(ComposeContent);
            page.Footer().Element(ComposeFooter);
        });
    }

    #region Background Pattern
    private void ComposeBackgroundPattern(IContainer container)
    {
        container.Layers(layers =>
        {
            layers.PrimaryLayer();

            layers.Layer().AlignTop().AlignRight().PaddingRight(-50).PaddingTop(-50)
                .Width(240).Height(240)
                .Background("#F8FAFC")
                .CornerRadius(120);

            layers.Layer().AlignBottom().AlignLeft().PaddingLeft(-60).PaddingBottom(-60)
                .Width(280).Height(280)
                .Background("#F1F5F9")
                .CornerRadius(140);
        });
    }
    #endregion

    #region Header
    private async void ComposeHeader(IContainer container, PrescriptionPdfDto prescription)
    {
 
        
        container.PaddingBottom(16).BorderBottom(1).BorderColor("#E2E8F0").Row(row =>
        {
            // يمين الترويسة: لوجو العيادة واسمها والطبيب
            row.RelativeItem(2).Column(col =>
            {
                if (prescription.ClinicLogo is not null)
                {
                    col.Item().Height(58).Width(135).Image(GetLogoBytes(prescription.ClinicLogo), ImageScaling.FitArea);
                }

                col.Item().PaddingTop(6).Text(prescription.ClinicName)
                    .FontSize(17).Bold().FontColor("#0F172A");

                col.Item().Text($"د. {prescription.DoctorName}" +
                    (string.IsNullOrWhiteSpace(prescription.SpecializationName)
                        ? string.Empty
                        : $" — {prescription.SpecializationName}"))
                    .FontSize(10).FontColor("#475569");
            });

            // يسار الترويسة: بيانات الروشتة والتاريخ
            row.RelativeItem(1).AlignLeft().Column(col =>
            {
                col.Item().Text("روشتة طبية")
                    .FontSize(19).Bold().FontColor("#0F172A");

                col.Item().Text($"رقم الروشتة: #{prescription.PrescriptionId}")
                    .FontSize(10).FontColor("#475569");

                col.Item().Text($"رقم الحجز: #{prescription.ReservationId}")
                    .FontSize(10).FontColor("#475569");

                col.Item().Text($"التاريخ: {prescription.Date:yyyy/MM/dd}")
                    .FontSize(10).FontColor("#475569");
            });
        });
    }
    #endregion

    #region Content
    private void ComposeContent(IContainer container)
    {
        container.PaddingVertical(14).Column(col =>
        {
            // بيانات المريض
            col.Item().Background("#F8FAFC")
                .Border(1).BorderColor("#E2E8F0")
                .Padding(10)
                .Row(row =>
                {
                    row.RelativeItem().Text($"اسم المريض: {_currentPrescription.PatientName}").Bold().FontSize(10);
                    row.RelativeItem().Text($"العمر: {_currentPrescription.PatientAge} سنة").FontSize(10);
                    row.RelativeItem().AlignLeft().Text($"الجوال: {_currentPrescription.PatientPhone}").FontSize(10);
                });

            col.Item().PaddingTop(12);

            // التشخيص الطبي
            col.Item().Background("#F8FAFC")
                .Border(1).BorderColor("#E2E8F0")
                .Padding(12)
                .Column(diagCol =>
                {
                    diagCol.Item().Text("التشخيص الطبي:").Bold().FontSize(10).FontColor("#0F172A");
                    diagCol.Item().PaddingTop(4).Text(
                        string.IsNullOrWhiteSpace(_currentPrescription.Diagnosis)
                            ? "—"
                            : _currentPrescription.Diagnosis).FontSize(10);
                });

            col.Item().PaddingTop(16);

            // جدول الأدوية
            col.Item().Text("الأدوية الموصوفة (Rx):").Bold().FontSize(11).FontColor("#0F172A");
            col.Item().PaddingTop(6).Table(table =>
            {
                table.ColumnsDefinition(columns =>
                {
                    columns.ConstantColumn(38);    // #
                    columns.RelativeColumn(2.2f); // اسم الدواء
                    columns.RelativeColumn(1.8f); // الجرعة
                    columns.RelativeColumn(2.2f); // ملاحظات الاستخدام
                });

                table.Header(header =>
                {
                    header.Cell().Element(HeaderCell).Text("#").Bold();
                    header.Cell().Element(HeaderCell).Text("الدواء").Bold();
                    header.Cell().Element(HeaderCell).Text("الجرعة").Bold();
                    header.Cell().Element(HeaderCell).Text("تعليمات / ملاحظات").Bold();

                    static IContainer HeaderCell(IContainer cell) => cell
                        .Background("#0F172A")
                        .Padding(8)
                        .DefaultTextStyle(x => x.FontColor(Colors.White).FontSize(10));
                });

                if (_currentPrescription.Medicines.Count == 0)
                {
                    table.Cell().ColumnSpan(4).Element(RowCell).AlignCenter()
                        .Text("لا توجد أدوية مسجلة في هذه الروشتة.");
                }
                else
                {
                    for (var i = 0; i < _currentPrescription.Medicines.Count; i++)
                    {
                        var med = _currentPrescription.Medicines[i];

                        table.Cell().Element(RowCell).Text($"{i + 1}");
                        table.Cell().Element(RowCell).Text(med.Name).Bold();
                        table.Cell().Element(RowCell).Text(med.Dose);
                        table.Cell().Element(RowCell).Text(string.IsNullOrWhiteSpace(med.Notes) ? "—" : med.Notes);
                    }
                }

                static IContainer RowCell(IContainer cell) => cell
                    .BorderBottom(1)
                    .BorderColor("#E2E8F0")
                    .Padding(9)
                    .DefaultTextStyle(x => x.FontSize(10).FontColor("#334155"));
            });

            col.Item().PaddingTop(14);

            // ملاحظات عامة + ختم الدكتور في أسفل المحتوى
            col.Item().Row(row =>
            {
                row.RelativeItem(2).Column(notesCol =>
                {
                    notesCol.Item().Background("#F8FAFC")
                        .Border(1).BorderColor("#E2E8F0")
                        .Padding(12)
                        .Column(inner =>
                        {
                            inner.Item().Text("ملاحظات وإرشادات عامة:").Bold().FontSize(9).FontColor("#0F172A");
                            inner.Item().PaddingTop(4).Text(
                                string.IsNullOrWhiteSpace(_currentPrescription.Notes)
                                    ? "يرجى الالتزام بالجرعات المحددة ومراجعة الطبيب عند اللزوم."
                                    : _currentPrescription.Notes)
                                .FontSize(9).FontColor("#475569");
                        });
                });

                row.ConstantItem(20);

                // خانة ختم وتوقيع الدكتور
                row.RelativeItem(1).AlignLeft().Column(stampCol =>
                {
                    stampCol.Item().AlignCenter().Text("ختم وتوقيع الطبيب")
                        .Bold().FontSize(10).FontColor("#0F172A");

                    stampCol.Item().PaddingTop(6).AlignCenter().Width(120).Height(75)
                        .Border(1).BorderColor("#CBD5E1")
                        .Background("#FFFFFF")
                        .Padding(4)
                        .AlignCenter().AlignMiddle()
                        .Element(box =>
                        {
                            if (_currentPrescription.DoctorStampPath is not null)
                            {
                                box.Image(GetStampBytes(_currentPrescription.DoctorStampPath), ImageScaling.FitArea);
                            }
                            else
                            {
                                box.Text($"د. {_currentPrescription.DoctorName}")
                                    .FontSize(9).FontColor("#64748B");
                            }
                        });
                });
            });
        });
    }
    #endregion

    #region Footer
    private void ComposeFooter(IContainer container)
    {
        container.Column(col =>
        {
            col.Item().BorderTop(1).BorderColor("#E2E8F0").PaddingTop(10).Row(row =>
            {
                row.RelativeItem().Text(text =>
                {
                    text.Span("تم إصدار هذه الروشتة عبر ").FontSize(9).FontColor("#64748B");
                    text.Span("نظام طبيب الإداري (Tabeeb System)").Bold().FontSize(9).FontColor("#0F172A");
                });

                row.RelativeItem().AlignLeft().Text(x =>
                {
                    x.Span("صفحة ").FontSize(8).FontColor("#94A3B8");
                    x.CurrentPageNumber().FontSize(8).FontColor("#94A3B8");
                    x.Span(" من ").FontSize(8).FontColor("#94A3B8");
                    x.TotalPages().FontSize(8).FontColor("#94A3B8");
                });
            });
        });
    }
    private byte[]? GetLogoBytes(string clinicLogoPath)
    {
        if (string.IsNullOrWhiteSpace(webHostEnvironment.WebRootPath))
            return null;

        var logoPath = Path.Combine(webHostEnvironment.WebRootPath, "Uploads", "Images", clinicLogoPath);
        return File.Exists(logoPath) ? File.ReadAllBytes(logoPath) : null;
    }

    private byte[]? GetStampBytes(string DoctorStampPath)
    {
        if (string.IsNullOrWhiteSpace(webHostEnvironment.WebRootPath))
            return null;

        var logoPath = Path.Combine(webHostEnvironment.WebRootPath, "Uploads", "Images", DoctorStampPath);
        return File.Exists(logoPath) ? File.ReadAllBytes(logoPath) : null;
    }
}
    #endregion





