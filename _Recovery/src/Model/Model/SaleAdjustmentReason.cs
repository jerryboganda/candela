using System;
using Microsoft.VisualBasic.CompilerServices;

namespace Model;

[Serializable]
public class SaleAdjustmentReason
{
	private int _AdjustmentReasonId;

	private string _AdjustmentReasonName;

	private int _SortOrder;

	private bool _IsReadOnly;

	private ActivityLog _ActivityLog;

	private int _EnteredBy;

	private DateTime _EnteredDate;

	private int _EditedBy;

	private DateTime _EditedDate;

	public int AdjustmentReasonId
	{
		get
		{
			return _AdjustmentReasonId;
		}
		set
		{
			_AdjustmentReasonId = value;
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

	public string AdjustmentReasonName
	{
		get
		{
			return _AdjustmentReasonName;
		}
		set
		{
			_AdjustmentReasonName = value;
		}
	}

	public int SortOrder
	{
		get
		{
			return _SortOrder;
		}
		set
		{
			_SortOrder = value;
		}
	}

	public bool IsReadOnly
	{
		get
		{
			return _IsReadOnly;
		}
		set
		{
			_IsReadOnly = value;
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

	public SaleAdjustmentReason()
	{
		_AdjustmentReasonName = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(string.Empty, string.Empty, TextCompare: false) == 0);
		_ActivityLog = new ActivityLog();
	}
}
