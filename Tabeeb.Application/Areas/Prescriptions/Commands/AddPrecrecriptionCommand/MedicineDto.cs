namespace Tabeeb.Application.Areas.Prescriptions.Commands.AddPrecrecriptionCommand
{
    public class MedicineDto
    {
        public string Name { get; set; } = null!;

        public string Dose { get; set; } = null!;

        public string Notes { get; set; } = null!;
    }
}