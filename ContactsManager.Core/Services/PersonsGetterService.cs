using Entities;
using ServiceContracts;
using ServiceContracts.DTO;
using System;
using System.Collections.Generic;
using System.Text;
using Services.Helpers;
using ServiceContracts.Enums;
using System.Linq;
using System.IO;
using CsvHelper;
using System.Globalization;
using OfficeOpenXml;
using RepositoryContracts;
using Microsoft.Extensions.Logging;
using Serilog;
using SerilogTimings;
using Exceptions;
using CsvHelper.Configuration;

namespace Services
{
    public class PersonsGetterService : IPersonsGetterService
    {
        // private fields
        private readonly IPersonsRepository _personsRepository;
        private readonly ILogger<PersonsGetterService> _logger;
        private readonly IDiagnosticContext _diagnosticContext;
        // constructor
        public PersonsGetterService(IPersonsRepository personsRepository, ILogger<PersonsGetterService> logger, IDiagnosticContext diagnosticContext)
        {
            _personsRepository = personsRepository;
            _logger = logger;
            _diagnosticContext = diagnosticContext;
        }

        public virtual async Task<List<PersonResponse>> GetAllPersons()
        {
            _logger.LogInformation("GetAllPersons method of PersonsService invoked");
            var persons = await _personsRepository.GetAllPersons();
            return persons.Select(temp => temp.ToPersonResponse()).ToList();
        }

        public virtual async Task<PersonResponse?> GetPersonByPersonID(Guid? personID)
        {
            if (personID == null) return null;
            Person? person = await _personsRepository.GetPersonByPersonId(personID.Value);
            if (person == null) return null;
            return person.ToPersonResponse();
        }

        public virtual async Task<List<PersonResponse>> GetFilteredPersons(string searchBy, string? searchString)
        {
            _logger.LogInformation("GetFilteredPersons method of PersonsService invoked");
            List<Person> persons;
            using (Operation.Time("Time for filtered persons from database"))
            {
                persons = searchBy switch
                {
                    nameof(PersonResponse.PersonName) => await _personsRepository.GetFilteredPersons(temp => temp.PersonName.Contains(searchString)),

                    nameof(PersonResponse.Email) => await _personsRepository.GetFilteredPersons(temp => temp.Email.Contains(searchString)),

                    nameof(PersonResponse.DateOfBirth) => await _personsRepository.GetFilteredPersons(temp => temp.DateOfBirth.ToString().Contains(searchString)),

                    nameof(PersonResponse.Gender) => await _personsRepository.GetFilteredPersons(temp => temp.Gender.Contains(searchString)),

                    nameof(PersonResponse.CountryID) => await _personsRepository.GetFilteredPersons(temp => temp.Country.CountryName.Contains(searchString)),

                    nameof(PersonResponse.Address) => await _personsRepository.GetFilteredPersons(temp => temp.Address.Contains(searchString)),

                    _ => await _personsRepository.GetAllPersons()
                };
            }
            _diagnosticContext.Set("Persons", persons);
            return persons.Select(temp => temp.ToPersonResponse()).ToList();

        }

        public virtual async Task<MemoryStream> GetPersonsCSV()
        {
            MemoryStream memoryStream = new MemoryStream();
            StreamWriter streamWriter = new StreamWriter(memoryStream);

            CsvConfiguration csvConfiguration = new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                HasHeaderRecord = true,
                Delimiter = ","
            };

            CsvWriter csvWriter = new CsvWriter(streamWriter, csvConfiguration);
            csvWriter.WriteField(nameof(PersonResponse.PersonName));
            csvWriter.WriteField(nameof(PersonResponse.Email));
            csvWriter.WriteField(nameof(PersonResponse.DateOfBirth));
            csvWriter.WriteField(nameof(PersonResponse.Age));
            csvWriter.WriteField(nameof(PersonResponse.Gender));
            csvWriter.WriteField(nameof(PersonResponse.Country));
            csvWriter.WriteField(nameof(PersonResponse.Address));
            csvWriter.WriteField(nameof(PersonResponse.ReceiveNewsLetters));
            csvWriter.NextRecord();

            List<PersonResponse> allPersons = await GetAllPersons();
            foreach (PersonResponse person in allPersons)
            {
                csvWriter.WriteField(person.PersonName);
                csvWriter.WriteField(person.Email);
                if (person.DateOfBirth.HasValue)
                {
                    csvWriter.WriteField(person.DateOfBirth.Value.ToString("yyyy-MM-dd"));
                }
                else
                {
                    csvWriter.WriteField(string.Empty);
                }
                csvWriter.WriteField(person.Age);
                csvWriter.WriteField(person.Gender);
                csvWriter.WriteField(person.Country);
                csvWriter.WriteField(person.Address);
                csvWriter.WriteField(person.ReceiveNewsLetters);
                csvWriter.NextRecord();
                csvWriter.Flush();
            }

            memoryStream.Position = 0;
            return memoryStream;
        }

        public virtual async Task<MemoryStream> GetPersonsExcel()
        {
            MemoryStream memoryStream = new MemoryStream();
            // Set the Non-commercial license context for EPPlus
            ExcelPackage.License.SetNonCommercialPersonal("ankium");
            using (ExcelPackage excelPackage = new ExcelPackage(memoryStream))
            {
                ExcelWorksheet worksheet = excelPackage.Workbook.Worksheets.Add("Persons");
                // Add header row
                worksheet.Cells[1, 1].Value = nameof(PersonResponse.PersonName);
                worksheet.Cells[1, 2].Value = nameof(PersonResponse.Email);
                worksheet.Cells[1, 3].Value = nameof(PersonResponse.DateOfBirth);
                worksheet.Cells[1, 4].Value = nameof(PersonResponse.Age);
                worksheet.Cells[1, 5].Value = nameof(PersonResponse.Gender);
                worksheet.Cells[1, 6].Value = nameof(PersonResponse.Country);
                worksheet.Cells[1, 7].Value = nameof(PersonResponse.Address);
                worksheet.Cells[1, 8].Value = nameof(PersonResponse.ReceiveNewsLetters);
                // Apply formatting to header row
                using (ExcelRange headerCells = worksheet.Cells[1, 1, 1, 8])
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
                    worksheet.Cells[rowIndex, 2].Value = person.Email;
                    if (person.DateOfBirth.HasValue)
                    {
                        worksheet.Cells[rowIndex, 3].Value = person.DateOfBirth.Value.ToString("yyyy-MM-dd");
                    }
                    else
                    {
                        worksheet.Cells[rowIndex, 3].Value = string.Empty;
                    }
                    worksheet.Cells[rowIndex, 4].Value = person.Age;
                    worksheet.Cells[rowIndex, 5].Value = person.Gender;
                    worksheet.Cells[rowIndex, 6].Value = person.Country;
                    worksheet.Cells[rowIndex, 7].Value = person.Address;
                    worksheet.Cells[rowIndex, 8].Value = person.ReceiveNewsLetters;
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
