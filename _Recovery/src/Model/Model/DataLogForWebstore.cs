using System.Diagnostics;

namespace Model;

public class DataLogForWebstore
{
	private string _log_id;

	private string _sql_type;

	private string _table_name;

	private string _sql_statement;

	public string log_id
	{
		get
		{
			return _log_id;
		}
		set
		{
			_log_id = value;
		}
	}

	public string sql_type
	{
		get
		{
			return _sql_type;
		}
		set
		{
			_sql_type = value;
		}
	}

	public string table_name
	{
		get
		{
			return _table_name;
		}
		set
		{
			_table_name = value;
		}
	}

	public string sql_statement
	{
		get
		{
			return _sql_statement;
		}
		set
		{
			_sql_statement = value;
		}
	}

	[DebuggerNonUserCode]
	public DataLogForWebstore()
	{
	}
}
