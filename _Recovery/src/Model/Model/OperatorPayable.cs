using System;
using System.Collections.Generic;

namespace Model;

public class OperatorPayable
{
	private int _PayableID;

	private int _WOrkOrderID;

	private int _GTNID;

	private double _GTNQty;

	private string _Comments;

	private DateTime _CreatedDate;

	private int _EnteredUserID;

	private DateTime _EnteredDate;

	private int _EditedUserID;

	private DateTime _EditedDate;

	private List<OperatorPayableDetail> _ListOfOperatorPayableDetail;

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

	public int WorkOrderID
	{
		get
		{
			return _WOrkOrderID;
		}
		set
		{
			_WOrkOrderID = value;
		}
	}

	public int GTNID
	{
		get
		{
			return _GTNID;
		}
		set
		{
			_GTNID = value;
		}
	}

	public double GTNQty
	{
		get
		{
			return _GTNQty;
		}
		set
		{
			_GTNQty = value;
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

	public DateTime CreatedDate
	{
		get
		{
			return _CreatedDate;
		}
		set
		{
			_CreatedDate = value;
		}
	}

	public int EnteredUserID
	{
		get
		{
			return _EnteredUserID;
		}
		set
		{
			_EnteredUserID = value;
		}
	}

	public DateTime EnteredDate
	{
		get
		{
			return _EnteredDate;
		}
		set
		{
			_EnteredDate = value;
		}
	}

	public int EditedUserID
	{
		get
		{
			return _EditedUserID;
		}
		set
		{
			_EditedUserID = value;
		}
	}

	public DateTime EditedDate
	{
		get
		{
			return _EditedDate;
		}
		set
		{
			_EditedDate = value;
		}
	}

	public List<OperatorPayableDetail> ListOfOperatorPayableDetail
	{
		get
		{
			return _ListOfOperatorPayableDetail;
		}
		set
		{
			_ListOfOperatorPayableDetail = value;
		}
	}

	public OperatorPayable()
	{
		_Comments = string.Empty;
	}
}
