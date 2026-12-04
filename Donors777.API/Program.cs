using Donors777.API.Constants;
using Donors777.API.Database;
using Donors777.API.Dtos.Common;
using Donors777.API.Services.CentrosDonacion;
using Donors777.API.Services.Donadores;
using Donors777.API.Services.SolicitudesSangre;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(options =>
    {
        // Los errores de validacion de los DTOs se devuelven con el mismo formato ResponseDto
        options.InvalidModelStateResponseFactory = context =>
        {
            var errores = context.ModelState
                .Where(e => e.Value != null && e.Value.Errors.Count > 0)
                .ToDictionary(
                    e => e.Key,
                    e => e.Value!.Errors.Select(x => x.ErrorMessage).ToArray()
                );

            return new BadRequestObjectResult(new ResponseDto<Dictionary<string, string[]>>
            {
                StatusCode = HttpStatusCode.BAD_REQUEST,
                Status = false,
                Message = ResponseMessageConstant.BAD_REQUEST,
                Data = errores
            });
        };
    });

builder.Services.AddDbContext<BloodDonationDbContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

builder.Services.AddScoped<IDonadorService, DonadorService>();
builder.Services.AddScoped<ISolicitudSangreService, SolicitudSangreService>();
builder.Services.AddScoped<ICentroDonacionService, CentroDonacionService>();

builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
