using Microsoft.EntityFrameworkCore.Migrations;
using Tabeeb.Domain.Enums;

#nullable disable

namespace Tabeeb.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddSomeOFPermissions : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {


            migrationBuilder.InsertData(
                table: "Permissions",
                columns: new[] { "Id", "ArName", "EnName" },
                values: new object[,]
                {
        { (byte)Permission.AddPrescription, "اضافة وصفة طبية", "Add Prescription" },
        { (byte)Permission.UpdatePrescription, "تعديل وصفة طبية", "Update Prescription" },

        { (byte)Permission.ViewPrescription, "عرض الوصفة الطبية", "View Prescription" },
        { (byte)Permission.AddPatientVital, "اضافة القياسات الحيوية", "Add PatientVital" },

        { (byte)Permission.ViewPatientVital, "عرض القياسات الحيوية", "View PatientVital" }
      
                });


        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValues: new object[]
                {
            
            (byte)Permission.AddPrescription,
             (byte)Permission.UpdatePrescription,
             (byte)Permission.ViewPrescription,
              (byte)Permission.AddPatientVital,
               (byte)Permission.ViewPatientVital,
                });
        }
    }
}
