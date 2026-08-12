using System;

namespace Model;

public class SalespersonCommissionSlabDetailModel
{
	private int _IdenId;

	private int _PkId;

	private int _SlabId;

	private int _SalespersonId;

	private ActivityLog _ActivityLog;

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

	public int PkId
	{
		get
		{
			return _PkId;
		}
		set
		{
			_PkId = value;
		}
	}

	public int SalespersonId
	{
		get
		{
			return _SalespersonId;
		}
		set
		{
			_SalespersonId = value;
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

	public SalespersonCommissionSlabDetailModel()
	{
		_ActivityLog = new ActivityLog();
	}
}
