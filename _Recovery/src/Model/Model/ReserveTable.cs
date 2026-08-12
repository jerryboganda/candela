using System;
using System.Collections.Generic;

namespace Model;

public class ReserveTable
{
	private int _ReserveId;

	private DateTime _TransactionDate;

	private string _PersonName;

	private string _PersonAddress;

	private string _PersonEmail;

	private string _PhoneMobile;

	private string _PhoneOther;

	private DateTime _ReserveStartTime;

	private DateTime _ReserveEndTime;

	private int _NoOfPersons;

	private double _AdvancePayment;

	private string _Status;

	private string _Remarks;

	private int _ReservedBy;

	private int _ServedBy;

	private List<ReserveTableDetail> _ListOfReservedTables;

	private ReserveTableDetail _ReservedTables;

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

	public DateTime TransactionDate
	{
		get
		{
			return _TransactionDate;
		}
		set
		{
			_TransactionDate = value;
		}
	}

	public string PersonName
	{
		get
		{
			return _PersonName;
		}
		set
		{
			_PersonName = value;
		}
	}

	public string PersonAddress
	{
		get
		{
			return _PersonAddress;
		}
		set
		{
			_PersonAddress = value;
		}
	}

	public string PersonEmail
	{
		get
		{
			return _PersonEmail;
		}
		set
		{
			_PersonEmail = value;
		}
	}

	public string PhoneMobile
	{
		get
		{
			return _PhoneMobile;
		}
		set
		{
			_PhoneMobile = value;
		}
	}

	public string PhoneOther
	{
		get
		{
			return _PhoneOther;
		}
		set
		{
			_PhoneOther = value;
		}
	}

	public DateTime ReserveStartTime
	{
		get
		{
			return _ReserveStartTime;
		}
		set
		{
			_ReserveStartTime = value;
		}
	}

	public DateTime ReserveEndTime
	{
		get
		{
			return _ReserveEndTime;
		}
		set
		{
			_ReserveEndTime = value;
		}
	}

	public int NoOfPersons
	{
		get
		{
			return _NoOfPersons;
		}
		set
		{
			_NoOfPersons = value;
		}
	}

	public double AdvancePayment
	{
		get
		{
			return _AdvancePayment;
		}
		set
		{
			_AdvancePayment = value;
		}
	}

	public string Status
	{
		get
		{
			return _Status;
		}
		set
		{
			_Status = value;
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

	public int ReservedBy
	{
		get
		{
			return _ReservedBy;
		}
		set
		{
			_ReservedBy = value;
		}
	}

	public int ServedBy
	{
		get
		{
			return _ServedBy;
		}
		set
		{
			_ServedBy = value;
		}
	}

	public List<ReserveTableDetail> ListOfReservedTables
	{
		get
		{
			return _ListOfReservedTables;
		}
		set
		{
			_ListOfReservedTables = value;
		}
	}

	public ReserveTableDetail ReservedTables
	{
		get
		{
			return _ReservedTables;
		}
		set
		{
			_ReservedTables = value;
		}
	}

	public ReserveTable()
	{
		_ListOfReservedTables = new List<ReserveTableDetail>();
	}
}
