using FanCup26.Domain;

namespace FanCup26.Application.Services;

public static class PredictionScoring
{
    public static int EstimatePoints(UserPrediction prediction, AiMatchProjection aiProjection)
    {
        var points = 0;

        if (prediction.Winner == aiProjection.Pick)
        {
            points += 10;
        }

        if (Math.Abs(prediction.Goals - (int)Math.Round(aiProjection.ExpectedGoals)) <= 1)
        {
            points += 4;
        }

        if (prediction.ExtraTime == (aiProjection.ExtraTimeChance >= 25m))
        {
            points += 3;
        }

        if (prediction.Penalties == (aiProjection.PenaltiesChance >= 20m))
        {
            points += 3;
        }

        return points;
    }
}
