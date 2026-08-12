using System.Collections.Generic;
using System.Diagnostics;

namespace Model;

public class RedCardSwipeLst
{
	private List<RedCardSwipInfo> _logs;

	public List<RedCardSwipInfo> logs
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
	public RedCardSwipeLst()
	{
	}
}
