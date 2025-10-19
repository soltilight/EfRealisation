
using EfProject.Model;
using EfProject.SqlServer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EfProject
{
    internal class App1 : IDisposable
    {
        private readonly ICountries _countries;

        public App1(ICountries countries)
        {
            _countries = countries;
        }

        public void Run()
        {
            Console.WriteLine("Country Management System");
            Console.WriteLine("=======================");

            while (true)
            {
                Console.WriteLine("\nCommands: list | add | get | update | delete | exit");
                Console.Write("Enter command: ");

                try
                {
                    var command = Console.ReadLine()?.ToLower().Trim();

                    switch (command)
                    {
                        case "list":
                            ListCountries();
                            break;
                        case "add":
                            AddCountry();
                            break;
                        case "get":
                            GetCountry();
                            break;
                        case "update":
                            UpdateCountry();
                            break;
                        case "delete":
                            DeleteCountry();
                            break;
                        case "exit":
                            Console.WriteLine("Goodbye!");
                            return;
                        default:
                            Console.WriteLine("Unknown command. Try again.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error occurred: {ex.Message}");
                }
            }
        }

        private void ListCountries()
        {
            var countries = _countries.ListAll();
            if (countries.Count == 0)
            {
                Console.WriteLine("No countries found.");
                return;
            }

            Console.WriteLine("\nAll countries:");
            foreach (var country in countries)
            {
                Console.WriteLine(country);
            }
        }

        private void AddCountry()
        {
            try
            {
                Console.Write("Enter ShortName: ");
                var shortName = Console.ReadLine()?.Trim();
                if (string.IsNullOrEmpty(shortName))
                {
                    Console.WriteLine("ShortName cannot be empty.");
                    return;
                }

                Console.Write("Enter LongName: ");
                var longName = Console.ReadLine()?.Trim();
                if (string.IsNullOrEmpty(longName))
                {
                    Console.WriteLine("LongName cannot be empty.");
                    return;
                }

                Console.Write("Enter Alpha2Code: ");
                var alpha2Code = Console.ReadLine()?.Trim();
                if (string.IsNullOrEmpty(alpha2Code))
                {
                    Console.WriteLine("Alpha2Code cannot be empty.");
                    return;
                }

                Console.Write("Enter Alpha3Code: ");
                var alpha3Code = Console.ReadLine()?.Trim();
                if (string.IsNullOrEmpty(alpha3Code))
                {
                    Console.WriteLine("Alpha3Code cannot be empty.");
                    return;
                }

                Console.Write("Enter NumericCode: ");
                var numericCode = Console.ReadLine()?.Trim();
                if (string.IsNullOrEmpty(numericCode))
                {
                    Console.WriteLine("NumericCode cannot be empty.");
                    return;
                }

                Console.Write("Enter Population: ");
                if (!long.TryParse(Console.ReadLine(), out long population) || population <= 0)
                {
                    Console.WriteLine("Invalid Population.");
                    return;
                }

                Console.Write("Enter Area: ");
                if (!long.TryParse(Console.ReadLine(), out long area) || area <= 0)
                {
                    Console.WriteLine("Invalid Area.");
                    return;
                }

                var country = new Country
                {
                    ShortName = shortName,
                    LongName = longName,
                    Alpha2Code = alpha2Code,
                    Alpha3Code = alpha3Code,
                    NumericCode = numericCode,
                    Population = population,
                    Area = area
                };

                _countries.Insert(country);
                Console.WriteLine($"Country added successfully with ID: {country.Id}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error adding country: {ex.Message}");
            }
        }

        private void GetCountry()
        {
            Console.Write("Enter country ID: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Invalid ID.");
                return;
            }

            var country = _countries.SelectById(id);
            if (country == null)
            {
                Console.WriteLine($"Country with ID {id} not found.");
                return;
            }

            Console.WriteLine($"Found: {country}");
        }

        private void UpdateCountry()
        {
            Console.Write("Enter country ID to update: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Invalid ID.");
                return;
            }

            var existingCountry = _countries.SelectById(id);
            if (existingCountry == null)
            {
                Console.WriteLine($"Country with ID {id} not found.");
                return;
            }

            try
            {
                Console.Write($"Enter new ShortName [{existingCountry.ShortName}]: ");
                var shortName = Console.ReadLine()?.Trim();
                if (!string.IsNullOrEmpty(shortName))
                {
                    existingCountry.ShortName = shortName;
                }

                Console.Write($"Enter new LongName [{existingCountry.LongName}]: ");
                var longName = Console.ReadLine()?.Trim();
                if (!string.IsNullOrEmpty(longName))
                {
                    existingCountry.LongName = longName;
                }

                Console.Write($"Enter new Alpha2Code [{existingCountry.Alpha2Code}]: ");
                var alpha2Code = Console.ReadLine()?.Trim();
                if (!string.IsNullOrEmpty(alpha2Code))
                {
                    existingCountry.Alpha2Code = alpha2Code;
                }

                Console.Write($"Enter new Alpha3Code [{existingCountry.Alpha3Code}]: ");
                var alpha3Code = Console.ReadLine()?.Trim();
                if (!string.IsNullOrEmpty(alpha3Code))
                {
                    existingCountry.Alpha3Code = alpha3Code;
                }

                Console.Write($"Enter new NumericCode [{existingCountry.NumericCode}]: ");
                var numericCode = Console.ReadLine()?.Trim();
                if (!string.IsNullOrEmpty(numericCode))
                {
                    existingCountry.NumericCode = numericCode;
                }

                Console.Write($"Enter new Population [{existingCountry.Population}]: ");
                var populationInput = Console.ReadLine();
                if (!string.IsNullOrEmpty(populationInput) && long.TryParse(populationInput, out long population) && population > 0)
                {
                    existingCountry.Population = population;
                }

                Console.Write($"Enter new Area [{existingCountry.Area}]: ");
                var areaInput = Console.ReadLine();
                if (!string.IsNullOrEmpty(areaInput) && long.TryParse(areaInput, out long area) && area > 0)
                {
                    existingCountry.Area = area;
                }

                _countries.Update(existingCountry);
                Console.WriteLine("Country updated successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating country: {ex.Message}");
            }
        }

        private void DeleteCountry()
        {
            Console.Write("Enter country ID to delete: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Invalid ID.");
                return;
            }

            var country = _countries.SelectById(id);
            if (country == null)
            {
                Console.WriteLine($"Country with ID {id} not found.");
                return;
            }

            Console.WriteLine($"Are you sure you want to delete: {country}? (y/n)");
            var confirmation = Console.ReadLine()?.ToLower();
            if (confirmation == "y" || confirmation == "yes")
            {
                _countries.deleteById(id);
                Console.WriteLine("Country deleted successfully.");
            }
            else
            {
                Console.WriteLine("Deletion cancelled.");
            }
        }

        public void Dispose()
        {
            _countries.Dispose();
        }
    }
}