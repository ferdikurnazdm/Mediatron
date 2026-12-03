using Mediatron.SourceGenerators.Models;

namespace Mediatron.SourceGenerators.UnitTest.Emitters;

public sealed partial class RequestEmitterTests
{
    private static RequestDescriptor CreateRequest()
        => new("global::Application.Query", "int", "Identity");
}
