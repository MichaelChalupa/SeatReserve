namespace SeatReserve.Api.Apis
{
    public static class SeatReserveApi
    {
        public static IEndpointRouteBuilder MapCatalogApi(this IEndpointRouteBuilder app)
        {
            // RouteGroupBuilder for seat reserve endpoints
            //var api = app.MapGroup("api/orders").HasApiVersion(1.0);

            app.MapGet("/health", () => "Seat Reserve API is running.");

            return app;
        }
    }
}
