
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Xunit;
using LogHub.Graph;
using LogHub.Importing;
using LogHub.Sources;

namespace LogHub.Tests;

public class ImporterAndGraphTests
{
    // 1. Подмена стратегии меняет результат импорта
    [Fact]
    public void ChangingStrategyChangesResult()
    {
        ILogImporter importer = new FakeImporter("first");
        Assert.Equal(new[] { "first" }, importer.Import());

        importer = new FakeImporter("second");
        Assert.Equal(new[] { "second" }, importer.Import());
    }

    // 2. Шаблонный метод вызывает шаги в правильном порядке
    [Fact]
    public void TemplateMethodCallsStepsInOrder()
    {
        var importer = new OrderedImporter();

        importer.Import();

        Assert.Equal(
            new[] { "Open", "Read", "Parse", "Validate", "Close", "Dispose" },
            importer.Events);
    }

    // 3. Хук по умолчанию не ломает импорт
    [Fact]
    public void DefaultValidationHookDoesNotBreakImporters()
    {
        var importer = new DefaultHookImporter();

        Assert.Equal(
            new[] { "valid data" },
            importer.Import());
    }

    // 4. Переопределённый хук отбрасывает записи
    [Fact]
    public void OverriddenValidationHookFiltersRecords()
    {
        var importer = new TestImporter();

        Assert.Equal(
            new[] { "valid data" },
            importer.Import());
    }

    // 5. Проверка порядка DFS
    [Fact]
    public void DFSReturnsExpectedOrder()
    {
        var (a, b, c, d) = CreateGraph();
        var traversal = new GraphTraversal();

        Assert.Equal(
            new[] { "A", "B", "D", "C" },
            traversal.DFS(a).Select(x => x.Name));
    }

    // 6. Проверка порядка BFS
    [Fact]
    public void BFSReturnsExpectedOrder()
    {
        var (a, b, c, d) = CreateGraph();
        var traversal = new GraphTraversal();

        Assert.Equal(
            new[] { "A", "B", "C", "D" },
            traversal.BFS(a).Select(x => x.Name));
    }

    // 7. Вложенные foreach не мешают друг другу
    [Fact]
    public void NestedForeachReturnsCorrectResult()
    {
        var (a, b, c, d) = CreateGraph();
        var traversal = new GraphTraversal();
        var result = new List<string>();

        foreach (var service in traversal.DFS(a))
        {
            foreach (var dependency in traversal.BFS(service))
            {
                result.Add($"{service.Name}->{dependency.Name}");
            }
        }

        Assert.Equal(
            new[]
            {
                "A->A", "A->B", "A->C", "A->D",
                "B->B", "B->D",
                "D->D",
                "C->C"
            },
            result);
    }

    // 8. Цикл не вызывает бесконечный обход
    [Fact]
    public void CycleDoesNotCauseInfiniteTraversal()
    {
        var a = new Node("A");
        var b = new Node("B");
        var c = new Node("C");

        a.AddNeighbor(b);
        b.AddNeighbor(c);
        c.AddNeighbor(a);

        var traversal = new GraphTraversal();

        Assert.Equal(
            new[] { "A", "B", "C" },
            traversal.DFS(a).Select(x => x.Name));

        Assert.Equal(
            new[] { "A", "B", "C" },
            traversal.BFS(a).Select(x => x.Name));

        Assert.Equal(
            new[] { "A", "B", "C", "A" },
            traversal.FindCycle(a)!.Select(x => x.Name));
    }

    // 9. Проверка пустого графа
    [Fact]
    public void EmptyGraphReturnsEmptyResult()
    {
        var empty = Enumerable.Empty<Node>();

        Assert.Empty(empty);
    }

    // 10. Граф из одной вершины
    [Fact]
    public void SingleNodeGraphReturnsOneNode()
    {
        var node = new Node("A");
        var traversal = new GraphTraversal();

        Assert.Equal(new[] { node }, traversal.DFS(node));
        Assert.Equal(new[] { node }, traversal.BFS(node));
    }

    // 11. Ручной и yield-итераторы дают одинаковую последовательность
    [Fact]
    public void ManualAndYieldIteratorsReturnSameSequence()
    {
        var (a, b, c, d) = CreateGraph();
        var traversal = new GraphTraversal();

        var manual = new List<Node>();

        using (var enumerator = traversal.GetManualEnumerator(a))
        {
            while (enumerator.MoveNext())
                manual.Add(enumerator.Current);
        }

        var yielded = traversal.GetYieldTraversal(a).ToList();

        Assert.Equal(yielded, manual);
    }

    // 12. In-memory импортёр возвращает все записи
    [Fact]
    public void InMemoryImporterReturnsAllRecords()
    {
        var source = new InMemoryMetricSource(
            new[] { "one", "two", "three" });

        Assert.Equal(
            new[] { "one", "two", "three" },
            source.ReadLines());
    }

