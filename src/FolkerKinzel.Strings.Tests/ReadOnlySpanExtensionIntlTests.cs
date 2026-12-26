using FolkerKinzel.Strings.Intls;

namespace FolkerKinzel.Strings.Tests;

[TestClass]
public class ReadOnlySpanExtensionIntlTests
{
    [TestMethod]
    public void ReplaceLineEndingsTest1()
    {
        Assert.AreEqual(0, ReadOnlySpanExtensionIntl.ReplaceLineEndings(ReadOnlySpan<char>.Empty, ReadOnlySpan<char>.Empty, Span<char>.Empty));
    }

    public void ReplaceLineEndingsTest2()
    {
        bool rFound = false;
        int outputLength = 0;

        ReadOnlySpanExtensionIntl.ReplaceLineEndings(ReadOnlySpan<char>.Empty, ReadOnlySpan<char>.Empty, Span<char>.Empty, ref rFound, ref outputLength);
        Assert.IsFalse(rFound);
        Assert.AreEqual(0, outputLength);
    }
}
