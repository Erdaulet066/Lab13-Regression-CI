
using System;
using NUnit.Framework;

namespace Lab8Tests;

[TestFixture]
public class GradeCalculatorTests
{
    // ==========================================
    // SMOKE + REGRESSION
    // Основные функциональные проверки
    // ==========================================

    [Test]
    [Category("Smoke")]
    [Category("Regression")]
    [TestCase(25, 2)]
    [TestCase(60, 3)]
    [TestCase(80, 4)]
    [TestCase(95, 5)]
    public void EquivalenceClassTests(int score, int expected)
    {
        int actual = GradeCalculator.GetGrade(score);

        Assert.That(
            actual,
            Is.EqualTo(expected),
            $"Для {score} ожидалась оценка {expected}"
        );
    }

    // ==========================================
    // REGRESSION
    // Проверка граничных значений
    // ==========================================

    [Test]
    [Category("Regression")]
    [TestCase(0, 2)]
    [TestCase(1, 2)]
    [TestCase(48, 2)]
    [TestCase(49, 2)]
    [TestCase(50, 3)]
    [TestCase(51, 3)]
    [TestCase(68, 3)]
    [TestCase(69, 3)]
    [TestCase(70, 4)]
    [TestCase(71, 4)]
    [TestCase(88, 4)]
    [TestCase(89, 4)]
    [TestCase(90, 5)]
    [TestCase(91, 5)]
    [TestCase(99, 5)]
    [TestCase(100, 5)]
    public void BoundaryValueTests(int score, int expected)
    {
        int actual = GradeCalculator.GetGrade(score);

        Assert.That(
            actual,
            Is.EqualTo(expected),
            $"Ошибка на границе: {score}"
        );
    }

    // ==========================================
    // REGRESSION
    // Некорректные значения
    // ==========================================

    [Test]
    [Category("Regression")]
    [TestCase(-1)]
    [TestCase(-10)]
    [TestCase(101)]
    [TestCase(150)]
    public void InvalidScoreTests(int score)
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => GradeCalculator.GetGrade(score)
        );
    }
}
