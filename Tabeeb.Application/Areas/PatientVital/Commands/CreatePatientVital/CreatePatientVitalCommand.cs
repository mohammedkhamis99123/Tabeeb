using Mapster;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using Tabeeb.Application.Common.Services;
using Tabeeb.Domain.Entities;

namespace Tabeeb.Application.Areas.PatientVital.Commands.CreatePatientVital
{
    public  class CreatePatientVitalCommand:IRequest
    {
        public long ReservationId { get; set; }

        //// ربط المؤشرات بالمريض نفسه لتسهيل جلب التاريخ الطبي له مباشرة
        //public long CustomerId { get; set; }
        //public Customer Customer { get; set; } = null!;

        // 1. درجة الحرارة (درجة مئوية - مثل: 37.5)
        public decimal? Temperature { get; set; }

        // 2. ضغط الدم (مثال: 120/80)
        public int? SystolicBP { get; set; }  // الضغط الانقباضي (العالي)
        public int? DiastolicBP { get; set; } // الضغط الانبساطي (الواطي)

        // 3. نبضات القلب (نبضة/دقيقة)
        public int? HeartRate { get; set; }


        // 5. نسبة الأكسجين في الدم (SpO2 - نسبة مئوية)
        public int? OxygenSaturation { get; set; }

        // 6. نسبة السكر في الدم (مجم/ديسيلتر)
        public decimal? BloodSugar { get; set; }

        // 7. القياسات البدنية
        public decimal? Weight { get; set; } // الوزن بالكيلوجرام
        public decimal? Height { get; set; } // الطول بالسنتيمتر

        // مؤشر كتلة الجسم (BMI) - يمكن حسابه تلقائياً أو حفظه
        public decimal? BMI { get; set; }

        // ملاحظات عامة للممرضة
        public string? Notes { get; set; }
    }

    public class CreatePatientVitalCommandHandler 
        (IAppDbContext appDbContext)
        : IRequestHandler<CreatePatientVitalCommand>
    {
        public async Task Handle(CreatePatientVitalCommand request, CancellationToken cancellationToken)
        {
            var data = request.Adapt<Domain.Entities.PatientVital>();

            appDbContext.PatientVitals.Add(data);

           await  appDbContext.SaveChangesAsync();
        }
    }
}
