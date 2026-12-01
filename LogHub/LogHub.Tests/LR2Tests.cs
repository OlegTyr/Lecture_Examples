using System.Collections.Generic;
using System.Linq;
using Xunit;
using Xunit.Abstractions;
using Xunit.Sdk;
using LogHub.Configuration;

namespace LogHub.Tests;

[TestCaseOrderer("LogHub.Tests.AlphabeticalOrderer", "LogHub.Tests")]
public class LR2Tests
{
    [Fact]
    public void A_ClassicSingleton_SetValue_ShouldStoreValue()
    {
        var config = ClassicConfigService.Instance;

        config.SetValue("theme", "dark");

        Assert.Equal("dark", config.GetValue("theme"));
    }

    [Fact(Skip = "Демонстрация проблемы Singleton: состояние сохраняется между тестами")]
    public void B_ClassicSingleton_GetValue_ShouldReturnNull_WhenKeyWasNotSet()
    {
        var config = ClassicConfigService.Instance;

        Assert.Null(config.GetValue("theme"));
    }

    [Fact]
    public void C_ClassicSingleton_SetValue_ShouldOverwriteValue()
    {
        var config = ClassicConfigService.Instance;

        config.SetValue("theme", "dark");
        config.SetValue("theme", "light");

        Assert.Equal("light", config.GetValue("theme"));
    }

    [Fact]
    public void D_LazySingleton_SetValue_ShouldStoreValue()
    {
        var config = LazyConfigService.Instance;

        config.SetValue("theme", "dark");

        Assert.Equal("dark", config.GetValue("theme"));
    }

    [Fact]
    public void E_LazySingleton_SetValue_ShouldOverwriteValue()
    {
        var config = LazyConfigService.Instance;

        config.SetValue("theme", "dark");
        config.SetValue("theme", "light");

        Assert.Equal("light", config.GetValue("theme"));
    }

    [Fact]
    public void F_RegularConfigService_ShouldStoreValue()
    {
        var config = new ConfigService();

        config.SetValue("theme", "dark");

        Assert.Equal("dark", config.GetValue("theme"));
    }

    [Fact]
    public void G_RegularConfigService_NewInstance_ShouldHaveEmptyState()
    {
        var config = new ConfigService();

        Assert.Null(config.GetValue("theme"));
    }
}

public class AlphabeticalOrderer : ITestCaseOrderer
{
    public IEnumerable<TTestCase> OrderTestCases<TTestCase>(
        IEnumerable<TTestCase> testCases)
        where TTestCase : ITestCase
    {
        return testCases.OrderBy(
            testCase => testCase.TestMethod.Method.Name);
    }
}
