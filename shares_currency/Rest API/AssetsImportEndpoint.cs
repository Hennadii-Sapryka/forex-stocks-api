
using Microsoft.AspNetCore.Mvc;
using shares_currency.Interfaces;

namespace shares_currency.Rest_API
{
    public static class AssetsImportEndpoint
    {
        public static void Map(WebApplication app)
        {
            app.MapPost("/api/instruments/import", async (
                [FromServices] IInstrumentApiService apiService,
                [FromServices] IInstrumentParser parser,
                [FromServices] IInstrumentService service) =>
            {
                if (await service.HasDataAsync())
                {
                    return Results.Ok("Database already has data. Import skipped.");
                }

                var content = await apiService.GetInstrumentsJsonAsync();
                var dtos = parser.Parse(content);
                await service.SaveInstrumentsAsync(dtos);

                return Results.Ok("Imported successfully");
            });
        }
    }
}
