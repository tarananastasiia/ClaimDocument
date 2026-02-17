using ClaimDocument.Application.Claims.Commands.CreateClaim;
using ClaimDocument.Application.Claims.Commands.DeleteClaim;
using ClaimDocument.Application.Claims.Commands.SendClaim;
using ClaimDocument.Application.Claims.Commands.UpdateClaim;
using ClaimDocument.Application.Claims.DTOs;
using ClaimDocument.Application.Claims.Queries;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace ClaimDocument.Web.Endpoints;

public class Claims : EndpointGroupBase
{
    public override void Map(RouteGroupBuilder groupBuilder)
    {
        groupBuilder.MapGet(GetClaims).RequireAuthorization();
        groupBuilder.MapPost(CreateClaim).RequireAuthorization().DisableAntiforgery();
        groupBuilder.MapPut(CloseClaim, "{id}").RequireAuthorization();
        groupBuilder.MapDelete(SendClaim, "{id}").RequireAuthorization();
        groupBuilder.MapGet(GetClaimById, "{id}").RequireAuthorization();
    }

    public async Task<IResult> GetClaims(
        ISender sender,
        int pageNumber,
        int pageSize)
    {
        var claims = await sender.Send(
            new GetClaimsWithPaginationQuery(pageNumber, pageSize));

        return Results.Ok(claims);
    }

    public static async Task<Created<int>> CreateClaim(
        ISender sender,
        [FromForm] CreateClaimCommand command)
    {
        var id = await sender.Send(command);

        return TypedResults.Created($"/api/claims/{id}", id);
    }


    public async Task<Results<NoContent, BadRequest>> UpdateClaim(ISender sender, int id, UpdateClaimCommand command)
    {
        if (id != command.Id) return TypedResults.BadRequest();

        await sender.Send(command);

        return TypedResults.NoContent();
    }

    public async Task<NoContent> CloseClaim(ISender sender, int id)
    {
        await sender.Send(new DeleteClaimCommand(id));

        return TypedResults.NoContent();
    }

    public static async Task<IResult> SendClaim(
        ISender sender,
        int id)
    {
        var result = await sender.Send(new SendClaimCommand(id));

        if (!result)
            return Results.NoContent();

        return Results.BadRequest(result);
    }

    public async Task<Results<Ok<ClaimDto>, NotFound>> GetClaimById(
    ISender sender,
    int id)
    {
        var claim = await sender.Send(new GetClaimByIdQuery(id));

        if (claim is null)
            return TypedResults.NotFound();

        return TypedResults.Ok(claim);
    }
}
