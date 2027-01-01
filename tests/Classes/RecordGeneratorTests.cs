using System;
using openrmf_msg_audit.Classes;
using Xunit;

namespace tests.Classes;

public class RecordGeneratorTests
{
    [Fact]
    public void GetNATSOptions_ConfiguresConnectionAndReconnectPolicy()
    {
        var options = RecordGenerator.GetNATSOptions();

        Assert.Equal(Environment.GetEnvironmentVariable("NATSSERVERURL"), options.Url);
        Assert.Equal("openrmf-msg-audit", options.Name);
        Assert.Equal(-1, options.MaxReconnectRetry);
        Assert.Equal(TimeSpan.FromSeconds(2), options.ReconnectWaitMin);
        Assert.Equal(TimeSpan.FromSeconds(2), options.ReconnectWaitMax);
        Assert.Equal(TimeSpan.Zero, options.ReconnectJitter);
    }
}
