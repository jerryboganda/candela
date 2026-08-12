using System.Diagnostics;

namespace Model;

public class MasterSTRView
{
	private int _Master_STRID;

	public int Master_STRID
	{
		get
		{
			return _Master_STRID;
		}
		set
		{
			_Master_STRID = value;
		}
	}

	[DebuggerNonUserCode]
	public MasterSTRView()
	{
	}
}
