using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace Model;

[Serializable]
public class HankersResponseData
{
	public string Success;

	public string Message;

	public List<HankersResult> Result;

	[DebuggerNonUserCode]
	public HankersResponseData()
	{
	}
}
