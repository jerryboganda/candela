using System;

namespace Candela;

public class IndexEventArgs : EventArgs
{
	private string _Ids;

	public string IDs
	{
		get
		{
			return _Ids;
		}
		set
		{
			_Ids = value;
		}
	}

	public IndexEventArgs()
	{
	}

	public IndexEventArgs(string Ids)
	{
		_Ids = Ids;
	}
}
