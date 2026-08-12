using System;
using System.Data;
using Microsoft.VisualBasic.CompilerServices;

namespace Model;

public class GiftCardGeneration
{
	private DataTable _dtOfflinetill;

	private string _GiftCardNO;

	private string _MemberName;

	private string _PhoneMobile;

	private string _ids;

	private PointsRedemption _MemberPointsRedeemed;

	private ActivityLog _ActivityLog;

	private int _CardNo;

	private string _Alternate_Card_No;

	private int _Batch_No;

	private int _Shop_Id;

	private int _Curr_Loc;

	private int _Card_Type_Id;

	private int _No_of_gift_card;

	private bool _is_Fixed_den;

	private decimal _amount;

	private string _Ref_no;

	private DateTime _Card_Gen_Date;

	private string _Card_Status;

	private int _created_by;

	private DateTime _creation_date;

	private int _modified_by;

	private DateTime _modified_date;

	public DataTable dtOfflinetill
	{
		get
		{
			return _dtOfflinetill;
		}
		set
		{
			_dtOfflinetill = value;
		}
	}

	public string GiftCardNO
	{
		get
		{
			return _GiftCardNO;
		}
		set
		{
			_GiftCardNO = value;
		}
	}

	public string MemberName
	{
		get
		{
			return _MemberName;
		}
		set
		{
			_MemberName = value;
		}
	}

	public string PhoneMobile
	{
		get
		{
			return _PhoneMobile;
		}
		set
		{
			_PhoneMobile = value;
		}
	}

	public string ids
	{
		get
		{
			return _ids;
		}
		set
		{
			_ids = value;
		}
	}

	public PointsRedemption MemberPointsRedeemed
	{
		get
		{
			return _MemberPointsRedeemed;
		}
		set
		{
			_MemberPointsRedeemed = value;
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

	public int CardNo
	{
		get
		{
			return _CardNo;
		}
		set
		{
			_CardNo = value;
		}
	}

	public string Alternate_Card_No
	{
		get
		{
			return _Alternate_Card_No;
		}
		set
		{
			_Alternate_Card_No = value;
		}
	}

	public int Batch_No
	{
		get
		{
			return _Batch_No;
		}
		set
		{
			_Batch_No = value;
		}
	}

	public string Shop_Id
	{
		get
		{
			return Conversions.ToString(_Shop_Id);
		}
		set
		{
			_Shop_Id = Conversions.ToInteger(value);
		}
	}

	public string Curr_Loc
	{
		get
		{
			return Conversions.ToString(_Curr_Loc);
		}
		set
		{
			_Curr_Loc = Conversions.ToInteger(value);
		}
	}

	public int Card_Type_id
	{
		get
		{
			return _Card_Type_Id;
		}
		set
		{
			_Card_Type_Id = value;
		}
	}

	public int No_of_gift_card
	{
		get
		{
			return _No_of_gift_card;
		}
		set
		{
			_No_of_gift_card = value;
		}
	}

	public bool is_Fixed_den
	{
		get
		{
			return _is_Fixed_den;
		}
		set
		{
			_is_Fixed_den = value;
		}
	}

	public decimal Amount
	{
		get
		{
			return _amount;
		}
		set
		{
			_amount = value;
		}
	}

	public string Ref_no
	{
		get
		{
			return _Ref_no;
		}
		set
		{
			_Ref_no = value;
		}
	}

	public DateTime Card_Gen_Date
	{
		get
		{
			return _Card_Gen_Date;
		}
		set
		{
			_Card_Gen_Date = value;
		}
	}

	public string Card_Status
	{
		get
		{
			return _Card_Status;
		}
		set
		{
			_Card_Status = value;
		}
	}

	public int created_by
	{
		get
		{
			return _created_by;
		}
		set
		{
			_created_by = value;
		}
	}

	public DateTime creation_date
	{
		get
		{
			return _creation_date;
		}
		set
		{
			_creation_date = value;
		}
	}

	public int modified_by
	{
		get
		{
			return _modified_by;
		}
		set
		{
			_modified_by = value;
		}
	}

	public DateTime modified_date
	{
		get
		{
			return _modified_date;
		}
		set
		{
			_modified_date = value;
		}
	}

	public GiftCardGeneration()
	{
		_ActivityLog = new ActivityLog();
	}
}
