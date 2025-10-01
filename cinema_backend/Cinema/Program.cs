using cinema;
using cinema.classi;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<CinemaDbContext>(options =>
    options.UseSqlite("Data Source=cinema.db"));

builder.Services.AddCors(options =>
{
    options.AddPolicy("AlllowAll", policy =>
    {
        policy
            .AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader();
    });
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<CinemaDbContext>();
    await dbContext.Database.EnsureCreatedAsync();
}

app.UseHttpsRedirection();

app.UseCors("AlllowAll");

app.MapGet("/api/proiezioni", async (CinemaDbContext db) =>
    await db.Proiezioni.ToListAsync());

app.MapGet("/api/proiezioni/{id}", (int id, CinemaDbContext db) =>
    {
        var proiezione = db.Proiezioni.Find(id);
        if (proiezione == null) return Results.NotFound();
        return Results.Ok(proiezione);
    });

app.MapGet("/api/biglietti-con-proiezioni", async (CinemaDbContext db) =>
{
    var result = await db.Biglietti
        .Include(b => b.Proiezione)          
        .Include(b => b.PostoAssegnato)     
        .Select(b => new
        {
            BigliettoId = b.Id,
            b.Uuid,
            b.DataOraAcquisto,
            b.Costo,
            Posto = $"{b.PostoAssegnato.Fila}{b.PostoAssegnato.Numero}",
            Sala = b.PostoAssegnato.Sala,
            ProiezioneId = b.ProiezioneRIF,
            ProiezioneTitolo = b.Proiezione.Titolo,
            ProiezioneOrario = b.Proiezione.DataOraProiezione,
            ProiezioneSala = b.Proiezione.Sala,
            ProiezioneLocandina = b.Proiezione.Locandina
        })
        .ToListAsync();

    return Results.Ok(result);
});

app.MapGet("/api/biglietti-con-proiezioni/{id}", async (int id, CinemaDbContext db) =>
{
    var result = await db.Biglietti
        .Include(b => b.Proiezione)
        .Include(b => b.PostoAssegnato) 
        .Where(b => b.Id == id)    
        .Select(b => new
        {
            BigliettoId = b.Id,
            b.Uuid,
            b.DataOraAcquisto,
            b.Costo,
            Posto = $"{b.PostoAssegnato.Fila}{b.PostoAssegnato.Numero}",
            Sala = b.PostoAssegnato.Sala,
            ProiezioneId = b.ProiezioneRIF,
            ProiezioneTitolo = b.Proiezione.Titolo,
            ProiezioneOrario = b.Proiezione.DataOraProiezione,
            ProiezioneSala = b.Proiezione.Sala,
            ProiezioneLocandina = b.Proiezione.Locandina
        })
        .FirstOrDefaultAsync();

    return Results.Ok(result);
});

app.MapPost("/api/proiezioni", (Proiezione proiezione, CinemaDbContext db) =>
{
    db.Proiezioni.Add(proiezione);
    db.SaveChanges();

    return Results.Created($"/proiezioni/{proiezione.Id}", proiezione);
});

app.MapDelete("/api/biglietti-con-proiezioni/{id}", (int id, CinemaDbContext db) =>
{
    var biglietti = db.Biglietti
        .Include(b => b.PostoAssegnato)
        .Where(b => b.Id == id)
        .ToList();

    if (biglietti.Count == 0) return Results.NotFound();

    var biglietto = biglietti[0];
    var posto = db.Posti.Find(biglietto.PostoAssegnato.Id);

    if (posto != null)
    {
        posto.Occupato = false;
    }

    db.Biglietti.Remove(biglietto);
    db.SaveChanges();
    return Results.Ok();
});

app.MapPatch("/api/proiezioni/{id}", (int id, Proiezione proiezioneInput, CinemaDbContext db) =>
{
    var proiezione = db.Proiezioni.Find(id);
    if (proiezione == null) return Results.NotFound();

    if (proiezioneInput.Titolo != null) proiezione.Titolo = proiezioneInput.Titolo;
    if (proiezioneInput.Durata > 0) proiezione.Durata = proiezioneInput.Durata;
    if (proiezioneInput.Genere != null) proiezione.Genere = proiezioneInput.Genere;
    if (proiezioneInput.Nazionalita != null) proiezione.Nazionalita = proiezioneInput.Nazionalita;
    if (proiezioneInput.Lingua != null) proiezione.Lingua = proiezioneInput.Lingua;
    if (proiezioneInput.Descrizione != null) proiezione.Descrizione = proiezioneInput.Descrizione;
    if (proiezioneInput.Sala != null) proiezione.Sala = proiezioneInput.Sala;
    if (proiezioneInput.DataOraProiezione != default) proiezione.DataOraProiezione = proiezioneInput.DataOraProiezione;
    if (proiezioneInput.Locandina != null) proiezione.Locandina = proiezioneInput.Locandina;

    db.SaveChanges();
    return Results.Ok(proiezione);
});

app.MapPost("/api/biglietti", async (Biglietto biglietto, CinemaDbContext db) =>
{
    var proiezione = await db.Proiezioni.FindAsync(biglietto.ProiezioneRIF);
    if (proiezione == null)
        return Results.NotFound("Proiezione non trovata");

    var tuttiPostiSala = await db.Posti
        .Where(p => p.Sala == proiezione.Sala)
        .ToListAsync();

    var posto = tuttiPostiSala.Find(p =>
        p.Fila == biglietto.PostoAssegnato.Fila &&
        p.Numero == biglietto.PostoAssegnato.Numero);

    if (posto == null)
        return Results.NotFound("Posto non trovato");

    if (posto.Occupato)
        return Results.BadRequest("Il posto è già occupato");

    biglietto.Id = 0;
    biglietto.Uuid = Guid.NewGuid().ToString();
    biglietto.DataOraAcquisto = DateTime.Now;
    biglietto.PostoAssegnato = posto;

    posto.Occupato = true;

    db.Biglietti.Add(biglietto);
    await db.SaveChangesAsync();

    return Results.Created($"/api/biglietti/{biglietto.Id}", biglietto);
});

// endpoint aggiuntivo per i posti occupati in una sala, eseguito prima di fare la post del biglietto
app.MapGet("/api/posti/occupati/{proiezioneId}", async (int proiezioneId, CinemaDbContext db) =>
{
    try
    {
        var postiOccupati = await db.Biglietti
            .Include(b => b.PostoAssegnato)
            .Where(b => b.ProiezioneRIF == proiezioneId)
            .Select(b => new
            {
                b.PostoAssegnato.Fila,
                b.PostoAssegnato.Numero,
                b.PostoAssegnato.Sala
            })
            .ToListAsync();

        return Results.Ok(postiOccupati);
    }
    catch (Exception ex)
    {
        return Results.Problem($"Errore: {ex.Message}");
    }
});

// endpoint aggiuntivo di inzializzazione delle sale
// app.MapPost("/api/init", async (CinemaDbContext db) =>
// {
//     if (!await db.Posti.AnyAsync())
//     {
//         for (char sala = 'A'; sala <= 'C'; sala++)
//         {
//             for (char fila = 'A'; fila <= 'E'; fila++)
//             {
//                 for (int numero = 1; numero <= 10; numero++)
//                 {
//                     db.Posti.Add(new Posto
//                     {
//                         Sala = sala.ToString(),
//                         Fila = fila.ToString(),
//                         Numero = numero,
//                         Occupato = false
//                     });
//                 }
//             }
//         }
//         await db.SaveChangesAsync();
//     }
//     return Results.Ok("Database inizializzato");
// });

app.Run();
