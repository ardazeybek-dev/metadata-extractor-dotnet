// Copyright (c) Drew Noakes and contributors. All Rights Reserved. Licensed under the Apache License, Version 2.0. See LICENSE in the project root for license information.

namespace MetadataExtractor.Formats.Wav;

/// <summary>Unit tests for <see cref="WavFormatHandler"/>.</summary>
public sealed class WavFormatHandlerTest
{
    // The "fmt " chunks were written by FFmpeg.

    [Fact]
    public void ExtensibleFormat()
    {
        var directory = Populate("FEFF060044AC0000C81C0C0012001800160018003F0000000100000000001000800000AA00389B71");

        Assert.Equal(24, directory.GetInt32(WavFormatDirectory.TagValidBitsPerSample));
        Assert.Equal(0x3Fu, directory.GetUInt32(WavFormatDirectory.TagChannelMask));
        Assert.Equal("0100000000001000800000AA00389B71", directory.GetDescription(WavFormatDirectory.TagSubformat));
    }

    [Theory]
    [InlineData("0200010044AC0000A3560000000404002000F407070000010000000200FF00000000C0004000F0000000CC0130FF880118FF")] // MS ADPCM
    [InlineData("1100010044AC00006D560000000404000200F907")] // IMA ADPCM
    [InlineData("5500010044AC000000000000800400000C00010002000000800401007105")] // MP3
    public void OtherFormatsHaveNoExtensibleTags(string fmt)
    {
        var directory = Populate(fmt);

        Assert.False(directory.HasError);
        Assert.Equal(44100u, directory.GetUInt32(WavFormatDirectory.TagSamplesPerSec));
        Assert.False(directory.ContainsTag(WavFormatDirectory.TagValidBitsPerSample));
        Assert.False(directory.ContainsTag(WavFormatDirectory.TagChannelMask));
        Assert.False(directory.ContainsTag(WavFormatDirectory.TagSubformat));
    }

    private static WavFormatDirectory Populate(string fmt)
    {
        var payload = Enumerable.Range(0, fmt.Length / 2).Select(i => Convert.ToByte(fmt.Substring(i * 2, 2), 16)).ToArray();
        var directory = new WavFormatDirectory();
        WavFormatHandler.Populate(directory, new SequentialByteArrayReader(payload, isMotorolaByteOrder: false), payload.Length);
        return directory;
    }
}
