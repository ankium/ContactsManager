using ServiceContracts;
using ServiceContracts.DTO;
using Entities;
using Microsoft.AspNetCore.Http;
using OfficeOpenXml;
using RepositoryContracts;

namespace Services
{
    public class CountriesUploaderService : ICountriesUploaderService
    {
        // private field to store the list of countries
        private readonly ICountriesRepository _countriesRepository;

        // constructor
        public CountriesUploaderService(ICountriesRepository countriesRepository)
        {
            _countriesRepository = countriesRepository;
        }

        public async Task<int> UploadCountriesFromExcelFile(IFormFile file)
        {
            MemoryStream memoryStream = new MemoryStream();
            await file.CopyToAsync(memoryStream);
            int countriesAddedCount = 0;

            // Set the Non-commercial license context for EPPlus
            ExcelPackage.License.SetNonCommercialPersonal("ankium");
            using (ExcelPackage excelPackage = new ExcelPackage(memoryStream))
            {
                ExcelWorksheet worksheet = excelPackage.Workbook.Worksheets[0];
                int rowCount = worksheet.Dimension.Rows;
                for (int row = 2; row <= rowCount; row++)
                {
                    string countryName = worksheet.Cells[row, 1].Value?.ToString()?.Trim() ?? string.Empty;
                    if (!string.IsNullOrWhiteSpace(countryName) &&
                        await _countriesRepository.GetCountryByCountryName(countryName) == null)
                    {
                        Country country = new Country
                        {
                            //CountryID = Guid.NewGuid(),
                            CountryName = countryName
                        };
                        await _countriesRepository.AddCountry(country);
                        countriesAddedCount++;
                    }
                }
            }
            return countriesAddedCount;
        }
    }
}
