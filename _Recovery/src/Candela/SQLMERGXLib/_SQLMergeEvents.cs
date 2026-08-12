using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLMERGXLib;

[ComImport]
[CompilerGenerated]
[TypeIdentifier]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("012C26B1-AECC-4E4F-8ED2-3C172966A40F")]
public interface _SQLMergeEvents
{
	[PreserveSig]
	[DispId(1)]
	STATUS_RETURN_CODE Status([In][MarshalAs(UnmanagedType.BStr)] string Message, [In] int Percent);
}
