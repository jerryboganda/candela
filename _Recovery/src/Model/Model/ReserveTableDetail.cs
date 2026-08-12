using System.Diagnostics;

namespace Model;

public class ReserveTableDetail
{
	private int _ReserveDetailId;

	private int _ReserveId;

	private int _TableId;

	public int ReserveDetailId
	{
		get
		{
			return _ReserveDetailId;
		}
		set
		{
			_ReserveDetailId = value;
		}
	}

	public int ReserveId
	{
		get
		{
			return _ReserveId;
		}
		set
		{
			_ReserveId = value;
		}
	}

	public int TableId
	{
		get
		{
			return _TableId;
		}
		set
		{
			_TableId = value;
		}
	}

	[DebuggerNonUserCode]
	public ReserveTableDetail()
	{
	}
}
