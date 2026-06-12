using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

using LocationAPI.Database;
using LocationAPI.Models;

namespace LocationAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class DistrictController : ControllerBase
    {
        private readonly DbConnection _db;

        public DistrictController(
            DbConnection db
        )
        {
            _db = db;
        }



        // ADD DISTRICT
        [HttpPost]

        public IActionResult AddDistrict(
            District district
        )
        {
            using var con =
                _db.GetConnection();

            con.Open();

            var cmd =
                new SqlCommand(

@"INSERT INTO District
(
DistrictName,
StateId
)

VALUES
(
@name,
@stateId
)",

con

);

            cmd.Parameters
                .AddWithValue(
                    "@name",
                    district.DistrictName
                );

            cmd.Parameters
                .AddWithValue(
                    "@stateId",
                    district.StateId
                );

            cmd.ExecuteNonQuery();

            return Ok(
                "District Added"
            );
        }




        // GET DISTRICT BY STATE
        [HttpGet("state/{stateId}")]

        public IActionResult GetDistrictByState(
            int stateId
        )
        {
            using var con =
                _db.GetConnection();

            con.Open();

            var cmd =
                new SqlCommand(

@"SELECT
DistrictId,
DistrictName,
StateId

FROM District

WHERE StateId=@id",

con

);

            cmd.Parameters
                .AddWithValue(
                    "@id",
                    stateId
                );

            var reader =
                cmd.ExecuteReader();

            var districts =
                new List<object>();

            while (
                reader.Read()
            )
            {
                districts.Add(

                    new
                    {
                        districtId =
                        reader["DistrictId"],

                        districtName =
                        reader["DistrictName"],

                        stateId =
                        reader["StateId"]
                    }

                );
            }

            return Ok(
                districts
            );
        }




        
        [HttpGet]

        public IActionResult GetDistrict()
        {
            using var con =
                _db.GetConnection();

            con.Open();

            var cmd =
                new SqlCommand(

@"

SELECT

d.DistrictId,

d.DistrictName,

s.StateId,
s.StateName,

c.CountryId,
c.CountryName

FROM District d

INNER JOIN State s

ON
d.StateId=s.StateId

INNER JOIN Country c

ON
s.CountryId=c.CountryId

",

con

);

            var reader =
                cmd.ExecuteReader();

            var list =
                new List<object>();

            while (
                reader.Read()
            )
            {
                list.Add(

                    new
                    {
                        districtId =
                        reader["DistrictId"],

                        districtName =
                        reader["DistrictName"],

                        stateId =
                        reader["StateId"],

                        stateName =
                        reader["StateName"],

                        countryId =
                        reader["CountryId"],

                        countryName =
                        reader["CountryName"]
                    }

                );
            }

            return Ok(
                list
            );
        }


        [HttpPut("{id}")]

        public IActionResult Update(
        int id,

        District district
        )
        {
            using var con =
            _db.GetConnection();

            con.Open();

            var cmd =
            new SqlCommand(

            @"

UPDATE District

SET

DistrictName=@name,

StateId=@state

WHERE

DistrictId=@id

",

            con

            );

            cmd.Parameters
            .AddWithValue(
            "@name",
            district.DistrictName
            );

            cmd.Parameters
            .AddWithValue(
            "@state",
            district.StateId
            );

            cmd.Parameters
            .AddWithValue(
            "@id",
            id
            );

            cmd.ExecuteNonQuery();

            return Ok(
            "Updated"
            );

        }



        [HttpDelete("{id}")]

        public IActionResult DeleteDistrict(
            int id
        )
        {
            using var con =
                _db.GetConnection();

            con.Open();

            var cmd =
                new SqlCommand(

@"DELETE
FROM District

WHERE DistrictId=@id",

con

);

            cmd.Parameters
                .AddWithValue(
                    "@id",
                    id
                );

            int rows =
                cmd.ExecuteNonQuery();

            if (
                rows == 0
            )
            {
                return NotFound(
                    "District not found"
                );
            }

            return Ok(
                "Deleted"
            );
        }
    }
}