public record DailyOfferDto(
    string Date,                // بصيغة "yyyy-MM-dd"
    decimal OriginalPrice,
    decimal FinalPrice,
    decimal DiscountPercentage // مثال: 20 أو 25.5
);
