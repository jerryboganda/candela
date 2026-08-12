using System;
using System.Collections.Generic;
using System.Data;

namespace Model;

public class PhysicalInventoryChecks
{
	private int _PCheckID;

	private string _SessionSTR;

	private int _ShopID;

	private DateTime _CheckDate;

	private int _UserID;

	private string _Status;

	private List<PhysicalInventoryItems> _PhysicalInvItemsList;

	private DataTable _DetailTable;

	private string _PhyCheckIdsList;

	private bool _ImplementPhysicalAudit;

	private DataTable _STRsCollection;

	private string _SessionPath;

	private double _ExchangeRate;

	private ActivityLog _ActivityLog;

	public DataTable _dtScannedRFIDs;

	public string SessionSTR
	{
		get
		{
			return _SessionSTR;
		}
		set
		{
			_SessionSTR = value;
		}
	}

	public double ExchanageRate
	{
		get
		{
			return _ExchangeRate;
		}
		set
		{
			_ExchangeRate = value;
		}
	}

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

	public int PCheckID
	{
		get
		{
			return _PCheckID;
		}
		set
		{
			_PCheckID = value;
		}
	}

	public int ShopID
	{
		get
		{
			return _ShopID;
		}
		set
		{
			_ShopID = value;
		}
	}

	public DateTime CheckDate
	{
		get
		{
			return _CheckDate;
		}
		set
		{
			_CheckDate = value;
		}
	}

	public int UserID
	{
		get
		{
			return _UserID;
		}
		set
		{
			_UserID = value;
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

	public DataTable DetailTable
	{
		get
		{
			return _DetailTable;
		}
		set
		{
			_DetailTable = value;
		}
	}

	public List<PhysicalInventoryItems> PhysicalInvItemsList
	{
		get
		{
			return _PhysicalInvItemsList;
		}
		set
		{
			_PhysicalInvItemsList = value;
		}
	}

	public string PhyCheckIdsList
	{
		get
		{
			return _PhyCheckIdsList;
		}
		set
		{
			_PhyCheckIdsList = value;
		}
	}

	public bool ImplementPhysicalAudit
	{
		get
		{
			return _ImplementPhysicalAudit;
		}
		set
		{
			_ImplementPhysicalAudit = value;
		}
	}

	public DataTable STRsCollection
	{
		get
		{
			return _STRsCollection;
		}
		set
		{
			_STRsCollection = value;
		}
	}

	public string SessionPath
	{
		get
		{
			return _SessionPath;
		}
		set
		{
			_SessionPath = value;
		}
	}

	public DataTable dtScannedRFIDs
	{
		get
		{
			return _dtScannedRFIDs;
		}
		set
		{
			_dtScannedRFIDs = value;
		}
	}

	public PhysicalInventoryChecks()
	{
		_ExchangeRate = 1.0;
		_dtScannedRFIDs = new DataTable();
		_ActivityLog = new ActivityLog();
	}
}
