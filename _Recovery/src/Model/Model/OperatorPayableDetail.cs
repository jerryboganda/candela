using System;

namespace Model;

public class OperatorPayableDetail
{
	private int _PayableID;

	private int _OperatorID;

	private double _JobID;

	private double _Qty;

	private double _Rate;

	private string _Comments;

	public int PayableID
	{
		get
		{
			return _PayableID;
		}
		set
		{
			_PayableID = value;
		}
	}

	public int OperatorID
	{
		get
		{
			return _OperatorID;
		}
		set
		{
			_OperatorID = value;
		}
	}

	public int JobID
	{
		get
		{
			return checked((int)Math.Round(_JobID));
		}
		set
		{
			_JobID = value;
		}
	}

	public double Qty
	{
		get
		{
			return _Qty;
		}
		set
		{
			_Qty = value;
		}
	}

	public double Rate
	{
		get
		{
			return _Rate;
		}
		set
		{
			_Rate = value;
		}
	}

	public string Comments
	{
		get
		{
			return _Comments;
		}
		set
		{
			_Comments = value;
		}
	}

	public OperatorPayableDetail()
	{
		_Comments = string.Empty;
	}
}