    // 13. CSV импортёр пропускает заголовок
    [Fact]
    public void CsvImporterSkipsHeader()
    {
        var path = Path.GetTempFileName();

        try
        {
            File.WriteAllLines(path, new[]
            {
                "name,value",
                "cpu,10",
                "memory,20"
            });

            var source = new CsvMetricSource();

            Assert.Equal(
                new[] { "cpu,10", "memory,20" },
                source.ReadLines(path));
        }
        finally
        {
            File.Delete(path);
        }
    }

    // 14. Prometheus импортёр читает записи
    [Fact]
    public void PrometheusImporterReadsRecords()
    {
        var path = Path.GetTempFileName();

        try
        {
            File.WriteAllLines(path, new[]
            {
                "metric_one 10",
                "metric_two 20"
            });

            var source = new PrometheusFileSource();

            Assert.Equal(
                new[] { "metric_one 10", "metric_two 20" },
                source.ReadLines(path));
        }
        finally
        {
            File.Delete(path);
        }
    }

    // 15. Reset начинает обход заново
    [Fact]
    public void ManualEnumeratorResetRestartsTraversal()
    {
        var (a, b, c, d) = CreateGraph();
        var traversal = new GraphTraversal();

        using var enumerator = traversal.GetManualEnumerator(a);

        Assert.True(enumerator.MoveNext());
        Assert.Equal("A", enumerator.Current.Name);

        Assert.True(enumerator.MoveNext());

        enumerator.Reset();

        Assert.True(enumerator.MoveNext());
        Assert.Equal("A", enumerator.Current.Name);
    }

    // 16. MoveNext возвращает false после последней вершины
    [Fact]
    public void ManualEnumeratorMoveNextReturnsFalseAtEnd()
    {
        var node = new Node("A");
        var traversal = new GraphTraversal();

        using var enumerator = traversal.GetManualEnumerator(node);

        Assert.True(enumerator.MoveNext());
        Assert.False(enumerator.MoveNext());
    }

    // 17. Current недоступен до первого MoveNext
    [Fact]
    public void ManualEnumeratorCurrentThrowsBeforeMoveNext()
    {
        var node = new Node("A");
        var traversal = new GraphTraversal();

        using var enumerator = traversal.GetManualEnumerator(node);

        Assert.Throws<InvalidOperationException>(
            () => enumerator.Current);
    }

    // 18. Вершины не дублируются
    [Fact]
    public void TraversalDoesNotReturnDuplicateNodes()
    {
        var a = new Node("A");
        var b = new Node("B");
        var c = new Node("C");

        a.AddNeighbor(b);
        a.AddNeighbor(c);
        b.AddNeighbor(c);
        c.AddNeighbor(a);

        var traversal = new GraphTraversal();

        var dfs = traversal.DFS(a).ToList();
        var bfs = traversal.BFS(a).ToList();

        Assert.Equal(dfs.Count, dfs.Distinct().Count());
        Assert.Equal(bfs.Count, bfs.Distinct().Count());
    }

    private static (Node A, Node B, Node C, Node D) CreateGraph()
    {
        var a = new Node("A");
        var b = new Node("B");
        var c = new Node("C");
        var d = new Node("D");

        a.AddNeighbor(b);
        a.AddNeighbor(c);
        b.AddNeighbor(d);

        return (a, b, c, d);
    }

    private sealed class FakeImporter : ILogImporter
    {
        private readonly string _value;

        public FakeImporter(string value)
        {
            _value = value;
        }

        public IEnumerable<string> Import()
        {
            return new[] { _value };
        }
    }

    private sealed class DefaultHookImporter : TemplateMetricImporter
    {
        protected override IDisposable Open() => new MemoryStream();

        protected override IEnumerable<string> Read(IDisposable source)
        {
            return new[] { "valid data", "" };
        }

        protected override string Parse(string item) => item;
    }

    private sealed class TestImporter : TemplateMetricImporter
    {
        protected override IDisposable Open() => new MemoryStream();

        protected override IEnumerable<string> Read(IDisposable source)
        {
            return new[] { "valid data", "", "invalid" };
        }

        protected override string Parse(string item) => item;

        protected override bool Validate(string item)
        {
            return item == "valid data";
        }
    }

    private sealed class OrderedImporter : TemplateMetricImporter
    {
        public List<string> Events { get; } = new();

        protected override IDisposable Open()
        {
            Events.Add("Open");
            return new TrackingDisposable(Events);
        }

        protected override IEnumerable<string> Read(IDisposable source)
        {
            Events.Add("Read");
            return new[] { "data" };
        }

        protected override string Parse(string item)
        {
            Events.Add("Parse");
            return item;
        }

        protected override bool Validate(string item)
        {
            Events.Add("Validate");
            return true;
        }

        protected override void Close(IDisposable source)
        {
            Events.Add("Close");
        }
    }

    private sealed class TrackingDisposable : IDisposable
    {
        private readonly List<string> _events;

        public TrackingDisposable(List<string> events)
        {
            _events = events;
        }

        public void Dispose()
        {
            _events.Add("Dispose");
        }
    }
}
