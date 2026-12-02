using MediatR;
using Microsoft.EntityFrameworkCore;
using Tabeeb.Application.Common.Services;

namespace Tabeeb.Application.Areas.Reservation.Queries.GetOffersByDate;


public class GetOffersByDateQuery : IRequest<List<DailyOfferDto>>
{
    public DateOnly StartDate { get; set; }
    public int Length { get; set; } = 30;
    public int ClinicId { get; set; }
    public int DoctorId { get; set; }
}

public class GetOffersByDateQueryHandler(IAppDbContext appDbContext)
    : IRequestHandler<GetOffersByDateQuery, List<DailyOfferDto>>
{
    public async Task<List<DailyOfferDto>> Handle(
        GetOffersByDateQuery request,
        CancellationToken cancellationToken)
    {
        var length = Math.Max(1, request.Length);
        var startDate = request.StartDate;
        var endExclusive = startDate.AddDays(length);
        var lastDayInclusive = endExclusive.AddDays(-1);

        var basePrice = appDbContext.doctorClinics.Where(x => x.DoctorId == request.DoctorId
                     && x.ClinicId == request.ClinicId)
                      .FirstOrDefault().SessionPrice;
        // جلب بيانات العلاقة والباقة/العرض النشط المتقاطع مع الفترة
        var doctorClinicOffers = await appDbContext.doctorClinics
            .AsNoTracking()
            .Where(x => x.DoctorId == request.DoctorId
                     && x.ClinicId == request.ClinicId
                     && x.Offer != null
                     && x.Offer.IsActive
                     && DateOnly.FromDateTime(x.Offer.StartAt) <= lastDayInclusive
                     && DateOnly.FromDateTime(x.Offer.EndAt) >= startDate)
            .Select(x => new
            {
                OriginalPrice=x.SessionPrice,
                FinalPrice = x.SessionPrice - (x.SessionPrice * x.Offer.Percentage*100),
                OfferStart = DateOnly.FromDateTime(x.Offer!.StartAt),
                OfferEnd = DateOnly.FromDateTime(x.Offer!.EndAt)
            })
            .ToListAsync(cancellationToken);

        var result = new List<DailyOfferDto>(length);

        for (var i = 0; i < length; i++)
        {
            var currentDate = startDate.AddDays(i);

            // لو فيه أكتر من عرض في نفس اليوم نختار الأقل سعراً للمريض
            var activeOffer = doctorClinicOffers
                .Where(o => currentDate >= o.OfferStart && currentDate <= o.OfferEnd)
                .OrderBy(o => o.FinalPrice)
                .FirstOrDefault();

            if (activeOffer is not null && activeOffer.OriginalPrice > 0 && activeOffer.FinalPrice < activeOffer.OriginalPrice)
            {
                var discountAmount = activeOffer.OriginalPrice - activeOffer.FinalPrice;
                var discountPercentage = Math.Round(
                    (discountAmount / activeOffer.OriginalPrice) * 100m,
                    1,
                    MidpointRounding.AwayFromZero
                );

               

                result.Add(new DailyOfferDto(
                    Date: currentDate.ToString("yyyy-MM-dd"),
                    OriginalPrice: activeOffer.OriginalPrice,
                    FinalPrice: activeOffer.FinalPrice,
                    DiscountPercentage: discountPercentage
                    
                ));
            }
            else
            {
                
                result.Add(new DailyOfferDto(
                    Date: currentDate.ToString("yyyy-MM-dd"),
                    OriginalPrice: basePrice,
                    FinalPrice: basePrice,
                    DiscountPercentage: 0m
                ));
            }
        }

        return result;
    }
}