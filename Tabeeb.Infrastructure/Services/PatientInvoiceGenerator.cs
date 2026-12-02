using Microsoft.AspNetCore.Hosting;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using Tabeeb.Application.Areas.Reservation.Commands.CheckPaymentStatus;
using Tabeeb.Application.Common.Services;
using Tabeeb.Domain.Entities;

namespace Tabeeb.Infrastructure.Services;

public class PatientInvoiceGenerator(IWebHostEnvironment webHostEnvironment) : IPatientInvoiceGenerator, IDocument
{
    private ReservationDto _currentReservation = null!;
    private byte[]? _logoBytes;

    public byte[] GeneratePatientInvoice(ReservationDto reservation)
    {
        _currentReservation = reservation;
        _logoBytes ??= GetLogoBytes();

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

            page.Header().Element(headerContainer => ComposeHeader(headerContainer, _currentReservation, _logoBytes));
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
                .Width(250).Height(250)
                .Background("#F8FAFC")
                .CornerRadius(125);

            layers.Layer().AlignBottom().AlignLeft().PaddingLeft(-60).PaddingBottom(-60)
                .Width(300).Height(300)
                .Background("#F1F5F9")
                .CornerRadius(150);
        });
    }
    #endregion

    #region Header
    private void ComposeHeader(IContainer container, ReservationDto reservation, byte[]? logoBytes)
    {
        container.PaddingBottom(20).Row(row =>
        {
            // القسم الأيمن: شعار العيادة واسمها ونوع المعاملة
            row.RelativeItem(2).Column(column =>
            {
                if (logoBytes is { Length: > 0 })
                {
                    column.Item().Height(60).Width(140).Image(logoBytes, ImageScaling.FitArea);
                }

                column.Item().PaddingTop(6).Text(reservation.ClinicName)
                    .FontSize(18)
                    .Bold()
                    .FontColor("#1E293B");

                column.Item().Text($"فاتورة حجز وكشف - {reservation.Type}")
                    .FontSize(10)
                    .FontColor("#64748B");
            });

            // القسم الأيسر: بيانات الفاتورة والموعد
            row.RelativeItem(1).AlignCenter().Column(column =>
            {
                column.Item().Text("فاتورة مريض")
                    .FontSize(20)
                    .Bold()
                    .FontColor("#0F172A");

                column.Item().Text($"رقم الحجز / الفاتورة: #{reservation.ReservationId}")
                    .FontSize(10)
                    .FontColor("#475569");

                column.Item().Text($"تاريخ الموعد: {reservation.Date:yyyy/MM/dd}")
                    .FontSize(10)
                    .FontColor("#475569");

                column.Item().Text($"الوقت: {reservation.Time:HH:mm}")
                    .FontSize(10)
                    .FontColor("#475569");
            });

            // القسم الأيسر: بيانات الفاتورة والموعد
            row.RelativeItem(1).AlignLeft().Column(column =>
            {
                column.Item().PaddingTop(8).Width(75).Height(75).Image(reservation.QrCode);

            });

        });
    }
    #endregion

    #region Content
    private void ComposeContent(IContainer container)
    {
        var netAmount = Math.Max(0, _currentReservation.Amount - _currentReservation.DicountAmount);

        container.PaddingVertical(10).Column(column =>
        {
            // بطاقة بيانات المريض والطبيب
            column.Item().Background("#F8FAFC")
                .Border(1)
                .BorderColor("#E2E8F0")
                .Padding(12)
                .Row(row =>
                {
                    row.RelativeItem().Column(col =>
                    {
                        col.Item().Text("بيانات المريض").FontSize(10).Bold().FontColor("#0F172A");
                        col.Item().PaddingTop(4).Text($"الاسم: {_currentReservation.CustomerName}").FontSize(9);
                        col.Item().Text($"رقم الجوال: {_currentReservation.CustomerPhone}").FontSize(9);
                        col.Item().Text($"العمر: {_currentReservation.CustomerAge} سنة").FontSize(9);
                    });

                    row.ConstantItem(20);

                    row.RelativeItem().Column(col =>
                    {
                        col.Item().Text("بيانات الكشف والفرع").FontSize(10).Bold().FontColor("#0F172A");
                        col.Item().PaddingTop(4).Text($"الطبيب: {_currentReservation.DoctorName}").FontSize(9);
                        col.Item().Text($"العيادة: {_currentReservation.ClinicName}").FontSize(9);
                        col.Item().Text($"بواسطة: {_currentReservation.CreatorName}").FontSize(9);
                    });
                });

            column.Item().PaddingTop(18);

            // جدول تفاصيل الحجز والمبالغ
            column.Item().Table(table =>
            {
                table.ColumnsDefinition(columns =>
                {
                    columns.ConstantColumn(40);     // #
                    columns.RelativeColumn(3);     // البيان
                    columns.RelativeColumn(1.2f);  // السعر الأساسي
                    columns.RelativeColumn(1.2f);  // الخصم
                    columns.RelativeColumn(1.2f);  // الإجمالي المستحق
                });

                table.Header(header =>
                {
                    header.Cell().Element(CellStyleHeader).Text("#").Bold();
                    header.Cell().Element(CellStyleHeader).Text("وصف الخدمة / الكشف").Bold();
                    header.Cell().Element(CellStyleHeader).AlignLeft().Text("السعر").Bold();
                    header.Cell().Element(CellStyleHeader).AlignLeft().Text("الخصم").Bold();
                    header.Cell().Element(CellStyleHeader).AlignLeft().Text("الصافي").Bold();

                    static IContainer CellStyleHeader(IContainer cell)
                    {
                        return cell
                            .Background("#0F172A")
                            .Padding(8)
                            .DefaultTextStyle(x => x.FontColor(Colors.White).FontSize(10));
                    }
                });

                table.Cell().Element(CellStyleRow).Text("1");
                table.Cell().Element(CellStyleRow)
                    .Text($"حجز كشف مع د. {_currentReservation.DoctorName} ({_currentReservation.Date:yyyy/MM/dd} - {_currentReservation.Time:HH:mm})");
                table.Cell().Element(CellStyleRow).AlignLeft().Text($"{_currentReservation.Amount:N2} ر.س");
                table.Cell().Element(CellStyleRow).AlignLeft().Text($"{_currentReservation.DicountAmount:N2} ر.س");
                table.Cell().Element(CellStyleRow).AlignLeft().Text($"{netAmount:N2} ر.س");

                static IContainer CellStyleRow(IContainer cell)
                {
                    return cell
                        .BorderBottom(1)
                        .BorderColor("#E2E8F0")
                        .Padding(10)
                        .DefaultTextStyle(x => x.FontSize(10).FontColor("#334155"));
                }
            });

            column.Item().PaddingTop(25);

            // ملخص الدفع والملاحظات
            column.Item().Row(row =>
            {
                row.RelativeItem(1).Column(col =>
                {
                    col.Item().Background("#F8FAFC")
                        .Border(1)
                        .BorderColor("#E2E8F0")
                        .Padding(12)
                        .Column(innerCol =>
                        {
                            innerCol.Item().Text("ملاحظات الفاتورة:")
                                .FontSize(9).Bold().FontColor("#475569");
                            innerCol.Item().Text("يرجى الحضور قبل الموعد بوقت كافٍ وإبراز رقم الحجز عند الاستقبال.")
                                .FontSize(8).FontColor("#64748B");
                        });
                });

                row.ConstantItem(20);

                row.RelativeItem(1).Column(col =>
                {
                    col.Item().Row(r =>
                    {
                        r.RelativeItem().Text("إجمالي الحجز:").FontSize(10).Bold();
                        r.RelativeItem().AlignLeft().Text($"{_currentReservation.Amount:N2} ر.س").FontSize(10).Bold();
                    });

                    col.Item().PaddingTop(4).Row(r =>
                    {
                        r.RelativeItem().Text("قيمة الخصم:").FontSize(10).FontColor("#475569");
                        r.RelativeItem().AlignLeft().Text($"{_currentReservation.DicountAmount:N2} ر.س").FontSize(10).FontColor("#475569");
                    });

                    col.Item().PaddingTop(4).Row(r =>
                    {
                        r.RelativeItem().Text("المدفوع:").FontSize(10).FontColor("#16A34A");
                        r.RelativeItem().AlignLeft().Text($"{_currentReservation.PaidAmount:N2} ر.س").FontSize(10).FontColor("#16A34A").Bold();
                    });

                    col.Item().PaddingTop(4).BorderBottom(1).BorderColor("#CBD5E1").PaddingBottom(6).Row(r =>
                    {
                        r.RelativeItem().Text("المتبقي:").FontSize(10).FontColor("#DC2626");
                        r.RelativeItem().AlignLeft().Text($"{_currentReservation.RemainAmount:N2} ر.س").FontSize(10).FontColor("#DC2626").Bold();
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
                    text.Span("تم إنشاء هذه الفاتورة تلقائياً بواسطة ").FontSize(9).FontColor("#64748B");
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
    #endregion

    private byte[]? GetLogoBytes()
    {
        if (string.IsNullOrWhiteSpace(webHostEnvironment.WebRootPath))
            return null;

        var logoPath = Path.Combine(webHostEnvironment.WebRootPath, "Logo.jpg");
        return File.Exists(logoPath) ? File.ReadAllBytes(logoPath) : null;
    }
}