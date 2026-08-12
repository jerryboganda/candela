namespace Model;

public class ProductVariable3
{
	private int _Product_Life_Type_ID;

	private string _field_name;

	private string _field_code;

	private int _sort_order;

	private string _comments;

	private string _old_field_name;

	private bool _IsReadOnly;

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

	public int Product_Life_Type_ID
	{
		get
		{
			return _Product_Life_Type_ID;
		}
		set
		{
			_Product_Life_Type_ID = value;
		}
	}

	public string Field_Name
	{
		get
		{
			return _field_name;
		}
		set
		{
			_field_name = value;
		}
	}

	public string Old_Field_Name
	{
		get
		{
			return _old_field_name;
		}
		set
		{
			_old_field_name = value;
		}
	}

	public string Field_Code
	{
		get
		{
			return _field_code;
		}
		set
		{
			_field_code = value;
		}
	}

	public int Sort_Order
	{
		get
		{
			return _sort_order;
		}
		set
		{
			_sort_order = value;
		}
	}

	public string Comments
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

	public bool IsReadOnly
	{
		get
		{
			return _IsReadOnly;
		}
		set
		{
			_IsReadOnly = value;
		}
	}

	public ProductVariable3()
	{
		_ActivityLog = new ActivityLog();
	}
}
