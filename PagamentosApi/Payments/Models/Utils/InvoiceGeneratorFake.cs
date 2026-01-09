public static class InvoiceNumberGenerator
{
    private static int _last = 1;

    public static string Generate()
    {
        return (_last++).ToString("000000");
    }
}

public static class FakeAccessKeyGenerator
{
    public static string Generate()
    {
        var r = new Random();
        return string.Concat(Enumerable.Range(0, 44).Select(_ => r.Next(0, 10).ToString()));
    }
}

public static class InvoiceSeriesGenerator
{
    public static int GetSeries() => 1; // série 1 padrão
}

public static class FakeProtocolGenerator
{
    public static string Generate()
    {
        var r = new Random();
        return "PR" + string.Concat(Enumerable.Range(0, 23).Select(_ => r.Next(0, 10).ToString()));
    }
}
