using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Productwebapp;
using System.Data;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
  
    private const string Token = "mysecrettoken123";

 
    private readonly string _connectionString =
        "Server=DESKTOP-O5E2J70;Database=login;Trusted_Connection=True;TrustServerCertificate=True;";

    [HttpPost("AddProduct")]
    public async Task<IActionResult> AddProduct([FromBody] ProductRequest request)
    {
        try
        {
          
            if (!Request.Headers.TryGetValue("Authorization", out var headerToken))
                return Unauthorized("Missing Authorization header");

            var incomingToken = headerToken.ToString().Trim();
            if (!incomingToken.Equals($"Bearer {Token}"))
                return Unauthorized("Invalid token");

           
            using SqlConnection conn = new SqlConnection(_connectionString);
            using SqlCommand cmd = new SqlCommand("AddProduct", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@ProductName", request.ProductName);
            cmd.Parameters.AddWithValue("@Description", request.Description);
            cmd.Parameters.AddWithValue("@Cost", request.Cost);
            cmd.Parameters.AddWithValue("@CategoryIds", string.Join(",", request.CategoryIds));

            await conn.OpenAsync();
            await cmd.ExecuteNonQueryAsync();

           
            return Ok(new { Message = "Product added successfully" });
        }
        catch (Exception ex)
        {
           
            return StatusCode(500, new { Error = ex.Message });
        }
    }
}
