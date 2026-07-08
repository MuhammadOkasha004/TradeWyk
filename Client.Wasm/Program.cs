using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.AspNetCore.Components.Authorization;
using Tradewyk.Client.Wasm;
using Tradewyk.Client.Wasm.Auth;
using Tradewyk.Client.Wasm.ClientServices;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped<CustomAuthenticationStateProvider>();
builder.Services.AddScoped<AuthenticationStateProvider>(sp => sp.GetRequiredService<CustomAuthenticationStateProvider>());
builder.Services.AddAuthorizationCore();

builder.Services.AddScoped<AuthorizationMessageHandler>();

builder.Services.AddScoped(sp =>
{
    var inner = new HttpClientHandler();
    var handler = sp.GetRequiredService<AuthorizationMessageHandler>();
    handler.InnerHandler = inner;
    return new HttpClient(handler) { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) };
});

builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<ProductService>();
builder.Services.AddScoped<ProductCategoryService>();
builder.Services.AddScoped<ServiceService>();
builder.Services.AddScoped<ServiceCategoryService>();
builder.Services.AddScoped<ProviderServiceService>();
builder.Services.AddScoped<BookingService>();
builder.Services.AddScoped<ProductOrderService>();
builder.Services.AddScoped<ReviewService>();
builder.Services.AddScoped<NotificationService>();
builder.Services.AddScoped<FavoriteService>();
builder.Services.AddScoped<ProfileService>();
builder.Services.AddScoped<MediaService>();
builder.Services.AddScoped<ChatService>();
builder.Services.AddScoped<AdminDashboardService>();
builder.Services.AddScoped<SellerDashboardService>();
builder.Services.AddScoped<BuyerDashboardService>();
builder.Services.AddScoped<ManageUsersService>();

await builder.Build().RunAsync();
