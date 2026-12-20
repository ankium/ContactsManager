using OfficeOpenXml;
using ServiceContracts;
using ServiceContracts.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace Services
{
    public class PersonsGetterServiceWithFewFields : IPersonsGetterService
    {
        private readonly PersonsGetterService _personsGetterService;
        public PersonsGetterServiceWithFewFields(PersonsGetterService personsGetterService)
        {
            _personsGetterService = personsGetterService;
        }

        public async Task<List<PersonResponse>> GetAllPersons()
        {
            return await _personsGetterService.GetAllPersons();
        }

        public async Task<List<PersonResponse>> GetFilteredPersons(string searchBy, string? searchString)
        {
            return await _personsGetterService.GetFilteredPersons(searchBy, searchString);
        }

        public async Task<PersonResponse?> GetPersonByPersonID(Guid? personID)
        {
            return await _personsGetterService.GetPersonByPersonID(personID);
        }

        public async Task<MemoryStream> GetPersonsCSV()
        {
            return await _personsGetterService.GetPersonsCSV();
        }

        public async Task<MemoryStream> GetPersonsExcel()
        {
            MemoryStream memoryStream = new MemoryStream();
            // Set the Non-commercial license context for EPPlus
            ExcelPackage.License.SetNonCommercialPersonal("ankium");
            using (ExcelPackage excelPackage = new ExcelPackage(memoryStream))
            {
                ExcelWorksheet worksheet = excelPackage.Workbook.Worksheets.Add("Persons");
                // Add header row
                worksheet.Cells[1, 1].Value = nameof(PersonResponse.PersonName);
                worksheet.Cells[1, 2].Value = nameof(PersonResponse.Age);
                worksheet.Cells[1, 3].Value = nameof(PersonResponse.Gender);
                // Apply formatting to header row
                using (ExcelRange headerCells = worksheet.Cells[1, 1, 1, 3])
                {
                    headerCells.Style.Font.Bold = true;
                    headerCells.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    headerCells.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                }
                // Add data rows
                List<PersonResponse> allPersons = await GetAllPersons();
                int rowIndex = 2;
                foreach (PersonResponse person in allPersons)
                {
                    worksheet.Cells[rowIndex, 1].Value = person.PersonName;
                    worksheet.Cells[rowIndex, 2].Value = person.Age;
                    worksheet.Cells[rowIndex, 3].Value = person.Gender;
                    rowIndex++;
                }
                // Auto-fit columns for better visibility
                worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();
                // Save the Excel package to the memory stream
                await excelPackage.SaveAsync();
            }
            // Reset the position of the memory stream to the beginning
            memoryStream.Position = 0;
            return memoryStream;
        }
    }
}
