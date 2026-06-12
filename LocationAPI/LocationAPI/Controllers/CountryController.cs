using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

using LocationAPI.Database;
using LocationAPI.Models;

namespace LocationAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class CountryController : ControllerBase
    {
        private readonly DbConnection _db;

        public CountryController(
            DbConnection db)
        {
            _db = db;
        }

        [HttpPost]

        public IActionResult AddCountry(
            Country country)
        {
            using var con =
                _db.GetConnection();

            con.Open();

            var cmd =
                new SqlCommand(
                "INSERT INTO Country(CountryName) VALUES(@name)",
                con
                );

            cmd.Parameters.AddWithValue(
                "@name",
                country.CountryName
            );

            cmd.ExecuteNonQuery();

            return Ok(
                "Country Added"
            );
        }

        [HttpGet("country/{countryId}")]

        public IActionResult GetStateByCountry(
int countryId)
        {
            using var con =
                _db.GetConnection();

            con.Open();

            var cmd =
                new SqlCommand(
                @"SELECT *
          FROM State
          WHERE CountryId=@id",
                con
                );

            cmd.Parameters
                .AddWithValue(
                "@id",
                countryId
                );

            var reader =
                cmd.ExecuteReader();

            var list =
                new List<object>();

            while (reader.Read())
            {
                list.Add(
                    new
                    {
                        StateId =
                        reader["StateId"],

                        StateName =
                        reader["StateName"]
                    }
                );
            }

            return Ok(list);
        }
        [HttpGet]

            public IActionResult GetCountries()
            {
                using var con =
                    _db.GetConnection();

                con.Open();

                var cmd =
                    new SqlCommand(
                    "SELECT * FROM Country",
                    con
                    );

                var reader =
                    cmd.ExecuteReader();

                var list =
                    new List<object>();

                while (reader.Read())
                {
                    list.Add(
                        new
                        {
                            CountryId =
                            reader["CountryId"],

                            CountryName =
                            reader["CountryName"]
                        }
                    );
                }

                return Ok(list);
            }
        }
    }

