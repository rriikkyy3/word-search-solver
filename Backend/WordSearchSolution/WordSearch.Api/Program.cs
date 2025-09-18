var builder = WebApplication.CreateBuilder(args);

// --- INICIO CÓDIGO CORS ---
var myAllowSpecificOrigins = "_myAllowSpecificOrigins";
builder.Services.AddCors(options =>
{
    options.AddPolicy(name: myAllowSpecificOrigins,
                      policy =>
                      {
                          policy.WithOrigins("http://localhost:4200") // El puerto de Angular
                                .AllowAnyHeader()
                                .AllowAnyMethod();
                      });
});
// --- FIN CÓDIGO CORS ---

builder.Services.AddControllers();

// --- REGISTRAR SERVICIO ---
builder.Services.AddScoped<WordSearch.Api.Services.IWordSearchService, WordSearch.Api.Services.WordSearchService>();
// ------------------------------------

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// --- APLICAR CORS ANTES DE LA AUTORIZACIÓN ---
app.UseCors(myAllowSpecificOrigins);
// ---------------------------------------------

app.UseAuthorization();

app.MapControllers();

app.Run();