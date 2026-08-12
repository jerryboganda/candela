using System;
using System.Collections.Generic;

namespace Model;

public class RequisitionRequest
{
	private int _ro_id;

	private DateTime _ro_date;

	private string _rq_status;

	private string _approved_status;

	private string _comments;

	private string _ro_ref_no;

	private int _shop_id;

	private int _UserId;

	private string _is_consolidate_by;

	private bool _is_consolidate;

	private DateTime _consolidate_date;

	private string _ro_inv_level;

	private Guid _rowguid;

	private ActivityLog _ActivityLog;

	private RequisitionRequestDetail _RoDetail;

	private List<RequisitionRequestDetail> _RequisitionRequestDetail;

	private string _requisitonSource;

	public List<RequisitionRequestDetail> RequisitionRequestDetail
	{
		get
		{
			return _RequisitionRequestDetail;
		}
		set
		{
			_RequisitionRequestDetail = value;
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

	public int ro_id
	{
		get
		{
			return _ro_id;
		}
		set
		{
			_ro_id = value;
		}
	}

	public DateTime ro_date
	{
		get
		{
			return _ro_date;
		}
		set
		{
			_ro_date = value;
		}
	}

	public string rq_status
	{
		get
		{
			return _rq_status;
		}
		set
		{
			_rq_status = value;
		}
	}

	public string approved_status
	{
		get
		{
			return _approved_status;
		}
		set
		{
			_approved_status = value;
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

	public string ro_ref_no
	{
		get
		{
			return _ro_ref_no;
		}
		set
		{
			_ro_ref_no = value;
		}
	}

	public int shop_id
	{
		get
		{
			return _shop_id;
		}
		set
		{
			_shop_id = value;
		}
	}

	public int UserId
	{
		get
		{
			return _UserId;
		}
		set
		{
			_UserId = value;
		}
	}

	public DateTime consolidate_date
	{
		get
		{
			return _consolidate_date;
		}
		set
		{
			_consolidate_date = value;
		}
	}

	public string is_consolidate_by
	{
		get
		{
			return _is_consolidate_by;
		}
		set
		{
			_is_consolidate_by = value;
		}
	}

	public bool is_consolidate
	{
		get
		{
			return _is_consolidate;
		}
		set
		{
			_is_consolidate = value;
		}
	}

	public RequisitionRequestDetail RoDetail
	{
		get
		{
			return _RoDetail;
		}
		set
		{
			_RoDetail = value;
		}
	}

	public string ro_inv_level
	{
		get
		{
			return _ro_inv_level;
		}
		set
		{
			_ro_inv_level = value;
		}
	}

	public string RequisitonSource
	{
		get
		{
			return _requisitonSource;
		}
		set
		{
			_requisitonSource = value;
		}
	}

	public RequisitionRequest()
	{
		_ActivityLog = new ActivityLog();
		_RequisitionRequestDetail = new List<RequisitionRequestDetail>();
	}
}
