using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;
using Microsoft.VisualBasic.CompilerServices;

namespace DAL.HOWebService;

[Serializable]
[XmlType(Namespace = "http://www.lumensoft.biz/")]
[DebuggerStepThrough]
[GeneratedCode("System.Xml", "4.7.2612.0")]
[DesignerCategory("code")]
public class ActivityLog
{
	private int logIDField;

	private int shopIDField;

	private string shopIDListField;

	private string screenTitleField;

	private string formActionField;

	private int userIDField;

	private DateTime logDateField;

	private string logRefField;

	private string refTypeField;

	private string logGroupField;

	private string sQLField;

	private string sQLTypeField;

	private string tableNameField;

	/// <remarks />
	public int LogID
	{
		get
		{
			return logIDField;
		}
		set
		{
			logIDField = value;
		}
	}

	public int ShopID
	{
		get
		{
			return shopIDField;
		}
		set
		{
			shopIDField = value;
		}
	}

	/// <remarks />
	public string ShopIDList
	{
		get
		{
			return shopIDListField;
		}
		set
		{
			shopIDListField = value;
		}
	}

	public string ScreenTitle
	{
		get
		{
			return screenTitleField;
		}
		set
		{
			screenTitleField = value;
		}
	}

	/// <remarks />
	public string FormAction
	{
		get
		{
			return formActionField;
		}
		set
		{
			formActionField = value;
		}
	}

	public int UserID
	{
		get
		{
			return userIDField;
		}
		set
		{
			userIDField = value;
		}
	}

	/// <remarks />
	public DateTime LogDate
	{
		get
		{
			return logDateField;
		}
		set
		{
			logDateField = value;
		}
	}

	public string LogRef
	{
		get
		{
			return logRefField;
		}
		set
		{
			logRefField = value;
		}
	}

	/// <remarks />
	public string RefType
	{
		get
		{
			return refTypeField;
		}
		set
		{
			refTypeField = value;
		}
	}

	public string LogGroup
	{
		get
		{
			return logGroupField;
		}
		set
		{
			logGroupField = value;
		}
	}

	/// <remarks />
	public string SQL
	{
		get
		{
			return sQLField;
		}
		set
		{
			sQLField = value;
		}
	}

	public string SQLType
	{
		get
		{
			return sQLTypeField;
		}
		set
		{
			sQLTypeField = value;
		}
	}

	/// <remarks />
	public string TableName
	{
		get
		{
			return tableNameField;
		}
		set
		{
			tableNameField = value;
		}
	}

	[DebuggerNonUserCode]
	public ActivityLog()
	{
	}
}
