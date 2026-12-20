using System;
using System.Collections.Generic;
using System.Text;
using ServiceContracts.DTO;
using ServiceContracts.Enums;
using System.Threading.Tasks;

namespace ServiceContracts
{
    /// <summary>
    /// Represents business logic for manipulating Person entity
    /// </summary>
    public interface IPersonsGetterService
    {
        /// <summary>
        /// Return all persons
        /// </summary>
        /// <returns>Returns a list of object of PersonResponse type</returns>
        Task<List<PersonResponse>> GetAllPersons();

        /// <summary>
        /// Returns the person object based on the given person id
        /// </summary>
        /// <param name="personID">Person id to search</param>
        /// <returns>Returns matching person object</returns>
        Task<PersonResponse?> GetPersonByPersonID(Guid? personID);

        /// <summary>
        /// Returns all person objects that matches with the given search criteria
        /// </summary>
        /// <param name="searchBy">Search by which field</param>
        /// <param name="searchString">String to search</param>
        /// <returns>Returns all person objects that matches with the given search criteria</returns>
        Task<List<PersonResponse>> GetFilteredPersons(string searchBy, string? searchString);

        /// <summary>
        /// Returns a MemoryStream containing all persons in CSV format
        /// </summary>
        /// <returns>MemoryStream containing CSV data of all persons</returns>
        Task<MemoryStream> GetPersonsCSV();

        /// <summary>
        /// Returns persons data in Excel format as a MemoryStream
        /// </summary>
        /// <returns>Returns persons data in Excel format</returns>
        Task<MemoryStream> GetPersonsExcel();
    }
}
