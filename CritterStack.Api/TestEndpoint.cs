using CritterStack.Api.Saga;
using FluentValidation;
using Marten;
using Microsoft.AspNetCore.Mvc;
using Wolverine;
using Wolverine.Http;
using ZiggyCreatures.Caching.Fusion;

namespace CritterStack.Api;

public static class TestEndpoint
{
    public record Response(string Test);
    
    [Tags("Test")]
    [WolverineGet("/api/test"), EndpointName("CreateOrder")]
    [EndpointSummary("Create new order")]
    [EndpointDescription("Validates and persists order aggregate")]

    public static async Task<Response> GetAsync(IFusionCache cache)
    {
        var result =  await cache.GetOrSetAsync("test", "test");
        return new Response(result);
    }

    [EmptyResponse]
    [WolverinePost("/api/reservation")]
    public static OrderSaga.StartOrder Post()
    {
        var orderId = Guid.NewGuid().ToString();
        return new OrderSaga.StartOrder(orderId);
    }
    
    [EmptyResponse]
    [WolverinePost("/api/complete")]
    public static OrderSaga.CompleteOrder Post([AsParameters] CompleteOrderQuery query)
    {
        return new OrderSaga.CompleteOrder(query.OrderId);
    }

    [WolverineGet("/api/all")]
    public static Task<IReadOnlyList<OrderSaga.Order>> GetAsync(IQuerySession session)
    {
        return session.Query<OrderSaga.Order>().ToListAsync();
    }
    
    
}

public class CompleteOrderQuery
{
    [FromQuery]
    public string OrderId { get; set; }

    public class CompleteOrderQueryValidator : AbstractValidator<CompleteOrderQuery>
    {
        public CompleteOrderQueryValidator()
        {
            RuleFor(q => q.OrderId).NotNull().NotEmpty();
        }
    }
}