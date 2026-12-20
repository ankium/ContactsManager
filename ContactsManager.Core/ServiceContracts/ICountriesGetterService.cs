using ServiceContracts.DTO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace ServiceContracts
{
    /// <summary>
    /// Represents business logic for manipulating Country entities. 
    /// </summary>
    public interface ICountriesGetterService
    {
        /// <summary>
        /// Returns all countries from the list of countries. This method retrieves a list of all country records currently stored in the system. It returns a list of CountryResponse objects, each representing a country with its unique identifier and name.
        /// </summary>
        /// <returns></returns>
        Task<List<CountryResponse>> GetAllCountries();

        /// <summary>
        /// Returns a country object from the list of countries based on the provided country ID. 
        /// </summary>
        /// <param name="countryID">This method takes a nullable Guid parameter representing the unique identifier of the country to retrieve.</param>
        /// <returns>If a country with the specified ID exists, it returns a CountryResponse object representing that country; otherwise, it returns null.</returns>
        Task<CountryResponse?> GetCountryByCountryID(Guid? countryID);
    }
}
