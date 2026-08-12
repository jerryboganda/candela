using System;
using System.Collections;

namespace Model;

public class ReportTemplate
{
	private string _ReportReference;

	private string _TemplateName;

	private int _TempateID;

	private string _ReportTitle;

	private byte _DefaultFlag;

	private byte _DateTypeRangeFlagFrom;

	private DateTime? _FromDate;

	private DateTime? _ToDate;

	private double _RelativeDaysFrom;

	private string _FromProductCode;

	private string _ToProductCode;

	private byte _BasciAdvanceQueryTypeFlag;

	private string _AdvanceQuery;

	private string _AdvanceComments;

	private string _LineItemIDs;

	private string _CategoryIDs;

	private string _GroupIDs;

	private string _ShopIDs;

	private string _ProductBaseAttribute1;

	private string _ProductBaseAttribute2;

	private string _SalePersonIDs;

	private byte _DateTypeRangeFlagTo;

	private double _RelativeDaysTo;

	private Hashtable _HashTable;

	public Hashtable HashTable
	{
		get
		{
			return _HashTable;
		}
		set
		{
			_HashTable = value;
		}
	}

	public double RelativeDaysTo
	{
		get
		{
			return _RelativeDaysTo;
		}
		set
		{
			_RelativeDaysTo = value;
		}
	}

	public byte DateTypeRangeFlagTo
	{
		get
		{
			return _DateTypeRangeFlagTo;
		}
		set
		{
			_DateTypeRangeFlagTo = value;
		}
	}

	public string SalePersonIDs
	{
		get
		{
			return _SalePersonIDs;
		}
		set
		{
			_SalePersonIDs = value;
		}
	}

	public string ProductBaseAttribute2
	{
		get
		{
			return _ProductBaseAttribute2;
		}
		set
		{
			_ProductBaseAttribute2 = value;
		}
	}

	public string ProductBaseAttribute1
	{
		get
		{
			return _ProductBaseAttribute1;
		}
		set
		{
			_ProductBaseAttribute1 = value;
		}
	}

	public string ShopIDs
	{
		get
		{
			return _ShopIDs;
		}
		set
		{
			_ShopIDs = value;
		}
	}

	public string GroupIDs
	{
		get
		{
			return _GroupIDs;
		}
		set
		{
			_GroupIDs = value;
		}
	}

	public string CategoryIDs
	{
		get
		{
			return _CategoryIDs;
		}
		set
		{
			_CategoryIDs = value;
		}
	}

	public string LineItemIDs
	{
		get
		{
			return _LineItemIDs;
		}
		set
		{
			_LineItemIDs = value;
		}
	}

	public string AdvanceComments
	{
		get
		{
			return _AdvanceComments;
		}
		set
		{
			_AdvanceComments = value;
		}
	}

	public string AdvanceQuery
	{
		get
		{
			return _AdvanceQuery;
		}
		set
		{
			_AdvanceQuery = value;
		}
	}

	public byte BasicAdvanceQueryTypeFlag
	{
		get
		{
			return _BasciAdvanceQueryTypeFlag;
		}
		set
		{
			_BasciAdvanceQueryTypeFlag = value;
		}
	}

	public string ToProductCode
	{
		get
		{
			return _ToProductCode;
		}
		set
		{
			_ToProductCode = value;
		}
	}

	public string FromProductCode
	{
		get
		{
			return _FromProductCode;
		}
		set
		{
			_FromProductCode = value;
		}
	}

	public double RelativeDaysFrom
	{
		get
		{
			return _RelativeDaysFrom;
		}
		set
		{
			_RelativeDaysFrom = value;
		}
	}

	public DateTime? ToDate
	{
		get
		{
			return _ToDate;
		}
		set
		{
			_ToDate = value;
		}
	}

	public DateTime? FromDate
	{
		get
		{
			return _FromDate;
		}
		set
		{
			_FromDate = value;
		}
	}

	public byte DateTypeRangeFlagFrom
	{
		get
		{
			return _DateTypeRangeFlagFrom;
		}
		set
		{
			_DateTypeRangeFlagFrom = value;
		}
	}

	public byte DefaultFlag
	{
		get
		{
			return _DefaultFlag;
		}
		set
		{
			_DefaultFlag = value;
		}
	}

	public string ReportTitle
	{
		get
		{
			return _ReportTitle;
		}
		set
		{
			_ReportTitle = value;
		}
	}

	public int TemplateID
	{
		get
		{
			return _TempateID;
		}
		set
		{
			_TempateID = value;
		}
	}

	public string ReportReference
	{
		get
		{
			return _ReportReference;
		}
		set
		{
			_ReportReference = value;
		}
	}

	public string TemplateName
	{
		get
		{
			return _TemplateName;
		}
		set
		{
			_TemplateName = value;
		}
	}

	public ReportTemplate()
	{
		_ReportReference = string.Empty;
		_TemplateName = string.Empty;
		_TempateID = 0;
		_ReportTitle = string.Empty;
		_DefaultFlag = 0;
		_DateTypeRangeFlagFrom = 0;
		_RelativeDaysFrom = 0.0;
		_FromProductCode = string.Empty;
		_ToProductCode = string.Empty;
		_BasciAdvanceQueryTypeFlag = 0;
		_AdvanceQuery = string.Empty;
		_AdvanceComments = string.Empty;
		_LineItemIDs = string.Empty;
		_CategoryIDs = string.Empty;
		_GroupIDs = string.Empty;
		_ShopIDs = string.Empty;
		_ProductBaseAttribute1 = string.Empty;
		_ProductBaseAttribute2 = string.Empty;
		_SalePersonIDs = string.Empty;
		_DateTypeRangeFlagTo = 0;
		_RelativeDaysTo = 0.0;
	}
}
