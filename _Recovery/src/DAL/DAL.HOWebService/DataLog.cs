using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;
using Microsoft.VisualBasic.CompilerServices;

namespace DAL.HOWebService;

[Serializable]
[GeneratedCode("System.Xml", "4.7.2612.0")]
[XmlType(Namespace = "http://www.lumensoft.biz/")]
[DesignerCategory("code")]
[DebuggerStepThrough]
public class DataLog
{
	private long totalToReceiveField;

	private int shopIDField;

	private bool statusField;

	private int userIDField;

	private string shopIDsField;

	private string sqlStatementField;

	private string tableNameField;

	private string sqlTypeField;

	private DateTime timeStampField;

	private long executionSequenceField;

	private long idField;

	/// <remarks />
	public long TotalToReceive
	{
		get
		{
			return totalToReceiveField;
		}
		set
		{
			totalToReceiveField = value;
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
	public bool Status
	{
		get
		{
			return statusField;
		}
		set
		{
			statusField = value;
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
	public string ShopIDs
	{
		get
		{
			return shopIDsField;
		}
		set
		{
			shopIDsField = value;
		}
	}

	public string SqlStatement
	{
		get
		{
			return sqlStatementField;
		}
		set
		{
			sqlStatementField = value;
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

	public string SqlType
	{
		get
		{
			return sqlTypeField;
		}
		set
		{
			sqlTypeField = value;
		}
	}

	/// <remarks />
	public DateTime TimeStamp
	{
		get
		{
			return timeStampField;
		}
		set
		{
			timeStampField = value;
		}
	}

	public long ExecutionSequence
	{
		get
		{
			return executionSequenceField;
		}
		set
		{
			executionSequenceField = value;
		}
	}

	/// <remarks />
	public long ID
	{
		get
		{
			return idField;
		}
		set
		{
			idField = value;
		}
	}

	[DebuggerNonUserCode]
	public DataLog()
	{
	}
}
