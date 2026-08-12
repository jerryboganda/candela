using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;
using Microsoft.VisualBasic.CompilerServices;

namespace DAL.HOWebService;

[Serializable]
[XmlType(Namespace = "http://www.lumensoft.biz/")]
[DesignerCategory("code")]
[DebuggerStepThrough]
[GeneratedCode("System.Xml", "4.7.2612.0")]
public class GiftCardGenerationService
{
	private ActivityLog activityLogField;

	private string memberNameField;

	private string phoneMobileField;

	private int cardNoField;

	private string alternate_Card_NoField;

	private int batch_NoField;

	private string shop_IdField;

	private string curr_LocField;

	private int card_Type_idField;

	private int no_of_gift_cardField;

	private bool is_Fixed_denField;

	private decimal amountField;

	private string ref_noField;

	private DateTime card_Gen_DateField;

	private string card_StatusField;

	private int created_byField;

	private DateTime creation_dateField;

	private int modified_byField;

	private DateTime modified_dateField;

	/// <remarks />
	public ActivityLog ActivityLog
	{
		get
		{
			return activityLogField;
		}
		set
		{
			activityLogField = value;
		}
	}

	public string MemberName
	{
		get
		{
			return memberNameField;
		}
		set
		{
			memberNameField = value;
		}
	}

	/// <remarks />
	public string PhoneMobile
	{
		get
		{
			return phoneMobileField;
		}
		set
		{
			phoneMobileField = value;
		}
	}

	public int CardNo
	{
		get
		{
			return cardNoField;
		}
		set
		{
			cardNoField = value;
		}
	}

	/// <remarks />
	public string Alternate_Card_No
	{
		get
		{
			return alternate_Card_NoField;
		}
		set
		{
			alternate_Card_NoField = value;
		}
	}

	public int Batch_No
	{
		get
		{
			return batch_NoField;
		}
		set
		{
			batch_NoField = value;
		}
	}

	/// <remarks />
	public string Shop_Id
	{
		get
		{
			return shop_IdField;
		}
		set
		{
			shop_IdField = value;
		}
	}

	public string Curr_Loc
	{
		get
		{
			return curr_LocField;
		}
		set
		{
			curr_LocField = value;
		}
	}

	/// <remarks />
	public int Card_Type_id
	{
		get
		{
			return card_Type_idField;
		}
		set
		{
			card_Type_idField = value;
		}
	}

	public int No_of_gift_card
	{
		get
		{
			return no_of_gift_cardField;
		}
		set
		{
			no_of_gift_cardField = value;
		}
	}

	/// <remarks />
	public bool is_Fixed_den
	{
		get
		{
			return is_Fixed_denField;
		}
		set
		{
			is_Fixed_denField = value;
		}
	}

	public decimal Amount
	{
		get
		{
			return amountField;
		}
		set
		{
			amountField = value;
		}
	}

	/// <remarks />
	public string Ref_no
	{
		get
		{
			return ref_noField;
		}
		set
		{
			ref_noField = value;
		}
	}

	public DateTime Card_Gen_Date
	{
		get
		{
			return card_Gen_DateField;
		}
		set
		{
			card_Gen_DateField = value;
		}
	}

	/// <remarks />
	public string Card_Status
	{
		get
		{
			return card_StatusField;
		}
		set
		{
			card_StatusField = value;
		}
	}

	public int created_by
	{
		get
		{
			return created_byField;
		}
		set
		{
			created_byField = value;
		}
	}

	/// <remarks />
	public DateTime creation_date
	{
		get
		{
			return creation_dateField;
		}
		set
		{
			creation_dateField = value;
		}
	}

	public int modified_by
	{
		get
		{
			return modified_byField;
		}
		set
		{
			modified_byField = value;
		}
	}

	/// <remarks />
	public DateTime modified_date
	{
		get
		{
			return modified_dateField;
		}
		set
		{
			modified_dateField = value;
		}
	}

	[DebuggerNonUserCode]
	public GiftCardGenerationService()
	{
	}
}
