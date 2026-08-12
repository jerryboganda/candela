using System;

namespace Model;

public class CustomerComplaintModel
{
	private int _complaintID;

	private int _complaintNo;

	private string _cardType;

	private int _cardStatus;

	private int _complaintStatus;

	private string _memberCardNo;

	private DateTime _complaintDate;

	private DateTime _resolvedDate;

	private string _comments;

	private string _remarks;

	private int _customerID;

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

	public int complaintID
	{
		get
		{
			return _complaintID;
		}
		set
		{
			_complaintID = value;
		}
	}

	public int complaintNO
	{
		get
		{
			return _complaintNo;
		}
		set
		{
			_complaintNo = value;
		}
	}

	public string cardType
	{
		get
		{
			return _cardType;
		}
		set
		{
			_cardType = value;
		}
	}

	public int cardStatus
	{
		get
		{
			return _cardStatus;
		}
		set
		{
			_cardStatus = value;
		}
	}

	public int complaintStatus
	{
		get
		{
			return _complaintStatus;
		}
		set
		{
			_complaintStatus = value;
		}
	}

	public DateTime complaintDate
	{
		get
		{
			return _complaintDate;
		}
		set
		{
			_complaintDate = value;
		}
	}

	public DateTime resolvedDate
	{
		get
		{
			return _resolvedDate;
		}
		set
		{
			_resolvedDate = value;
		}
	}

	public string comments
	{
		get
		{
			return _comments;
		}
		set
		{
			_comments = value;
		}
	}

	public string memberCardNo
	{
		get
		{
			return _memberCardNo;
		}
		set
		{
			_memberCardNo = value;
		}
	}

	public string remarks
	{
		get
		{
			return _remarks;
		}
		set
		{
			_remarks = value;
		}
	}

	public int customerID
	{
		get
		{
			return _customerID;
		}
		set
		{
			_customerID = value;
		}
	}

	public CustomerComplaintModel()
	{
		_ActivityLog = new ActivityLog();
	}
}
