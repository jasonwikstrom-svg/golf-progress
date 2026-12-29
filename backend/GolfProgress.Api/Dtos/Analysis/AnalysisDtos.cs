using GolfProgress.Api.Models;

namespace GolfProgress.Api.Dtos.Analysis;

public record CategoryResult(Category Category, decimal StrokesGained, int Shots);

public record ShotAnalysis(
    int HoleNumber,
    int ShotNumber,
    Lie Lie,
    decimal DistanceM,
    Category Category,
    bool Penalty,
    decimal StrokesGained);

public record RoundAnalysisResponse(
    int RoundId,
    string CourseName,
    DateOnly Date,
    decimal Handicap,
    int HolesLogged,
    int HoleCount,
    decimal Total,
    List<CategoryResult> Categories,
    Category? Weakest,
    List<ShotAnalysis> Shots);