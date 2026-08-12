using System;
using System.Diagnostics;

namespace Model;

public class RFIDMappingDetail
{
	private string _RFID;

	private string _BatchNo;

	private DateTime _ExpiryDate;

	public string RFID
	{
		get
		{
			return _RFID;
		}
		set
		{
			_RFID = value;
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

	public DateTime ExpiryDate
	{
		get
		{
			return _ExpiryDate;
		}
		set
		{
			_ExpiryDate = value;
		}
	}

	[DebuggerNonUserCode]
	public RFIDMappingDetail()
	{
	}
}
