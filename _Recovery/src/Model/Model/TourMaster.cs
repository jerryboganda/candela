using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace Model;

public class TourMaster
{
	private int _ID;

	private string _TourCode;

	private string _POScODE;

	private DateTime _StartDate;

	private DateTime _EndDate;

	private int _CompanyID;

	private double _CompanyCommission;

	private int _LeaderID;

	private double _LeaderCommission;

	private bool _IsFreeLanceLeader;

	private int _GuideID;

	private double _GuideCommission;

	private bool _IsFreeLanceGuide;

	private int _DriverID;

	private double _DriverCommission;

	private bool _IsFreeLanceDriver;

	private int _TransportMode;

	private string _VehicleNumber;

	private string _VehicleDriverName;

	private double _TransportCommission;

	private List<TourDetail> _TourDetail;

	private ActivityLog _ActivityLog;

	private int _ShopID;

	private int _Status;

	private int _UserID;

	private int _CompanyCommisionID;

	private int _LeaderCommissionID;

	private int _GuideCommissionID;

	private int _DriverCommissionID;

	private int _VehicleCommissionID;

	public int ID
	{
		get
		{
			return _ID;
		}
		set
		{
			_ID = value;
		}
	}

	public string TourCode
	{
		get
		{
			return _TourCode;
		}
		set
		{
			_TourCode = value;
		}
	}

	public string POScODE
	{
		get
		{
			return _POScODE;
		}
		set
		{
			_POScODE = value;
		}
	}

	public DateTime StartDate
	{
		get
		{
			return _StartDate;
		}
		set
		{
			_StartDate = value;
		}
	}

	public DateTime EndDate
	{
		get
		{
			return _EndDate;
		}
		set
		{
			_EndDate = value;
		}
	}

	public int CompanyID
	{
		get
		{
			return _CompanyID;
		}
		set
		{
			_CompanyID = value;
		}
	}

	public double CompanyComission
	{
		get
		{
			return _CompanyCommission;
		}
		set
		{
			_CompanyCommission = value;
		}
	}

	public int LeaderID
	{
		get
		{
			return _LeaderID;
		}
		set
		{
			_LeaderID = value;
		}
	}

	public double LeaderCommission
	{
		get
		{
			return _LeaderCommission;
		}
		set
		{
			_LeaderCommission = value;
		}
	}

	public bool IsFreeLanceLeader
	{
		get
		{
			return _IsFreeLanceLeader;
		}
		set
		{
			_IsFreeLanceLeader = value;
		}
	}

	public int GuideID
	{
		get
		{
			return _GuideID;
		}
		set
		{
			_GuideID = value;
		}
	}

	public double GuideCommission
	{
		get
		{
			return _GuideCommission;
		}
		set
		{
			_GuideCommission = value;
		}
	}

	public bool IsFreeLanceGuide
	{
		get
		{
			return _IsFreeLanceGuide;
		}
		set
		{
			_IsFreeLanceGuide = value;
		}
	}

	public int DriverID
	{
		get
		{
			return _DriverID;
		}
		set
		{
			_DriverID = value;
		}
	}

	public double DriverCommission
	{
		get
		{
			return _DriverCommission;
		}
		set
		{
			_DriverCommission = value;
		}
	}

	public bool IsFreeLanceDriver
	{
		get
		{
			return _IsFreeLanceDriver;
		}
		set
		{
			_IsFreeLanceDriver = value;
		}
	}

	public int TransportMode
	{
		get
		{
			return _TransportMode;
		}
		set
		{
			_TransportMode = value;
		}
	}

	public string VehicleNumber
	{
		get
		{
			return _VehicleNumber;
		}
		set
		{
			_VehicleNumber = value;
		}
	}

	public string VehicleDriverName
	{
		get
		{
			return _VehicleDriverName;
		}
		set
		{
			_VehicleDriverName = value;
		}
	}

	public double TransportCommission
	{
		get
		{
			return _TransportCommission;
		}
		set
		{
			_TransportCommission = value;
		}
	}

	public List<TourDetail> TourDetail
	{
		get
		{
			return _TourDetail;
		}
		set
		{
			_TourDetail = value;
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

	public int Status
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

	public int CompanyCommisionID
	{
		get
		{
			return _CompanyCommisionID;
		}
		set
		{
			_CompanyCommisionID = value;
		}
	}

	public int LeaderCommissionID
	{
		get
		{
			return _LeaderCommissionID;
		}
		set
		{
			_LeaderCommissionID = value;
		}
	}

	public int GuideCommissionID
	{
		get
		{
			return _GuideCommissionID;
		}
		set
		{
			_GuideCommissionID = value;
		}
	}

	public int DriverCommissionID
	{
		get
		{
			return _DriverCommissionID;
		}
		set
		{
			_DriverCommissionID = value;
		}
	}

	public int VehicleCommissionID
	{
		get
		{
			return _VehicleCommissionID;
		}
		set
		{
			_VehicleCommissionID = value;
		}
	}

	[DebuggerNonUserCode]
	public TourMaster()
	{
	}
}
