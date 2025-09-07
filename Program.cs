var builder = WebApplication.CreateBuilder(args);

//Register HttpClient for AI

builder.Services.AddHttpClient("DeepSeekService", client =>
{
    var key = builder.Configuration["OpenRouterAIKey"];

    client.BaseAddress = new Uri("https://openrouter.ai/api/v1");
    client.DefaultRequestHeaders.Add("Authorization", $"Bearer {key}");
    client.DefaultRequestHeaders.Add("HTTP-Referer", "http://localhost");
    client.DefaultRequestHeaders.Add("Origin", "http://localhost");
    client.DefaultRequestHeaders.Add("X-Title", "OpenRouter DeepSeek .NET test");
    /*client.DefaultRequestHeaders.Add("Connection", "keep-alive");
    client.DefaultRequestHeaders.Add("Accept-Encoding", "gzip, deflate, br");
    client.DefaultRequestHeaders.Add("Accept-Language", "en-US,en;q=0.9");  
    client.DefaultRequestHeaders.Add("Cache-Control", "no-cache");
    client.DefaultRequestHeaders.Add("Pragma", "no-cache");
    client.DefaultRequestHeaders.Add("Sec-Fetch-Dest", "empty");
    client.DefaultRequestHeaders.Add("Sec-Fetch-Mode", "cors");
    client.DefaultRequestHeaders.Add("Sec-Fetch-Site", "same-site");
    client.DefaultRequestHeaders.Add("Accept", "application/json");
    client.DefaultRequestHeaders.Add("User-Agent", "DeepSeekClient/1.0");*/
       
    // Add any other default headers or configuration as needed
});


// Add services to the container.



builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{

    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
