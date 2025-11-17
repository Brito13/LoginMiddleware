using LoginMiddleware.Middlewares;
using System;
using System.Net;
using static System.Net.WebRequestMethods;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();


app.UseLoginMiddleware();
app.Run(async (HttpContext context) => {
    await context.Response.WriteAsync("One of the key value pair is empty");
});
app.Run();
