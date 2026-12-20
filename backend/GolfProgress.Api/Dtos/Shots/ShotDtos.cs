using GolfProgress.Api.Models;

namespace GolfProgress.Api.Dtos.Shots;

public record ShotRequest(decimal DistanceToHoleM, Lie Lie, bool Penalty);
public record SaveShotsRequest(List<ShotRequest> Shots);
public record ShotResponse(int ShotNumber, decimal DistanceToHoleM, Lie Lie, Category Category, bool Penalty);
public record HoleShotsResponse(int HoleNumber, int Par, int Score, List<ShotResponse> Shots);