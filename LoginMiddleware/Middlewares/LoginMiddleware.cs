using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Primitives;

namespace LoginMiddleware.Middlewares
{
    // You may need to install the Microsoft.AspNetCore.Http.Abstractions package into your project
    public class LoginMiddleware
    {
        private readonly RequestDelegate _next;

        public LoginMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {

            if (context.Request.Path == "/" && HttpMethods.IsPost(context.Request.Method))
            {
                //Read the request body
                StreamReader reader = new StreamReader(context.Request.Body);
                string body = await reader.ReadToEndAsync();

                //Parse the request body from string into a Dictionary
                 Dictionary<string, StringValues> keyValuePairs = QueryHelpers.ParseQuery(body);
             
                 string? email = null;
                 string? password = null;

                if (keyValuePairs.ContainsKey("email"))
                {
                    email = keyValuePairs["email"][0];
                    context.Response.StatusCode = StatusCodes.Status200OK;
                }
                else
                {
                    context.Response.StatusCode = StatusCodes.Status400BadRequest;
                    await context.Response.WriteAsync("Invalid input for Username");
                }

                if (keyValuePairs.ContainsKey("Password"))
                {
                    password = keyValuePairs["Password"][0];
                    context.Response.StatusCode = StatusCodes.Status200OK;
                }
                else
                {
                    context.Response.StatusCode = StatusCodes.Status400BadRequest;
                    await context.Response.WriteAsync("Invalid input for Password");

                }

                if (!String.IsNullOrEmpty(email) && !String.IsNullOrEmpty(password))
                {
                    string Validemail = "admin@example.com";
                    string ValidPassword = "admin@123";
                    bool isValidLogin;

                    if (email == Validemail && password == ValidPassword)
                    {
                        isValidLogin = true;
                    }
                    else
                    {
                        isValidLogin = false;
                    }

                    if (isValidLogin)
                    {
                        context.Response.StatusCode = StatusCodes.Status200OK;
                        await context.Response.WriteAsync("Successful login");
                    }
                    else 
                    {
                       context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                        await context.Response.WriteAsync("Invalid login credentials");
                    }
                }
                else
                {
                    await _next(context);
                }
            }
        }
    }

    // Extension method used to add the middleware to the HTTP request pipeline.
    public static class LoginMiddlewareExtensions
    {
        public static IApplicationBuilder UseLoginMiddleware(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<LoginMiddleware>();
        }
    }
}