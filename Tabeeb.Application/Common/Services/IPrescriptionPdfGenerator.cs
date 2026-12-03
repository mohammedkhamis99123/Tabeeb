using System;
using System.Collections.Generic;
using System.Text;
using Tabeeb.Domain.Common;

namespace Tabeeb.Application.Common.Services
{
    public  interface IPrescriptionPdfGenerator
    {
        byte[] GeneratePrescription(PrescriptionPdfDto prescription);
    }
}
