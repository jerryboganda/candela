using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLMERGXLib;

[ComImport]
[CompilerGenerated]
[Guid("904BC742-BDDB-4365-A902-C75DC5EC4786")]
[TypeIdentifier]
public interface ISQLMerge
{
	[DispId(1)]
	string Publication
	{
		[DispId(1)]
		[return: MarshalAs(UnmanagedType.BStr)]
		get;
		[DispId(1)]
		[param: In]
		[param: MarshalAs(UnmanagedType.BStr)]
		set;
	}

	[DispId(2)]
	string Publisher
	{
		[DispId(2)]
		[return: MarshalAs(UnmanagedType.BStr)]
		get;
		[DispId(2)]
		[param: In]
		[param: MarshalAs(UnmanagedType.BStr)]
		set;
	}

	[DispId(3)]
	string PublisherDatabase
	{
		[DispId(3)]
		[return: MarshalAs(UnmanagedType.BStr)]
		get;
		[DispId(3)]
		[param: In]
		[param: MarshalAs(UnmanagedType.BStr)]
		set;
	}

	[DispId(4)]
	SECURITY_TYPE PublisherSecurityMode
	{
		[DispId(4)]
		get;
		[DispId(4)]
		[param: In]
		set;
	}

	[DispId(5)]
	string PublisherLogin
	{
		[DispId(5)]
		[return: MarshalAs(UnmanagedType.BStr)]
		get;
		[DispId(5)]
		[param: In]
		[param: MarshalAs(UnmanagedType.BStr)]
		set;
	}

	[DispId(6)]
	string PublisherPassword
	{
		[DispId(6)]
		[return: MarshalAs(UnmanagedType.BStr)]
		get;
		[DispId(6)]
		[param: In]
		[param: MarshalAs(UnmanagedType.BStr)]
		set;
	}

	void _VtblGap1_8();

	[DispId(11)]
	string Subscriber
	{
		[DispId(11)]
		[return: MarshalAs(UnmanagedType.BStr)]
		get;
		[DispId(11)]
		[param: In]
		[param: MarshalAs(UnmanagedType.BStr)]
		set;
	}

	[DispId(12)]
	string SubscriberDatabase
	{
		[DispId(12)]
		[return: MarshalAs(UnmanagedType.BStr)]
		get;
		[DispId(12)]
		[param: In]
		[param: MarshalAs(UnmanagedType.BStr)]
		set;
	}

	[DispId(13)]
	SECURITY_TYPE SubscriberSecurityMode
	{
		[DispId(13)]
		get;
		[DispId(13)]
		[param: In]
		set;
	}

	[DispId(14)]
	string SubscriberLogin
	{
		[DispId(14)]
		[return: MarshalAs(UnmanagedType.BStr)]
		get;
		[DispId(14)]
		[param: In]
		[param: MarshalAs(UnmanagedType.BStr)]
		set;
	}

	[DispId(15)]
	string SubscriberPassword
	{
		[DispId(15)]
		[return: MarshalAs(UnmanagedType.BStr)]
		get;
		[DispId(15)]
		[param: In]
		[param: MarshalAs(UnmanagedType.BStr)]
		set;
	}

	void _VtblGap2_4();

	[DispId(18)]
	SUBSCRIPTION_TYPE SubscriptionType
	{
		[DispId(18)]
		get;
		[DispId(18)]
		[param: In]
		set;
	}

	void _VtblGap3_2();

	[DispId(20)]
	short LoginTimeout
	{
		[DispId(20)]
		get;
		[DispId(20)]
		[param: In]
		set;
	}

	[DispId(21)]
	short QueryTimeout
	{
		[DispId(21)]
		get;
		[DispId(21)]
		[param: In]
		set;
	}

	void _VtblGap4_22();

	[DispId(35)]
	void Initialize();

	void _VtblGap5_2();

	[DispId(38)]
	void Run();

	[DispId(39)]
	void Terminate();
}
