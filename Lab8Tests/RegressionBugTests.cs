
using NUnit.Framework;

namespace Lab8Tests;

[TestFixture]
public class RegressionBugTests
{
    [Test]
    [Category("Smoke")]
    [Category("Regression")]
    public void Score50_ShouldReturnGrade3()
    {
        int actual = GradeCalculator.GetGrade(50);

        Assert.That(
            actual,
            Is.EqualTo(3),
            "Регрессия: 50 баллов должны давать оценку 3"
        );
    }

    [Test]
    [Category("Regression")]
    public void Score49_ShouldReturnGrade2()
    {
        int actual = GradeCalculator.GetGrade(49);

        Assert.That(
            actual,
            Is.EqualTo(2),
            "49 баллов должны давать оценку 2"
        );
    }
}
