using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Microsoft.VisualBasic.CompilerServices;

namespace DAL;
public class SharedFolder
{
	public enum NET_API_STATUS
	{
		NERR_Success = 0,
		ERROR_ACCESS_DENIED = 5,
		ERROR_INVALID_PARAMETER = 87,
		ERROR_INVALID_NAME = 123,
		ERROR_INVALID_LEVEL = 124,
		NERR_UnknownDevDir = 2116,
		NERR_RedirectedPath = 2117,
		NERR_DuplicateShare = 2118,
		NERR_BufTooSmall = 2123
	}
	public enum SharePermissions
	{
		Read = 1,
		FullControl
	}
	private enum ACCESS_MASK : uint
	{
		GENERIC_ALL = 268435456u,
		GENERIC_READ = 2147483648u,
		GENERIC_WRITE = 1073741824u,
		GENERIC_EXECUTE = 536870912u,
		STANDARD_RIGHTS_READ = 131072u,
		CHANGE = 1245631u
	}
	private enum ACCESS_MODE : uint
	{
		NOT_USED_ACCESS,
		GRANT_ACCESS,
		SET_ACCESS,
		DENY_ACCESS,
		REVOKE_ACCESS,
		SET_AUDIT_SUCCESS,
		SET_AUDIT_FAILURE
	}
	private enum MULTIPLE_TRUSTEE_OPERATION : uint
	{
		NO_MULTIPLE_TRUSTEE,
		TRUSTEE_IS_IMPERSONATE
	}
	private enum TRUSTEE_FORM : uint
	{
		TRUSTEE_IS_SID,
		TRUSTEE_IS_NAME,
		TRUSTEE_BAD_FORM,
		TRUSTEE_IS_OBJECTS_AND_SID,
		TRUSTEE_IS_OBJECTS_AND_NAME
	}
	private enum TRUSTEE_TYPE : uint
	{
		TRUSTEE_IS_UNKNOWN,
		TRUSTEE_IS_USER,
		TRUSTEE_IS_GROUP,
		TRUSTEE_IS_DOMAIN,
		TRUSTEE_IS_ALIAS,
		TRUSTEE_IS_WELL_KNOWN_GROUP,
		TRUSTEE_IS_DELETED,
		TRUSTEE_IS_INVALID,
		TRUSTEE_IS_COMPUTER
	}
	private struct SHARE_INFO_502
	{
		[MarshalAs(UnmanagedType.LPWStr)]
		public string shi502_netname;

		public uint shi502_type;

		[MarshalAs(UnmanagedType.LPWStr)]
		public string shi502_remark;

		public int shi502_permissions;

		public int shi502_max_uses;

		public int shi502_current_uses;

		[MarshalAs(UnmanagedType.LPWStr)]
		public string shi502_path;

		[MarshalAs(UnmanagedType.LPWStr)]
		public string shi502_passwd;

		public int shi502_reserved;

		public IntPtr shi502_security_descriptor;
	}
	private struct SECURITY_DESCRIPTOR
	{
		public byte Revision;

		public byte Sbz1;

		public ushort Control;

		public IntPtr Owner;

		public IntPtr Group;

		public IntPtr Sacl;

		public IntPtr Dacl;
	}
	private struct EXPLICIT_ACCESS
	{
		public uint grfAccessPermissions;

		public ACCESS_MODE grfAccessMode;

		public uint grfInheritance;

		public TRUSTEE Trustee;
	}
	private struct TRUSTEE
	{
		public uint pMultipleTrustee;

		public MULTIPLE_TRUSTEE_OPERATION MultipleTrusteeOperation;

		public TRUSTEE_FORM TrusteeForm;

		public TRUSTEE_TYPE TrusteeType;

		[MarshalAs(UnmanagedType.LPTStr)]
		public string ptstrName;
	}

	private const uint STYPE_DISKTREE = 0u;

	private const uint SECURITY_DESCRIPTOR_REVISION = 1u;

	private const uint NO_INHERITANCE = 0u;

	private const uint ERROR_NONE_MAPPED = 1332u;

	[DebuggerNonUserCode]
	public SharedFolder()
	{
	}

	[DllImport("netapi32.dll", CharSet = CharSet.Unicode)]
	private static extern NET_API_STATUS NetShareAdd([In][MarshalAs(UnmanagedType.LPWStr)] string servername, uint level, [In] ref SHARE_INFO_502 buf, out int parm_err);

	[DllImport("advapi32.dll")]
	private static extern uint InitializeSecurityDescriptor(ref SECURITY_DESCRIPTOR pSecurityDescriptor, uint dwRevision);

	[DllImport("advapi32.dll", EntryPoint = "SetEntriesInAclW")]
	private static extern uint SetEntriesInAcl(int cCountOfExplicitEntries, [In] ref EXPLICIT_ACCESS pListOfExplicitEntries, [In] IntPtr OldAcl, ref IntPtr NewAcl);

	[DllImport("advapi32.dll")]
	private static extern uint SetSecurityDescriptorDacl(ref SECURITY_DESCRIPTOR pSecurityDescriptor, [MarshalAs(UnmanagedType.Bool)] bool bDaclPresent, [In] IntPtr pDacl, [MarshalAs(UnmanagedType.Bool)] bool bDaclDefaulted);

