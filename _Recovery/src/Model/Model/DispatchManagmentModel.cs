using System;

namespace Model;

public class DispatchManagmentModel
{
	private int _DispatchID;

	private string _GatePassNO;

	private string _BatchNO;

	private string _Quantity;

	private DateTime _Date;

	private int _TransType;

	private string _Remarks;

	private string _CNno;

	private string _receiveBy;

	private int _Shop;

	private decimal _Weight;

	private DateTime _DateDispatch;

	private ActivityLog _ActivityLog;

	public ActivityLog ActivityLog
	{
		get
		{
			return _ActivityLog;
		}
		set
		{
			_ActivityLog = value;
		}
	}

	public string receiveBy
	{
		get
		{
			return _receiveBy;
		}
		set
		{
			_receiveBy = value;
		}
	}

	public decimal Weight
	{
		get
		{
			return _Weight;
		}
		set
		{
			_Weight = value;
		}
	}

	public int Shop
	{
		get
		{
			return _Shop;
		}
		set
		{
			_Shop = value;
		}
	}

	public string CNno
	{
		get
		{
			return _CNno;
		}
		set
		{
			_CNno = value;
		}
	}

	public DateTime DateDispatch
	{
		get
		{
			return _DateDispatch;
		}
		set
		{
			_DateDispatch = value;
		}
	}

	public int DispatchID
	{
		get
		{
			return _DispatchID;
		}
		set
		{
			_DispatchID = value;
		}
	}

	public string GatePassNO
	{
		get
		{
			return _GatePassNO;
		}
		set
		{
			_GatePassNO = value;
		}
	}

	public string BatchNO
	{
		get
		{
			return _BatchNO;
		}
		set
		{
			_BatchNO = value;
		}
	}

	public string Quantity
	{
		get
		{
			return _Quantity;
		}
		set
		{
			_Quantity = value;
		}
	}

	public DateTime DispatchDate
	{
		get
		{
			return _Date;
		}
		set
		{
			_Date = value;
		}
	}

	public int TransType
	{
		get
		{
			return _TransType;
		}
		set
		{
			_TransType = value;
		}
	}

	public string Remarks
	{
		get
		{
			return _Remarks;
		}
		set
		{
			_Remarks = value;
		}
	}

	public DispatchManagmentModel()
	{
		_ActivityLog = new ActivityLog();
	}
}
