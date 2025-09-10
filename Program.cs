// In Program.cs

using Microsoft.EntityFrameworkCore;
using MyFirstApi.Data;
using MyFirstApi.Models;
// Add this using statement for MySQL
using Pomelo.EntityFrameworkCore.MySql.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// --- NEW: Read the connection string from appsettings.json ---
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// --- UPDATED: Register services and switch to MySQL ---
builder.Services.AddDbContext<ProductDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString))
);

var app = builder.Build();




// --- 4. CONFIGURE THE HTTP REQUEST PIPELINE (Middleware) ---
// This defines the sequence of steps a request goes through after it arrives at the server.
// The order of middleware is important.

app.UseHttpsRedirection();


// --- 5. DEFINE THE API ENDPOINTS ---
// This is where we map HTTP requests (GET, POST, PUT, DELETE) to specific C# functions.

// GET /products
// Fetches a list of all products from the database.
app.MapGet("/products", async (ProductDbContext db) =>
    await db.Products.ToListAsync());

// GET /products/{id}
// Fetches a single product by its unique ID.
app.MapGet("/products/{id}", async (int id, ProductDbContext db) =>
    await db.Products.FindAsync(id)
        is Product product
            ? Results.Ok(product) // If found, return 200 OK with the product
            : Results.NotFound()); // If not found, return 404 Not Found

// POST /products
// Creates a new product based on the JSON in the request body.
app.MapPost("/products", async (Product product, ProductDbContext db) =>
{
    db.Products.Add(product);
    await db.SaveChangesAsync();

    // Return a 201 Created status code with a link to the new resource.
    return Results.Created($"/products/{product.Id}", product);
});

// PUT /products/{id}
// Updates an existing product.
app.MapPut("/products/{id}", async (int id, Product inputProduct, ProductDbContext db) =>
{
    var productToUpdate = await db.Products.FindAsync(id);

    if (productToUpdate is null)
    {
        return Results.NotFound();
    }

    // Update the properties of the product found in the database.
    productToUpdate.Name = inputProduct.Name;
    productToUpdate.Price = inputProduct.Price;

    await db.SaveChangesAsync(); // Save the changes.
    return Results.NoContent(); // Return 204 No Content for a successful update.
});

// DELETE /products/{id}
// Deletes a product by its ID.
app.MapDelete("/products/{id}", async (int id, ProductDbContext db) =>
{
    if (await db.Products.FindAsync(id) is Product product)
    {
        db.Products.Remove(product);
        await db.SaveChangesAsync();
        return Results.Ok(product); // Return 200 OK with the deleted product.
    }

    return Results.NotFound();
});


// --- 6. RUN THE APPLICATION ---
// This starts the web server and makes it listen for incoming HTTP requests.
app.Run();