	[DllImport("advapi32.dll", EntryPoint = "IsValidSecurityDescriptor")]
	private static extern uint IsValidSecurityDesctiptor(ref SECURITY_DESCRIPTOR pSecurityDescriptor);

	public static NET_API_STATUS ShareExistingFolder(string ShareName, string ShareComment, string LocalPath, List<SharePermissionEntry> SharePermissions, string ComputerName = null)
	{
		if ((string.IsNullOrEmpty(ShareName) || string.IsNullOrEmpty(LocalPath) || SharePermissions == null || SharePermissions.Count == 0) ? true : false)
		{
			throw new ArgumentException("Invalid argument specified - ShareName, LocalPath and SharePermissions arguments must not be empty");
		}
		IntPtr NewAcl = default(IntPtr);
		SECURITY_DESCRIPTOR pSecurityDescriptor;
		uint num7;
		checked
		{
			EXPLICIT_ACCESS[] array = new EXPLICIT_ACCESS[SharePermissions.Count - 1 + 1];
			int num = array.Length - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				string text = string.Empty;
				if (!string.IsNullOrEmpty(SharePermissions[num2].DomainName))
				{
					text = SharePermissions[num2].DomainName + "\\";
				}
				text += SharePermissions[num2].UserOrGroupName;
				TRUSTEE trustee = new TRUSTEE
				{
					MultipleTrusteeOperation = MULTIPLE_TRUSTEE_OPERATION.NO_MULTIPLE_TRUSTEE,
					pMultipleTrustee = 0u,
					TrusteeForm = TRUSTEE_FORM.TRUSTEE_IS_NAME,
					ptstrName = text,
					TrusteeType = TRUSTEE_TYPE.TRUSTEE_IS_UNKNOWN
				};
				EXPLICIT_ACCESS[] array2 = array;
				int num5 = num2;
				if (SharePermissions[num2].AllowOrDeny)
				{
					array2[num5].grfAccessMode = ACCESS_MODE.GRANT_ACCESS;
				}
				else
				{
					array2[num5].grfAccessMode = ACCESS_MODE.DENY_ACCESS;
				}
				if (SharePermissions[num2].Permission == SharedFolder.SharePermissions.Read)
				{
					array2[num5].grfAccessPermissions = 2684485632u;
				}
				else if (SharePermissions[num2].Permission == SharedFolder.SharePermissions.FullControl)
				{
					array2[num5].grfAccessPermissions = 268435456u;
				}
				array2[num5].grfInheritance = 0u;
				array2[num5].Trustee = trustee;
				uint num6 = SetEntriesInAcl(1, ref array[num2], NewAcl, ref NewAcl);
				if (num6 == 1332)
				{
					throw new ApplicationException("The account " + text + " could not be mapped to a security identifier (SID). Check that the account name is correct and that the domain where the account is held is contactable. The share has not been created");
				}
				if (unchecked((ulong)num6) != 0)
				{
					throw new ApplicationException("The account " + text + " could not be added to the ACL as the follow error was encountered: " + Conversions.ToString(num6) + ". The share has not been created");
				}
				num2++;
			}
			pSecurityDescriptor = new SECURITY_DESCRIPTOR
			{
				Revision = 1
			};
			num7 = InitializeSecurityDescriptor(ref pSecurityDescriptor, 1u);
		}
		if ((ulong)num7 == 0)
		{
			throw new ApplicationException("An error was encountered during the call to the InitializeSecurityDescriptor API. The share has not been created.You may be able to get more information on the error by checking the Err.LastDllError property");
		}
		uint num8 = SetSecurityDescriptorDacl(ref pSecurityDescriptor, bDaclPresent: true, NewAcl, bDaclDefaulted: false);
		if ((ulong)num8 == 0)
		{
			throw new ApplicationException("An error was encountered during the call to the SetSecurityDescriptorDacl API. The share has not been created.You may be able to get more information on the error by checking the Err.LastDllError property");
		}
		if ((ulong)IsValidSecurityDesctiptor(ref pSecurityDescriptor) == 0)
		{
			throw new ApplicationException("No errors were reported from previous API calls but the security descriptor is not valid. The share has not been created.");
		}
		IntPtr intPtr = Marshal.AllocCoTaskMem(Marshal.SizeOf(pSecurityDescriptor));
		Marshal.StructureToPtr(pSecurityDescriptor, intPtr, fDeleteOld: false);
		SHARE_INFO_502 buf = new SHARE_INFO_502
		{
			shi502_netname = ShareName,
			shi502_type = 0u,
			shi502_remark = ShareComment,
			shi502_permissions = 0,
			shi502_max_uses = -1,
			shi502_current_uses = 0,
			shi502_path = LocalPath,
			shi502_passwd = null,
			shi502_reserved = 0,
			shi502_security_descriptor = intPtr
		};
		int parm_err = 0;
		NET_API_STATUS result = NetShareAdd(ComputerName, 502u, ref buf, out parm_err);
		Marshal.FreeCoTaskMem(intPtr);
		return result;
	}
}
