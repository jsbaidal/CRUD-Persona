var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.WithOrigins("http://localhost:5173").AllowAnyMethod().AllowAnyHeader());
});

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();
app.UseCors();

var dbPath = Path.Combine(builder.Environment.ContentRootPath, "personas.txt");

List<Persona> LeerTodas()
{
    if (!File.Exists(dbPath)) return [];
    return File.ReadAllLines(dbPath)
        .Where(l => l.Length > 0)
        .Select(l =>
        {
            var p = l.Split('|');
            return new Persona(int.Parse(p[0]), p[1], p[2], int.Parse(p[3]));
        })
        .ToList();
}

void GuardarTodas(List<Persona> personas)
{
    var lineas = personas.Select(p => $"{p.Id}|{p.Nombre}|{p.Email}|{p.Edad}");
    File.WriteAllLines(dbPath, lineas);
}

app.MapGet("/api/personas", () => LeerTodas());

app.MapGet("/api/personas/{id:int}", (int id) =>
{
    var persona = LeerTodas().FirstOrDefault(p => p.Id == id);
    return persona is not null ? Results.Ok(persona) : Results.NotFound();
});

app.MapPost("/api/personas", (PersonaInput input) =>
{
    var personas = LeerTodas();
    var nuevoId = personas.Count == 0 ? 1 : personas.Max(p => p.Id) + 1;
    var nueva = new Persona(nuevoId, input.Nombre, input.Email, input.Edad);
    personas.Add(nueva);
    GuardarTodas(personas);
    return Results.Created($"/api/personas/{nueva.Id}", nueva);
});

app.MapPut("/api/personas/{id:int}", (int id, PersonaInput input) =>
{
    var personas = LeerTodas();
    var index = personas.FindIndex(p => p.Id == id);
    if (index == -1) return Results.NotFound();
    personas[index] = new Persona(id, input.Nombre, input.Email, input.Edad);
    GuardarTodas(personas);
    return Results.Ok(personas[index]);
});

app.MapDelete("/api/personas/{id:int}", (int id) =>
{
    var personas = LeerTodas();
    var eliminadas = personas.RemoveAll(p => p.Id == id);
    if (eliminadas == 0) return Results.NotFound();
    GuardarTodas(personas);
    return Results.NoContent();
});

app.Run();

record Persona(int Id, string Nombre, string Email, int Edad);
record PersonaInput(string Nombre, string Email, int Edad);
