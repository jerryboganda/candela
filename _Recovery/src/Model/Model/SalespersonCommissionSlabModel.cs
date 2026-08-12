using System;
using System.Collections.Generic;

namespace Model;

public class SalespersonCommissionSlabModel
{
	private int _IdenId;

	private int _SlabId;

	private string _SlabCode;

	private double _StartRange;

	private double _EndRange;

	private double _Percentage;

	private ActivityLog _ActivityLog;

	private SalespersonCommissionSlabDetailModel _SlabDtl;

	private List<SalespersonCommissionSlabDetailModel> _lstSlabDetail;

	private int _EnteredBy;

	private DateTime _EnteredDate;

	private int _EditedBy;

	private DateTime _EditedDate;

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

	public List<SalespersonCommissionSlabDetailModel> lstSlabDetail
	{
		get
		{
			return _lstSlabDetail;
		}
		set
		{
			_lstSlabDetail = value;
		}
	}

	public SalespersonCommissionSlabDetailModel SlabDtl
	{
		get
		{
			return _SlabDtl;
		}
		set
		{
			_SlabDtl = value;
		}
	}

	public string SlabCode
	{
		get
		{
			return _SlabCode;
		}
		set
		{
			_SlabCode = value;
		}
	}

	public int SlabId
	{
		get
		{
			return _SlabId;
		}
		set
		{
			_SlabId = value;
		}
	}

	public int IdenId
	{
		get
		{
			return _IdenId;
		}
		set
		{
			_IdenId = value;
		}
	}

	public int EnteredBy
	{
		get
		{
			return _EnteredBy;
		}
		set
		{
			_EnteredBy = value;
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

	public int EditedBy
	{
		get
		{
			return _EditedBy;
		}
		set
		{
			_EditedBy = value;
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

	public int StartRange
	{
		get
		{
			return checked((int)Math.Round(_StartRange));
		}
		set
		{
			_StartRange = value;
		}
	}

	public int EndRange
	{
		get
		{
			return checked((int)Math.Round(_EndRange));
		}
		set
		{
			_EndRange = value;
		}
	}

	public int Percentage
	{
		get
		{
			return checked((int)Math.Round(_Percentage));
		}
		set
		{
			_Percentage = value;
		}
	}

	public SalespersonCommissionSlabModel()
	{
		_ActivityLog = new ActivityLog();
		lstSlabDetail = new List<SalespersonCommissionSlabDetailModel>();
	}
}
