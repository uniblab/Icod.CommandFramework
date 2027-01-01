namespace Icod.CommandFramework.Tests.Properties;

using Icod.CommandFramework.CommandLine;
using Xunit;

/// <summary>Verifies the assembly boundary between the command framework and the expression engine.</summary>
public sealed class AssemblyBoundaryTests {
	/// <summary>Ensures that applications can use the framework independently of Icod.Expressions.</summary>
	[Fact]
	public void FrameworkDoesNotDefineOrForwardRegularExpressions() {
		static bool IsExpressionType( Type type ) =>
			type.FullName?.StartsWith( "Icod.CommandFramework.RegularExpressions.", StringComparison.Ordinal ) ?? false;

		var assembly = typeof( OptionParser ).Assembly;

		Assert.DoesNotContain( assembly.DefinedTypes, IsExpressionType );
		Assert.DoesNotContain( assembly.GetForwardedTypes(), IsExpressionType );
		Assert.DoesNotContain( assembly.GetReferencedAssemblies(), reference => "Icod.Expressions" == reference.Name );
	}
}
