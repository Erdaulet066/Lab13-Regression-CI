
using System;

namespace Lab8Tests;

public static class GradeCalculator
{
    public static int GetGrade(int score)
    {
        // Проверка допустимого диапазона
        if (score < 0 || score > 100)
        {
            throw new ArgumentOutOfRangeException(
                nameof(score),
                "Score must be between 0 and 100"
            );
        }

        // Оценка 2: от 0 до 49
        if (score < 50)
            return 2;

        // Оценка 3: от 50 до 69
        if (score < 70)
            return 3;

        // Оценка 4: от 70 до 89
        if (score < 90)
            return 4;

        // Оценка 5: от 90 до 100
        return 5;
    }
}
