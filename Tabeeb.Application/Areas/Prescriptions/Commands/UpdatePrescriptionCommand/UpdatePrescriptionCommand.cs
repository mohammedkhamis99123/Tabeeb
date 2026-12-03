using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Tabeeb.Application.Areas.Prescriptions.Commands.AddPrecrecriptionCommand;
using Tabeeb.Application.Common.Exceptions;
using Tabeeb.Application.Common.Services;
using Tabeeb.Domain.Common;
using Tabeeb.Domain.Entities;
using Tabeeb.Resources;

namespace Tabeeb.Application.Areas.Prescriptions.Commands.UpdatePrescriptionCommand;

public class UpdatePrescriptionCommand : IRequest<byte[]>
{
    public long Id { get; set; }
    public long ReservationId { get; set; }
    public string Diagnosis { get; set; } = null!;
    public string Notes { get; set; } = null!;
    public List<MedicineDto> Medicines { get; set; } = [];
}

public class UpdatePrescriptionCommandHandler(
    IAppDbContext appDbContext,
    IStringLocalizer<SharedResource> localizer,
    IPrescriptionPdfGenerator prescriptionPdfGenerator,
    ICurrentUserService currentUserService ,
    IEmailSender emailSender
    )
    : IRequestHandler<UpdatePrescriptionCommand, byte[]>
{
    public async Task<byte[]> Handle(
        UpdatePrescriptionCommand request,
        CancellationToken cancellationToken)
    {
        var prescription = await appDbContext.Prescriptions
            .Include(p => p.Medicines)
            .FirstOrDefaultAsync(p => p.Id == request.Id, cancellationToken);

        if (prescription is null)
            throw new ItemNotFoundException(localizer["NotFound"]);

        var reservation = await appDbContext.Reservations
            .Include(r => r.Customer)
            .Include(r => r.Clinics)
                .ThenInclude(c => c.Images)
            .Include(r => r.Doctor)
                .ThenInclude(d => d.Specialization)
            .Include(r => r.Doctor)
                .ThenInclude(d => d.DoctorClinic)
            .FirstOrDefaultAsync(r => r.Id == prescription.ReservationId, cancellationToken);

        if (reservation is null)
            throw new ItemNotFoundException(localizer["NotFound"]);

        prescription.Diagnosis = request.Diagnosis;
        prescription.Notes = request.Notes;

        // استبدال قائمة الأدوية القديمة بالقائمة المحدثة
        if (prescription.Medicines.Count > 0)
        {
            appDbContext.Medicines.RemoveRange(prescription.Medicines);
        }

        var updatedMedicines = (request.Medicines ?? [])
            .Select(m => new Medicine
            {
                Name = m.Name,
                Dose = m.Dose,
                Notes = m.Notes,
                PrescriptionId = prescription.Id
            })
            .ToList();

        if (updatedMedicines.Count > 0)
        {
            await appDbContext.Medicines.AddRangeAsync(updatedMedicines, cancellationToken);
        }

        await appDbContext.SaveChangesAsync(cancellationToken);

        var clinicId = currentUserService.ClinicId ?? reservation.ClinicId;

        var prescriptionDto = new PrescriptionPdfDto
        {
            ClinicName = reservation.Clinics?.ArName ?? string.Empty,
            ClinicLogo = reservation.Clinics?.Images?
                .FirstOrDefault(i => i.ImageType == Domain.Enums.ImageType.invoiceLogo)?.ImagePath,
            Date = prescription.Date,
            Diagnosis = prescription.Diagnosis,
            DoctorName = reservation.Doctor?.ArName ?? string.Empty,
            SpecializationName = reservation.Doctor?.Specialization?.ArName ?? string.Empty,
            DoctorStampPath = reservation.Doctor?.DoctorClinic?
                .FirstOrDefault(dc => dc.ClinicId == clinicId)?.DoctorStamp,
            Notes = prescription.Notes,
            PatientAge = reservation.CustomerAge,
            PatientName = reservation.CustomerFullName,
            PatientPhone = reservation.CustomerPhone,
            Medicines = updatedMedicines.Select(m => new PrescriptionMedicineItemDto
            {
                Name = m.Name,
                Dose = m.Dose,
                Notes = m.Notes
            }).ToList()
        };

        var file = prescriptionPdfGenerator.GeneratePrescription(prescriptionDto);

        if (!string.IsNullOrWhiteSpace(reservation.Customer?.Email))
        {
            await SendEmailToPatient(
                reservation.Customer.Email,
                reservation.CustomerFullName,
                DateOnly.FromDateTime(prescription.Date),
                file);
        }

        return file;
    }

    private async Task SendEmailToPatient(
       string customerEmail,
       string patientName,
       DateOnly prescriptionDate,
       byte[] attachment)
    {
        var body = $@"
        <!DOCTYPE html>
        <html lang='ar' dir='rtl'>
        <head>
            <meta charset='UTF-8'>
            <style>
                body {{
                    font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
                    background-color: #f4f6f9;
                    margin: 0;
                    padding: 0;
                    color: #333333;
                }}
                .email-container {{
                    max-width: 600px;
                    margin: 40px auto;
                    background: #ffffff;
                    border-radius: 12px;
                    overflow: hidden;
                    box-shadow: 0 4px 15px rgba(0, 0, 0, 0.05);
                }}
                .email-header {{
                    background: linear-gradient(135deg, #4361ee, #3a0ca3);
                    color: #ffffff;
                    text-align: center;
                    padding: 30px 20px;
                }}
                .logo-box {{
                    font-size: 24px;
                    font-weight: bold;
                    background: rgba(255, 255, 255, 0.15);
                    display: inline-block;
                    padding: 8px 20px;
                    border-radius: 8px;
                    letter-spacing: 1px;
                }}
                .email-header h1 {{
                    margin: 15px 0 0 0;
                    font-size: 22px;
                    font-weight: 700;
                }}
                .email-body {{
                    padding: 35px 30px;
                }}
                .greeting {{
                    font-size: 18px;
                    font-weight: 600;
                    color: #1e293b;
                    margin-bottom: 15px;
                }}
                .message-text {{
                    font-size: 15px;
                    line-height: 1.6;
                    color: #475569;
                    margin-bottom: 25px;
                }}
                .details-card {{
                    background: #f8fafc;
                    border: 1px solid #e2e8f0;
                    border-radius: 8px;
                    padding: 20px;
                    margin-bottom: 25px;
                }}
                .detail-row {{
                    display: flex;
                    justify-content: space-between;
                    padding: 10px 0;
                    border-bottom: 1px solid #e2e8f0;
                    font-size: 14px;
                }}
                .detail-row:last-child {{
                    border-bottom: none;
                }}
                .detail-label {{
                    font-weight: 600;
                    color: #64748b;
                }}
                .detail-value {{
                    font-weight: 700;
                    color: #1e293b;
                }}
                .email-footer {{
                    background: #f1f5f9;
                    text-align: center;
                    padding: 20px;
                    font-size: 13px;
                    color: #94a3b8;
                }}
            </style>
        </head>
        <body>
            <div class='email-container'>
                <div class='email-header'>
                    <div class='logo-box'>+ Tabeeb | طبيب</div>
                    <h1>تم إصدار الوصفة الطبية بنجاح</h1>
                </div>
                <div class='email-body'>
                    <div class='greeting'>مرحباً {patientName}،</div>
                    <div class='message-text'>
                        تم  تعديل إصدار الوصفة الطبية الخاصة بك وإرفاق نسخة PDF مع هذه الرسالة.
                    </div>
                    <div class='details-card'>
                        <div class='detail-row'>
                            <span class='detail-label'>تاريخ الفحص:</span>
                            <span class='detail-value'>{prescriptionDate:yyyy-MM-dd}</span>
                        </div>
                    </div>
                    <div class='message-text' style='margin-bottom: 0;'>
                        إذا كان لديك أي استفسار، فريق الدعم الفني يسعده دائماً مساعدتك.
                    </div>
                </div>
                <div class='email-footer'>
                    &copy; {DateTime.UtcNow.Year} منصة طبيب (Tabeeb). جميع الحقوق محفوظة.
                </div>
            </div>
        </body>
        </html>";

        await emailSender.SendEmail(customerEmail, body, attachment);
    
}
}