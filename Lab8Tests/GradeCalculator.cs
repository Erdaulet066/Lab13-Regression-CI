
using System;

namespace Lab8Tests;

public static class GradeCalculator
{
    public static int GetGrade(int score)
    {
        if (score < 0 || score > 100)
        {
            throw new ArgumentOutOfRangeException(
                nameof(score),
                "Score must be between 0 and 100"
            );
        }

        // Намеренная регрессионная ошибка:
        // должно быть score < 50
        if (score < 51)
            return 2;

        if (score < 70)
            return 3;

        if (score < 90)
            return 4;

        return 5;
    }
}
