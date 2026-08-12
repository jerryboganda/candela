using Microsoft.VisualBasic.CompilerServices;

namespace DAL;
public class SharePermissionEntry
{
	private string _DomainName;

	private string _UserOrGroupName;

	private SharedFolder.SharePermissions _Permission;

	private bool _AllowOrDeny;

	public string DomainName
	{
		get
		{
			return _DomainName;
		}
		set
		{
			_DomainName = value;
		}
	}

	/// <summary>
	///  The name of the user or group that should be granted/denied permission
	///  </summary>
	public string UserOrGroupName
	{
		get
		{
			return _UserOrGroupName;
		}
		set
		{
			_UserOrGroupName = value;
		}
	}

	public SharedFolder.SharePermissions Permission
	{
		get
		{
			return _Permission;
		}
		set
		{
			_Permission = value;
		}
	}

	/// <summary>
	///  Set to True to allow the rights specified in the Permission property and False to deny the rights specified in the Permission property. 
	///  Default is True.
	///  </summary>
	public bool AllowOrDeny
	{
		get
		{
			return _AllowOrDeny;
		}
		set
		{
			_AllowOrDeny = value;
		}
	}

	public SharePermissionEntry()
	{
		_DomainName = string.Empty;
		_UserOrGroupName = string.Empty;
		_AllowOrDeny = true;
	}

	/// <summary>
	///  Creates a new instance of the SharePermissionEntry class and populates each of the properties within the instance
	///  </summary>
	/// <param name="Domain">The domain that the user in the AccountName argument belongs to. 
	///  Pass String.Empty or Nothing here if you are specifying a 'well known' identity such as the Everyone group in the AccountName argument</param>
	/// <param name="AccountName">The username or group name that this permission entry relates to</param>
	/// <param name="DesiredPermission">The share permission to grant/deny</param>
	/// <param name="AlloworDenyPermission">True to allow the permission, False to deny the permission</param>
	public SharePermissionEntry(string Domain, string AccountName, SharedFolder.SharePermissions DesiredPermission, bool AlloworDenyPermission)
	{
		_DomainName = string.Empty;
		_UserOrGroupName = string.Empty;
		_AllowOrDeny = true;
		DomainName = Domain;
		UserOrGroupName = AccountName;
		Permission = DesiredPermission;
		AllowOrDeny = AlloworDenyPermission;
	}
}
