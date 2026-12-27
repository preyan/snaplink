using SnapLink.Api.Services;

namespace SnapLink.Tests;

public class Base62EncoderTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(61)]
    [InlineData(62)]
    [InlineData(long.MaxValue)]
    public void EncodeDecodeRoundTrips(long value)
    {
        Assert.Equal(value, Base62Encoder.Decode(Base62Encoder.Encode(value)));
    }

    [Fact]
    public void EncodeUsesExpectedAlphabetAtBoundaries()
    {
        Assert.Equal("10", Base62Encoder.Encode(62));
    }

    [Fact]
    public void DecodeRejectsInvalidCharacter()
    {
        Assert.Throws<ArgumentException>(() => Base62Encoder.Decode("!"));
    }

    [Fact]
    public void EncodeRejectsNegativeValue()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Base62Encoder.Encode(-1));
    }
}
