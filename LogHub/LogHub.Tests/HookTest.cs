using System;
using System.Collections.Generic;
using System.IO;
using Xunit;
using LogHub.Importing;

namespace LogHub.Tests;

public class ImporterTests
{
    [Fact]
    public void Import_ShouldUseOverriddenValidationHook()
    {
        var importer = new TestImporter();

        var result = importer.Import();

        Assert.Equal(new[] { "valid data" }, result);
    }

    private sealed class TestImporter : TemplateMetricImporter
    {
        protected override IDisposable Open()
        {
            return new MemoryStream();
        }

        protected override IEnumerable<string> Read(IDisposable source)
        {
            return new[] { "valid data", "", "invalid" };
        }

        protected override string Parse(string item)
        {
            return item;
        }

        protected override bool Validate(string item)
        {
            return item == "valid data";
        }
    }
}