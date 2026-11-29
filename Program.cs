namespace CarSiteDemo
{
    class Program()
    {
        public static void Main(string[] args) 
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllers();

            builder.Services.AddCors((options) =>
            {
                options.AddPolicy("BrandMSCors", builder => {
                    builder.WithOrigins(["http://localhost:4200"])
                    .AllowAnyMethod()
                    .AllowAnyHeader();
                });
            });

            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI(options => {
                    options.SwaggerEndpoint("/swagger/v1/swagger.json", "API V1");
                    options.RoutePrefix = string.Empty;
                });
            }

             app.UseCors("BrandMSCors");


            app.MapControllers();

            app.Run();
        }
    }
}
