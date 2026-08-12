using System.Diagnostics;
using Microsoft.VisualBasic.CompilerServices;

namespace Model;

public class SerializedInventory
{
	private long _SerializedItemID;

	private int _ProductItemID;

	private string _SerialNumber;

	private string _BatchNo;

	private int _ShopID;

	private short _Stock;

	private string _Action;

	private ActivityLog _ActivityLog;

	public long SerializedItemID
	{
		get
		{
			return _SerializedItemID;
		}
		set
		{
			_SerializedItemID = value;
		}
	}

	public int ProductItemID
	{
		get
		{
			return _ProductItemID;
		}
		set
		{
			_ProductItemID = value;
		}
	}

	public string SerialNumber
	{
		get
		{
			return _SerialNumber;
		}
		set
		{
			_SerialNumber = value;
		}
	}

	public string BatchNo
	{
		get
		{
			return _BatchNo;
		}
		set
		{
			_BatchNo = value;
		}
	}

	public int ShopID
	{
		get
		{
			return _ShopID;
		}
		set
		{
			_ShopID = value;
		}
	}

	public short Stock
	{
		get
		{
			return _Stock;
		}
		set
		{
			_Stock = value;
		}
	}

	public Action Action
	{
		get
		{
			return (Action)Conversions.ToInteger(_Action);
		}
		set
		{
			_Action = Conversions.ToString((int)value);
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

	[DebuggerNonUserCode]
	public SerializedInventory()
	{
	}
}
