using AmrodEcommerce.API.Services;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new()
    {
        Title       = "Amrod E-Commerce API",
        Version     = "v1",
        Description = "Product catalog and order management API for Amrod promotional products."
    });
    
    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
        c.IncludeXmlComments(xmlPath);
});


builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IOrderService, OrderService>();


builder.Services.AddCors(options =>
{
    options.AddPolicy("AmrodWebPolicy", policy =>
        policy.WithOrigins("http://localhost:5001", "https://localhost:7001")
              .AllowAnyHeader()
              .AllowAnyMethod());
});

var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "Amrod API v1"));
}

app.UseHttpsRedirection();
app.UseCors("AmrodWebPolicy");
app.UseAuthorization();
app.MapControllers();

app.Run();


public partial class Program { }
