using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLMERGXLib;

[TypeIdentifier("9aba0b5a-26ba-4885-bdf2-fe00f372a452", "SQLMERGXLib._SQLMergeEvents_StatusEventHandler")]
[CompilerGenerated]
public delegate STATUS_RETURN_CODE _SQLMergeEvents_StatusEventHandler([In][MarshalAs(UnmanagedType.BStr)] string Message, [In] int Percent);
