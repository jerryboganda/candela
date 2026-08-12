using System.Collections.Generic;
using System.Diagnostics;

namespace Model;

public class ReceivedLog
{
	private List<DataLogForWebstore> _logs;

	public List<DataLogForWebstore> logs
	{
		get
		{
			return _logs;
		}
		set
		{
			_logs = value;
		}
	}

	[DebuggerNonUserCode]
	public ReceivedLog()
	{
	}
}
