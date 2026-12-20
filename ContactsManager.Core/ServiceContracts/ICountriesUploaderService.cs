using ServiceContracts.DTO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace ServiceContracts
{
    /// <summary>
    /// Represents business logic for manipulating Country entities. 
    /// </summary>
    public interface ICountriesUploaderService
    {

        /// <summary>
        /// Uploads countries from an excel file.
        /// </summary>
        /// <param name="file">The Excel file containing country data to upload.</param>
        /// <returns>The number of countries successfully uploaded.</returns>
        Task<int> UploadCountriesFromExcelFile(IFormFile file);

    }
}
