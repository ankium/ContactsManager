using System;
using System.Collections.Generic;
using System.Text;
using ContactsManager.Core.Domain.IdentityEntities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.SqlServer.Query.Internal;

namespace Entities
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, Guid>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public virtual DbSet<Person> Persons { get; set; }
        public virtual DbSet<Country> Countries { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Country>().ToTable("Countries");
            modelBuilder.Entity<Person>().ToTable("Persons");

            // Seed data for Countries
            string countriesJson = System.IO.File.ReadAllText(ResolveSeedFile("countries.json"));
            List<Country> countries = System.Text.Json.JsonSerializer.Deserialize<List<Country>>(countriesJson) ?? new List<Country>();

            foreach (Country country in countries)
            {
                modelBuilder.Entity<Country>().HasData(country);
            }

            // Seed data for Persons
            string personsJson = System.IO.File.ReadAllText(ResolveSeedFile("persons.json"));
            List<Person> persons = System.Text.Json.JsonSerializer.Deserialize<List<Person>>(personsJson) ?? new List<Person>();

            foreach (Person person in persons)
            {
                modelBuilder.Entity<Person>().HasData(person);
            }

            // Fluent API
            modelBuilder.Entity<Person>().Property(temp => temp.TIN)
                .HasColumnName("TaxIdentificationNumber")
                .HasColumnType("varchar(8)")
                .HasDefaultValue("ABC12345");

            //modelBuilder.Entity<Person>().HasCheckConstraint("CHK_TIN", "LEN(TaxIdentificationNumber) = 8");

            modelBuilder.Entity<Person>().ToTable(tableBuilder =>
                tableBuilder.HasCheckConstraint("CHK_TIN", "LEN(TaxIdentificationNumber) = 8"));

            //modelBuilder.Entity<Person>(entity => { 
            //    entity.HasOne<Country>(c => c.Country)
            //    .WithMany(p => p.Persons)
            //    .HasForeignKey(p => p.CountryID); 
            //});
        }

        private static string ResolveSeedFile(string fileName)
        {
            string[] candidates =
            {
                System.IO.Path.Combine(System.AppContext.BaseDirectory, fileName),
                System.IO.Path.Combine(System.IO.Directory.GetCurrentDirectory(), fileName),
                System.IO.Path.Combine(System.IO.Directory.GetCurrentDirectory(), "ContactsManager.UI", fileName)
            };

            foreach (string candidate in candidates)
            {
                if (System.IO.File.Exists(candidate))
                    return candidate;
            }

            throw new System.IO.FileNotFoundException($"Could not find seed file '{fileName}'.", fileName);
        }

        public List<Person> sp_GetAllPersons()
        {
            // Execute the stored procedure to get all persons
            List<Person> persons = this.Persons.FromSqlRaw("EXECUTE [dbo].[GetAllPersons]").ToList();
            return persons;
        }

        public int sp_InsertPerson(Person person)
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@PersonID", person.PersonID),
                new SqlParameter("@PersonName", person.PersonName),
                new SqlParameter("@Email", person.Email),
                new SqlParameter("@DateOfBirth", person.DateOfBirth),
                new SqlParameter("@Gender", person.Gender),
                new SqlParameter("@CountryID", person.CountryID),
                new SqlParameter("@Address", person.Address),
                new SqlParameter("@ReceiveNewsLetters", person.ReceiveNewsLetters)
            };
            // Execute the stored procedure to insert a person
            int result = this.Database.ExecuteSqlRaw(
                "EXECUTE [dbo].[InsertPerson] @PersonID, @PersonName, @Email, @DateOfBirth, @Gender, @CountryID, @Address, @ReceiveNewsLetters", parameters);
            return result;
        }
    }
}
