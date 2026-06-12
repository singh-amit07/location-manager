using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

using LocationAPI.Database;
using LocationAPI.Models;

namespace LocationAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class StateController
        : ControllerBase
    {
        private readonly DbConnection _db;

        public StateController(
            DbConnection db)
        {
            _db = db;
        }

        [HttpPost]

        public IActionResult AddState(
            State state)
        {
            using var con =
                _db.GetConnection();

            con.Open();

            var cmd =
                new SqlCommand(
                @"INSERT INTO State
                (StateName,CountryId)

                VALUES
                (@name,@countryId)",
                con
                );

            cmd.Parameters
                .AddWithValue(
                "@name",
                state.StateName
                );

            cmd.Parameters
                .AddWithValue(
                "@countryId",
                state.CountryId
                );

            cmd.ExecuteNonQuery();

            return Ok(
                "State Added"
            );
        }


        [HttpGet("country/{countryId}")]
        public IActionResult GetStatesByCountry(int countryId)
        {
            using var con = _db.GetConnection();

            con.Open();

            var cmd = new SqlCommand(
                "SELECT * FROM State WHERE CountryId=@id",
                con
            );

            cmd.Parameters.AddWithValue(
                "@id",
                countryId
            );

            var reader = cmd.ExecuteReader();

            List<State> states = new();

            while (reader.Read())
            {
                states.Add(new State
                {
                    StateId =
                        Convert.ToInt32(
                            reader["StateId"]
                        ),

                    StateName =
                        reader["StateName"]
                        .ToString(),

                    CountryId =
                        Convert.ToInt32(
                            reader["CountryId"]
                        )
                });
            }

            return Ok(states);
        }
        [HttpGet]

        public IActionResult GetStates()
        {
            using var con =
                _db.GetConnection();

            con.Open();

            var cmd =
                new SqlCommand(
                "SELECT * FROM State",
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
                        StateId =
                        reader["StateId"],

                        StateName =
                        reader["StateName"],

                        CountryId =
                        reader["CountryId"]
                    }
                );
            }

            return Ok(list);
        }
    }
}
