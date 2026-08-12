using System;

namespace Model;

public class LineItem
{
	private int _LineItemID;

	private string _LineItemName;

	private string _LineItemCode;

	private string _ProductCode;

	private int _SortOrder;

	private string _Comments;

	private string _IsReadOnly;

	private int _GLAccountID;

	private ActivityLog _ActivityLog;

	private bool _WithSizeAndColor;

	private bool _AllowDecimal;

	private bool _IsJewelleryDepertment;

	private bool _IsServiceLineItem;

	private bool _IsOneLoadLineItem;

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

	public int LineItemID
	{
		get
		{
			return _LineItemID;
		}
		set
		{
			_LineItemID = value;
		}
	}

	public string LineItemName
	{
		get
		{
			return _LineItemName;
		}
		set
		{
			_LineItemName = value;
		}
	}

	public string LineItemCode
	{
		get
		{
			return _LineItemCode;
		}
		set
		{
			_LineItemCode = value;
		}
	}

	public string ProductCode
	{
		get
		{
			return _ProductCode;
		}
		set
		{
			_ProductCode = value;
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

	public int GLAccountID
	{
		get
		{
			return _GLAccountID;
		}
		set
		{
			_GLAccountID = value;
		}
	}

	public string IsReadOnly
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

	public bool WithSizeAndColor
	{
		get
		{
			return _WithSizeAndColor;
		}
		set
		{
			_WithSizeAndColor = value;
		}
	}

	public bool isOneLoadLineItem
	{
		get
		{
			return _IsOneLoadLineItem;
		}
		set
		{
			_IsOneLoadLineItem = value;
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

	public bool AllowDecimal
	{
		get
		{
			return _AllowDecimal;
		}
		set
		{
			_AllowDecimal = value;
		}
	}

	public bool IsJewelleryDepertment
	{
		get
		{
			return _IsJewelleryDepertment;
		}
		set
		{
			_IsJewelleryDepertment = value;
		}
	}

	public bool IsServiceLineItem
	{
		get
		{
			return _IsServiceLineItem;
		}
		set
		{
			_IsServiceLineItem = value;
		}
	}

	public LineItem()
	{
		_WithSizeAndColor = false;
		_AllowDecimal = true;
		_IsJewelleryDepertment = true;
		_IsServiceLineItem = true;
		_ActivityLog = new ActivityLog();
	}
}
