using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using AEJ1l2HXek8M6gJJN1;

namespace WJsodFrYZttpDmmGoM;

internal class yYCYrW0823RYLfLdcS
{
	internal delegate void SFU4mbT3GMret7THonf(object o);

	internal static Module HB2iIENQy;

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void ka6NwvGGebeXk(int typemdt)
	{
		Type type = HB2iIENQy.ResolveType(33554432 + typemdt);
		FieldInfo[] fields = type.GetFields();
		foreach (FieldInfo fieldInfo in fields)
		{
			MethodInfo method = (MethodInfo)HB2iIENQy.ResolveMethod(fieldInfo.MetadataToken + 100663296);
			fieldInfo.SetValue(null, (MulticastDelegate)Delegate.CreateDelegate(type, method));
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public yYCYrW0823RYLfLdcS()
	{
		i8QO9lNqVxxLTYJrQy.otENwvGzqd1WB();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static yYCYrW0823RYLfLdcS()
	{
		i8QO9lNqVxxLTYJrQy.otENwvGzqd1WB();
		HB2iIENQy = typeof(yYCYrW0823RYLfLdcS).Assembly.ManifestModule;
	}
}
