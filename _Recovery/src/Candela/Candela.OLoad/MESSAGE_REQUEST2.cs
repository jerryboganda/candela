using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Candela.OLoad;

/// <remarks />
[Serializable]
[DesignerCategory("code")]
[XmlType(AnonymousType = true, Namespace = "http://xml.netbeans.org/schema/BuyRequest")]
[DebuggerStepThrough]
[GeneratedCode("System.Xml", "4.0.30319.34209")]
public class MESSAGE_REQUEST2
{
	private string uSER_NAMEField;

	private string pASSWORDField;

	private string sOURCE_IDField;

	private string cOMPANY_SHORT_NAMEField;

	private double aMOUNTField;

	private string bRANCH_IDField;

	private string tRANSACTION_REFField;

	private DateTime tRANSACTION_DATEField;

	/// <remarks />
	public string USER_NAME
	{
		get
		{
			return uSER_NAMEField;
		}
		set
		{
			uSER_NAMEField = value;
		}
	}

	public string PASSWORD
	{
		get
		{
			return pASSWORDField;
		}
		set
		{
			pASSWORDField = value;
		}
	}

	/// <remarks />
	public string SOURCE_ID
	{
		get
		{
			return sOURCE_IDField;
		}
		set
		{
			sOURCE_IDField = value;
		}
	}

	public string COMPANY_SHORT_NAME
	{
		get
		{
			return cOMPANY_SHORT_NAMEField;
		}
		set
		{
			cOMPANY_SHORT_NAMEField = value;
		}
	}

	/// <remarks />
	public double AMOUNT
	{
		get
		{
			return aMOUNTField;
		}
		set
		{
			aMOUNTField = value;
		}
	}

	public string BRANCH_ID
	{
		get
		{
			return bRANCH_IDField;
		}
		set
		{
			bRANCH_IDField = value;
		}
	}

	/// <remarks />
	public string TRANSACTION_REF
	{
		get
		{
			return tRANSACTION_REFField;
		}
		set
		{
			tRANSACTION_REFField = value;
		}
	}

	public DateTime TRANSACTION_DATE
	{
		get
		{
			return tRANSACTION_DATEField;
		}
		set
		{
			tRANSACTION_DATEField = value;
		}
	}

	[DebuggerNonUserCode]
	public MESSAGE_REQUEST2()
	{
	}
}
