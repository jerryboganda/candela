using System;

namespace Model;

[Serializable]
public class CustomerEmployees
{
	private int _EmployeeId;

	private string _RegisterationNo;

	private string _EmployeeName;

	private DefShopDepartments _Department;

	private Customer _CustomerInfo;

	private string _DMNO;

	private string _DNO;

	private bool _isScaned;

	public int EmployeeId
	{
		get
		{
			return _EmployeeId;
		}
		set
		{
			_EmployeeId = value;
		}
	}

	public string RegisterationNo
	{
		get
		{
			return _RegisterationNo;
		}
		set
		{
			_RegisterationNo = value;
		}
	}

	public string EmployeeName
	{
		get
		{
			return _EmployeeName;
		}
		set
		{
			_EmployeeName = value;
		}
	}

	public DefShopDepartments Department
	{
		get
		{
			return _Department;
		}
		set
		{
			_Department = value;
		}
	}

	public Customer CustomerInfo
	{
		get
		{
			return _CustomerInfo;
		}
		set
		{
			_CustomerInfo = value;
		}
	}

	public string DMNO
	{
		get
		{
			return _DMNO;
		}
		set
		{
			_DMNO = value;
		}
	}

	public string DNO
	{
		get
		{
			return _DNO;
		}
		set
		{
			_DNO = value;
		}
	}

	public bool IsScanned
	{
		get
		{
			return _isScaned;
		}
		set
		{
			_isScaned = value;
		}
	}

	public CustomerEmployees()
	{
		_RegisterationNo = string.Empty;
		_EmployeeName = string.Empty;
		_Department = new DefShopDepartments();
		_CustomerInfo = new Customer();
	}

	public CustomerEmployees(int EmployeeId)
	{
		_RegisterationNo = string.Empty;
		_EmployeeName = string.Empty;
		_EmployeeId = EmployeeId;
	}
}
