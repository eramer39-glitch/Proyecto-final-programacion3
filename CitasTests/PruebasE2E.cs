using Microsoft.Playwright;

namespace CitasTests;

[TestClass]
public class PruebasE2E : PageTest
{
    private const string BaseUrl = "http://localhost:5000";

    [TestMethod]
    public async Task Prueba01_LoginFallido()
    {
        await Page.GotoAsync($"{BaseUrl}/Account/Login");
        await Page.GetByLabel("Correo electrónico").FillAsync("incorrecto@citas.com");
        await Page.GetByLabel("Contraseña").FillAsync("incorrecta");
        await Page.GetByRole(AriaRole.Button, new() { Name = "Iniciar Sesión" }).ClickAsync();

        await Expect(Page.GetByRole(AriaRole.Alert)).ToContainTextAsync("Correo o contraseña incorrectos.");
    }

    [TestMethod]
    public async Task Prueba02_LoginExitoso()
    {
        await IniciarSesion();

        await Expect(Page).ToHaveURLAsync($"{BaseUrl}/Home/Index");
        await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "Dashboard" })).ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task Prueba03_CrearClienteYCita()
    {
        await IniciarSesion();

        await Page.GetByRole(AriaRole.Link, new() { Name = "Servicios" }).ClickAsync();
        var servicio = $"Consulta E2E {Guid.NewGuid():N}";
        await Page.GetByLabel("Nombre").FillAsync(servicio);
        await Page.GetByLabel("Precio").FillAsync("75");
        await Page.GetByLabel("Duración (minutos)").FillAsync("30");
        await Page.GetByRole(AriaRole.Button, new() { Name = "Guardar servicio" }).ClickAsync();

        await Page.GetByRole(AriaRole.Link, new() { Name = "Clientes" }).ClickAsync();
        var nombre = $"Cliente E2E {Guid.NewGuid():N}";
        var telefono = $"9{Random.Shared.Next(100000000, 999999999)}";
        await Page.GetByLabel("Nombre").FillAsync(nombre);
        await Page.GetByLabel("Teléfono").FillAsync(telefono);
        await Page.GetByLabel("Correo").FillAsync($"e2e{Guid.NewGuid():N}@example.com");
        await Page.GetByRole(AriaRole.Button, new() { Name = "Guardar cliente" }).ClickAsync();

        await Page.Locator("#menuPrincipal").GetByRole(AriaRole.Link, new() { Name = "Citas" }).ClickAsync();
        await Page.GetByLabel("Cliente").SelectOptionAsync(new SelectOptionValue { Label = nombre });
        await Page.GetByLabel("Servicio").SelectOptionAsync(new SelectOptionValue { Label = servicio });
        await Page.GetByLabel("Fecha y hora").FillAsync(DateTime.Now.AddDays(1).Date.AddHours(10).AddMinutes(Random.Shared.Next(0, 59)).ToString("yyyy-MM-ddTHH:mm"));
        await Page.GetByRole(AriaRole.Button, new() { Name = "Agendar cita" }).ClickAsync();

        await Expect(Page.GetByRole(AriaRole.Table)).ToContainTextAsync(nombre);
        await Expect(Page.GetByRole(AriaRole.Table)).ToContainTextAsync(servicio);
    }

    private async Task IniciarSesion()
    {
        await Page.GotoAsync($"{BaseUrl}/Account/Login");
        await Page.GetByLabel("Correo electrónico").FillAsync("admin@citas.com");
        await Page.GetByLabel("Contraseña").FillAsync("123456");
        await Page.GetByRole(AriaRole.Button, new() { Name = "Iniciar Sesión" }).ClickAsync();
    }
}
