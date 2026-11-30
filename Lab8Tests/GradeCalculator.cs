
namespace Lab8Tests;

public static class GradeCalculator
{
    public static int GetGrade(int score)
    {
        if (score < 0 || score > 100)
            throw new ArgumentOutOfRangeException(nameof(score),
                "Баллы должны быть от 0 до 100.");

        if (score < 50)
            return 2;

        if (score < 70)
            return 3;

        if (score < 90)
            return 4;

        return 5;
    }
}
