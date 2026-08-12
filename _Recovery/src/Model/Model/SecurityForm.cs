using System.Diagnostics;

namespace Model;

public class SecurityForm
{
	private int _FormID;

	private string _FormName;

	private string _FormLabel;

	private string _FormCategory;

	public int FormID
	{
		get
		{
			return _FormID;
		}
		set
		{
			_FormID = value;
		}
	}

	public string FormName
	{
		get
		{
			return _FormName;
		}
		set
		{
			_FormName = value;
		}
	}

	public string FormLabel
	{
		get
		{
			return _FormLabel;
		}
		set
		{
			_FormLabel = value;
		}
	}

	public string FormCategory
	{
		get
		{
			return _FormCategory;
		}
		set
		{
			_FormCategory = value;
		}
	}

	[DebuggerNonUserCode]
	public SecurityForm()
	{
	}
}
