namespace GolfProgress.Api.Dtos.Rounds;

public record HoleResponse(int Id, int HoleNumber, int Par, int? Score);

public record RoundResponse(
    int Id,
    string CourseName,
    DateOnly Date,
    decimal HandicapAtTime,
    int TotalPar,
    List<HoleResponse> Holes);
    
public record RoundSummaryResponse(
    int Id,
    string CourseName,
    DateOnly Date,
    int HoleCount,
    int TotalPar);