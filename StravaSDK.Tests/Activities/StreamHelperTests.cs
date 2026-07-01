using StravaSDK.Activities.Models;

namespace StravaSDK.Tests.Activities;

[TestFixture]
public class StreamHelperTests
{
    [Test]
    public void ValidateAndCreateStreamRequest_FiltersUnknownStreamType()
    {
        var streamTypes = Enum.GetValues<StreamType>();

        var validated = StreamHelper.ValidateAndCreateStreamRequest(streamTypes, "activity");

        Assert.That(validated, Does.Not.Contain(StreamType.Unknown));
        Assert.That(validated, Is.EquivalentTo(StreamHelper.GetAllActivityStreamTypes()));
    }
}
