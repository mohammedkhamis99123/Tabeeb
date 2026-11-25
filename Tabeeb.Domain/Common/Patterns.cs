using System;
using System.Collections.Generic;
using System.Text;

namespace Tabeeb.Domain.Common
{
    public  static class Patterns
    {
        public   static string ArabicOnlyPattern = @"^[\u0600-\u06FF\s]+$";

        // حروف إنجليزية ومسافات فقط
        public static string EnglishOnlyPattern = @"^[a-zA-Z\s]+$";

        public static string SaudiIdentityPattern = @"^[12]\d{9}$";

        public static string IsoCodePattern = @"^[a-zA-Z]{2,5}$";
    }
}
