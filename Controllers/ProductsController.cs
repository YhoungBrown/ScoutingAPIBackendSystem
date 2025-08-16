using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ScoutingApplication.Models;
using System.Data.SqlClient;

namespace ScoutingApplication.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly string connectionString;
        public ProductsController(IConfiguration configuration)
        {
            // Constructor logic can be added here if needed
            connectionString = configuration["ConnectionStrings:SqlServerDb"] ?? "";

        }


        [HttpPost]
        public IActionResult CreateProduct(ProductDto productDto)
        {
            try
            {
                using (var connection = new SqlConnection(connectionString))
                { 
                    connection.Open();

                    var sql = "INSERT INTO Products" +
                        "(Name, Brand, Category, Price, Description) " +
                        "VALUES (@Name, @Brand, @Category, @Price, @Description)";

                    using (var command = new SqlCommand(sql, connection))
                    { 
                        command.Parameters.AddWithValue("@Name", productDto.Name);
                        command.Parameters.AddWithValue("@Brand", productDto.Brand);
                        command.Parameters.AddWithValue("@Category", productDto.Category);
                        command.Parameters.AddWithValue("@Price", productDto.Price);
                        command.Parameters.AddWithValue("@Description", productDto.Description);

                        command.ExecuteNonQuery();
                    }


                }
            }
            catch (Exception)
            {
                ModelState.AddModelError("Product", "Sorry, but we have an exception");
                return BadRequest(ModelState);
            }

            return Ok("Product Created Successfully");
        }

        [HttpGet]
        public IActionResult GetProducts()
        {
            List<Products> products = new List<Products>();
            try 
            {
                using (var connection = new SqlConnection(connectionString))
                { 
                    connection.Open();

                    var sql = "SELECT * FROM Products";
                    using (var command = new SqlCommand(sql, connection))
                    {
                        using (var reader = command.ExecuteReader())
                        { 
                            while (reader.Read())
                            {
                                var product = new Products
                                {
                                    Id = reader.GetInt32(0),
                                    Name = reader.GetString(1),
                                    Brand = reader.GetString(2),
                                    Category = reader.GetString(3),
                                    Price = reader.GetDecimal(4),
                                    Description = reader.GetString(5),
                                    CreatedAt = reader.GetDateTime(6)
                                };
                                products.Add(product);
                            }
                        }
                    }
                }
            } 
            catch (Exception)
            {
                ModelState.AddModelError("Product", "Sorry, but we have an exception");
                return BadRequest(ModelState);
            }
            return Ok(products);
        }


        [HttpGet("{id}")]
        public IActionResult GetProductById(int id)
        {
            Products product = new Products();

            try
            {
                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    var sql = "SELECT * FROM Products WHERE Id = @Id";

                    using (var command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@Id", id);

                        using (var reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                product.Id = reader.GetInt32(0);
                                product.Name = reader.GetString(1);
                                product.Brand = reader.GetString(2);
                                product.Category = reader.GetString(3);
                                product.Price = reader.GetDecimal(4);
                                product.Description = reader.GetString(5);
                                product.CreatedAt = reader.GetDateTime(6);
                            }
                            else
                            {
                                return NotFound($"Product with ID {id} not found.");
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                ModelState.AddModelError("Product", "Sorry, but we have an exception");
                return BadRequest(ModelState);
            }
            return Ok(product);
        }


        [HttpPut("{id}")]
        public IActionResult UpdateProduct(int id, ProductDto productDto)
        {
            try
            {
                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string sql = "UPDATE products SET name=@name, brand=@brand, category=@category, price=@price, description=@description WHERE id=@id";

                    using (var command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@name", productDto.Name);
                        command.Parameters.AddWithValue("@brand", productDto.Brand);
                        command.Parameters.AddWithValue("@category", productDto.Category);
                        command.Parameters.AddWithValue("@price", productDto.Price);
                        command.Parameters.AddWithValue("@description", productDto.Description);
                        command.Parameters.AddWithValue("@id", id);

                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception)
            {
                ModelState.AddModelError("Product", "Sorry, but we have an exception");
                return BadRequest(ModelState);
            }
            return Ok($"Product with id : {id} Updated Successfully");
        }


        [HttpDelete("{id}")]
        public IActionResult DeleteProduct(int id)
        {

            try
            {
                using (var connection = new SqlConnection(connectionString))
                { 
                    connection.Open();

                    string sql = "DELETE FROM Products WHERE Id = @Id";

                    using (var command = new SqlCommand(sql, connection))
                    { 
                        command.Parameters.AddWithValue("@Id", id);

                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception)
            {
                ModelState.AddModelError("Product", "Sorry, but we have an exception");
                return BadRequest(ModelState);
            }

            return Ok($"Product with id : {id} deleted successfully");
        }
    }
}
