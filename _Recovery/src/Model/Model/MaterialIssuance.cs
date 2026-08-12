using System;
using System.Collections.Generic;

namespace Model;

public class MaterialIssuance
{
	private int _MaterialIssueID;

	private string _MIPrefix;

	private string _RefNo;

	private int _WorkOrderID;

	private int _DeptUserID;

	private DateTime _IssueDate;

	private string _Comments;

	private int _EnteredUserID;

	private DateTime _EnteredDate;

	private int _EditedUserID;

	private DateTime _EditedDate;

	private List<MaterialIssuanceDetail> _ListOfMIDetail;

	public int MaterialIssueID
	{
		get
		{
			return _MaterialIssueID;
		}
		set
		{
			_MaterialIssueID = value;
		}
	}

	public string MIPrefix
	{
		get
		{
			return _MIPrefix;
		}
		set
		{
			_MIPrefix = value;
		}
	}

	public string RefNo
	{
		get
		{
			return _RefNo;
		}
		set
		{
			_RefNo = value;
		}
	}

	public int WorkOrderID
	{
		get
		{
			return _WorkOrderID;
		}
		set
		{
			_WorkOrderID = value;
		}
	}

	public int DeptUserID
	{
		get
		{
			return _DeptUserID;
		}
		set
		{
			_DeptUserID = value;
		}
	}

	public DateTime IssueDate
	{
		get
		{
			return _IssueDate;
		}
		set
		{
			_IssueDate = value;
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

	public List<MaterialIssuanceDetail> ListOfMIDetail
	{
		get
		{
			return _ListOfMIDetail;
		}
		set
		{
			_ListOfMIDetail = value;
		}
	}

	public MaterialIssuance()
	{
		_MIPrefix = string.Empty;
		_RefNo = string.Empty;
		_Comments = string.Empty;
	}
}
