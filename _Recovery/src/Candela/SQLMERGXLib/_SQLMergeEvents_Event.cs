using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLMERGXLib;

[ComImport]
[Guid("9aba0b5a-26ba-4885-bdf2-fe00f372a452")]
[CompilerGenerated]
[ComEventInterface(typeof(_SQLMergeEvents), typeof(_SQLMergeEvents))]
[TypeIdentifier("9aba0b5a-26ba-4885-bdf2-fe00f372a452", "SQLMERGXLib._SQLMergeEvents_Event")]
public interface _SQLMergeEvents_Event
{
	event _SQLMergeEvents_StatusEventHandler Status;
}
