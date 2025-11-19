using System.Net;
using System.Text.Json;
using EComPay.Domain.Exceptions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace EComPay.WebApi.Middleware
{
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionMiddleware> _log;

        public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> log)
        {
            _next = next;
            _log = log;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _log.LogError(ex, "Unhandled exception caught in middleware pipeline");
                await WriteErrorResponseAsync(context, ex);
            }
        }

        private static async Task WriteErrorResponseAsync(HttpContext ctx, Exception ex)
        {
            ctx.Response.ContentType = "application/json";

            object payload;
            int statusCode;

            switch (ex)
            {
                case StockShortageException shortage:
                    statusCode = (int)HttpStatusCode.BadRequest;
                    payload = new
                    {
                        error = new
                        {
                            code = "STOCK_SHORTAGE",
                            message = shortage.Message,
                            meta = new
                            {
                                itemId = shortage.ItemId,
                                required = shortage.Needed,
                                available = shortage.InStock
                            }
                        }
                    };
                    break;

                case PaymentProcessingException payment:
                    statusCode = (int)HttpStatusCode.PaymentRequired;
                    payload = new
                    {
                        error = new
                        {
                            code = "PAYMENT_PROCESSING_FAILED",
                            message = payment.Message
                        }
                    };
                    break;

                case BusinessRuleException rule:
                    statusCode = (int)HttpStatusCode.BadRequest;
                    payload = new
                    {
                        error = new
                        {
                            code = "BUSINESS_RULE_VIOLATION",
                            message = rule.Message
                        }
                    };
                    break;

                default:
                    statusCode = (int)HttpStatusCode.InternalServerError;
                    payload = new
                    {
                        error = new
                        {
                            code = "UNEXPECTED_ERROR",
                            message = "The server encountered an unexpected condition."
                        }
                    };
                    break;
            }

            ctx.Response.StatusCode = statusCode;

            var json = JsonSerializer.Serialize(payload, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            await ctx.Response.WriteAsync(json);
        }
    }
}
