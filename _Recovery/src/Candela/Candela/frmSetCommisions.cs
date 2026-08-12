using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using DAL;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmSetCommisions : Form, IGeneral
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("lbluserid")]
	private Label _lbluserid;

	[AccessedThroughProperty("lblUserIdSet")]
	private Label _lblUserIdSet;

	[AccessedThroughProperty("lblTourDriverCom")]
	private Label _lblTourDriverCom;

	[AccessedThroughProperty("txtDriverCom")]
	private TextBox _txtDriverCom;

	[AccessedThroughProperty("txtLeaderCom")]
	private TextBox _txtLeaderCom;

	[AccessedThroughProperty("lblTourLeaderCom")]
	private Label _lblTourLeaderCom;

	[AccessedThroughProperty("lblGuideCom")]
	private Label _lblGuideCom;

	[AccessedThroughProperty("lblCompanyCommisions")]
	private Label _lblCompanyCommisions;

	[AccessedThroughProperty("txtGuideCom")]
	private TextBox _txtGuideCom;

	[AccessedThroughProperty("txtCompanyCom")]
	private TextBox _txtCompanyCom;

	[AccessedThroughProperty("txtNetSales")]
	private TextBox _txtNetSales;

	[AccessedThroughProperty("lblTotalNetSales")]
	private Label _lblTotalNetSales;

	[AccessedThroughProperty("chkCompComission")]
	private CheckBox _chkCompComission;

	[AccessedThroughProperty("chkguideCom")]
	private CheckBox _chkguideCom;

	[AccessedThroughProperty("chkLeaderCom")]
	private CheckBox _chkLeaderCom;

	[AccessedThroughProperty("chkDriverCom")]
	private CheckBox _chkDriverCom;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("txtTaxTotal")]
	private TextBox _txtTaxTotal;

	[AccessedThroughProperty("btnClaimComp")]
	private Button _btnClaimComp;

	[AccessedThroughProperty("btnClaimGuide")]
	private Button _btnClaimGuide;

	[AccessedThroughProperty("btnClaimLeaderCom")]
	private Button _btnClaimLeaderCom;

	[AccessedThroughProperty("btnClaimDriverCom")]
	private Button _btnClaimDriverCom;

	[AccessedThroughProperty("txtTransportCom")]
	private TextBox _txtTransportCom;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("chkTransportCom")]
	private CheckBox _chkTransportCom;

	[AccessedThroughProperty("btnClaimTransportCom")]
	private Button _btnClaimTransportCom;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("CheckBox1")]
	private CheckBox _CheckBox1;

	[AccessedThroughProperty("chkPrintGuide")]
	private CheckBox _chkPrintGuide;

	[AccessedThroughProperty("chkPrintLeader")]
	private CheckBox _chkPrintLeader;

	[AccessedThroughProperty("chkPrintDriver")]
	private CheckBox _chkPrintDriver;

	[AccessedThroughProperty("chkPrintTransport")]
	private CheckBox _chkPrintTransport;

	[AccessedThroughProperty("ToolTip1")]
	private ToolTip _ToolTip1;

	[AccessedThroughProperty("ToolTip2")]
	private ToolTip _ToolTip2;

	[AccessedThroughProperty("ToolTip3")]
	private ToolTip _ToolTip3;

	[AccessedThroughProperty("ToolTip4")]
	private ToolTip _ToolTip4;

	private DataTable dtSales;

	private int accountId;

	private string _TourLeaderCommision;

	private bool _OpenCommisionInDisableModel;

	private string _TourDriverCommision;

	private string _TourGuideCommision;

	private string _TourTransportCommision;

	private string _TourCompanyCommision;

	private string _TourId;

	private string _UserId;

	private int _ShopId;

	private string _NetSales;

	private string _TotalTax;

	private string _Compname;

	private string _leadername;

	private string _guideName;

	private string _DriverName;

	private decimal _CompanyClaimAmount;

	private decimal _GuideClaimAmount;

	private decimal _LeaderClaimAmount;

	private decimal _DriverClaimAmount;

	private decimal _TransportClaimAmount;

	internal virtual Label lbluserid
	{
		[DebuggerNonUserCode]
		get
		{
			return _lbluserid;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lbluserid = value;
		}
	}

	internal virtual Label lblUserIdSet
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblUserIdSet;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblUserIdSet = value;
		}
	}

	internal virtual Label lblTourDriverCom
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblTourDriverCom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblTourDriverCom = value;
		}
	}

	internal virtual TextBox txtDriverCom
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtDriverCom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtDriverCom = value;
		}
	}

	internal virtual TextBox txtLeaderCom
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtLeaderCom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtLeaderCom = value;
		}
	}

	internal virtual Label lblTourLeaderCom
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblTourLeaderCom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblTourLeaderCom = value;
		}
	}

	internal virtual Label lblGuideCom
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblGuideCom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblGuideCom = value;
		}
	}

	internal virtual Label lblCompanyCommisions
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblCompanyCommisions;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblCompanyCommisions = value;
		}
	}

	internal virtual TextBox txtGuideCom
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtGuideCom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtGuideCom = value;
		}
	}

	internal virtual TextBox txtCompanyCom
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCompanyCom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCompanyCom = value;
		}
	}

	internal virtual TextBox txtNetSales
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtNetSales;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtNetSales = value;
		}
	}

	internal virtual Label lblTotalNetSales
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblTotalNetSales;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblTotalNetSales = value;
		}
	}

	internal virtual CheckBox chkCompComission
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkCompComission;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkCompComission = value;
		}
	}

	internal virtual CheckBox chkguideCom
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkguideCom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkguideCom = value;
		}
	}

	internal virtual CheckBox chkLeaderCom
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkLeaderCom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkLeaderCom = value;
		}
	}

	internal virtual CheckBox chkDriverCom
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkDriverCom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkDriverCom = value;
		}
	}

	internal virtual Label Label1
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label1 = value;
		}
	}

	internal virtual TextBox txtTaxTotal
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtTaxTotal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtTaxTotal = value;
		}
	}

	internal virtual Button btnClaimComp
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnClaimComp;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnClaimComp_Click;
			if (_btnClaimComp != null)
			{
				_btnClaimComp.Click -= value2;
			}
			_btnClaimComp = value;
			if (_btnClaimComp != null)
			{
				_btnClaimComp.Click += value2;
			}
		}
	}

	internal virtual Button btnClaimGuide
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnClaimGuide;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnClaimComp_Click;
			if (_btnClaimGuide != null)
			{
				_btnClaimGuide.Click -= value2;
			}
			_btnClaimGuide = value;
			if (_btnClaimGuide != null)
			{
				_btnClaimGuide.Click += value2;
			}
		}
	}

	internal virtual Button btnClaimLeaderCom
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnClaimLeaderCom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnClaimComp_Click;
			if (_btnClaimLeaderCom != null)
			{
				_btnClaimLeaderCom.Click -= value2;
			}
			_btnClaimLeaderCom = value;
			if (_btnClaimLeaderCom != null)
			{
				_btnClaimLeaderCom.Click += value2;
			}
		}
	}

	internal virtual Button btnClaimDriverCom
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnClaimDriverCom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnClaimComp_Click;
			if (_btnClaimDriverCom != null)
			{
				_btnClaimDriverCom.Click -= value2;
			}
			_btnClaimDriverCom = value;
			if (_btnClaimDriverCom != null)
			{
				_btnClaimDriverCom.Click += value2;
			}
		}
	}

	internal virtual TextBox txtTransportCom
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtTransportCom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtTransportCom = value;
		}
	}

	internal virtual Label Label2
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label2 = value;
		}
	}

	internal virtual CheckBox chkTransportCom
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkTransportCom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkTransportCom = value;
		}
	}

	internal virtual Button btnClaimTransportCom
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnClaimTransportCom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnClaimComp_Click;
			if (_btnClaimTransportCom != null)
			{
				_btnClaimTransportCom.Click -= value2;
			}
			_btnClaimTransportCom = value;
			if (_btnClaimTransportCom != null)
			{
				_btnClaimTransportCom.Click += value2;
			}
		}
	}

	internal virtual Label Label3
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label3 = value;
		}
	}

	internal virtual CheckBox CheckBox1
	{
		[DebuggerNonUserCode]
		get
		{
			return _CheckBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CheckBox1 = value;
		}
	}

	internal virtual CheckBox chkPrintGuide
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkPrintGuide;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkPrintGuide = value;
		}
	}

	internal virtual CheckBox chkPrintLeader
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkPrintLeader;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkPrintLeader = value;
		}
	}

	internal virtual CheckBox chkPrintDriver
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkPrintDriver;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkPrintDriver = value;
		}
	}

	internal virtual CheckBox chkPrintTransport
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkPrintTransport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkPrintTransport = value;
		}
	}

	internal virtual ToolTip ToolTip1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolTip1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolTip1 = value;
		}
	}

	internal virtual ToolTip ToolTip2
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolTip2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolTip2 = value;
		}
	}

	internal virtual ToolTip ToolTip3
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolTip3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolTip3 = value;
		}
	}

	internal virtual ToolTip ToolTip4
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolTip4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolTip4 = value;
		}
	}

	public string OpenCommisionInDisableModel
	{
		get
		{
			return Conversions.ToString(_OpenCommisionInDisableModel);
		}
		set
		{
			_OpenCommisionInDisableModel = Conversions.ToBoolean(value);
		}
	}

	public string TourLeaderCommision
	{
		get
		{
			return _TourLeaderCommision;
		}
		set
		{
			_TourLeaderCommision = value;
		}
	}

	public string TourDriverCommision
	{
		get
		{
			return _TourDriverCommision;
		}
		set
		{
			_TourDriverCommision = value;
		}
	}

	public string TourGuideCommision
	{
		get
		{
			return _TourGuideCommision;
		}
		set
		{
			_TourGuideCommision = value;
		}
	}

	public string TourTransportCommision
	{
		get
		{
			return _TourTransportCommision;
		}
		set
		{
			_TourTransportCommision = value;
		}
	}

	public string TourCompanyCommision
	{
		get
		{
			return _TourCompanyCommision;
		}
		set
		{
			_TourCompanyCommision = value;
		}
	}

	public string TourId
	{
		get
		{
			return _TourId;
		}
		set
		{
			_TourId = value;
		}
	}

	public string UserId
	{
		get
		{
			return _UserId;
		}
		set
		{
			_UserId = value;
		}
	}

	public int ShopId
	{
		get
		{
			return _ShopId;
		}
		set
		{
			_ShopId = value;
		}
	}

	public string NetSales
	{
		get
		{
			return _NetSales;
		}
		set
		{
			_NetSales = value;
		}
	}

	public string TotalTax
	{
		get
		{
			return _TotalTax;
		}
		set
		{
			_TotalTax = value;
		}
	}

	public string Compname
	{
		get
		{
			return _Compname;
		}
		set
		{
			_Compname = value;
		}
	}

	public string leadername
	{
		get
		{
			return _leadername;
		}
		set
		{
			_leadername = value;
		}
	}

	public string guideName
	{
		get
		{
			return _guideName;
		}
		set
		{
			_guideName = value;
		}
	}

	public string DriverName
	{
		get
		{
			return _DriverName;
		}
		set
		{
			_DriverName = value;
		}
	}

	public decimal CompanyClaimAmount
	{
		get
		{
			return _CompanyClaimAmount;
		}
		set
		{
			_CompanyClaimAmount = value;
		}
	}

	public decimal GuideClaimAmount
	{
		get
		{
			return _GuideClaimAmount;
		}
		set
		{
			_GuideClaimAmount = value;
		}
	}

	public decimal LeaderClaimAmount
	{
		get
		{
			return _LeaderClaimAmount;
		}
		set
		{
			_LeaderClaimAmount = value;
		}
	}

	public decimal DriverClaimAmount
	{
		get
		{
			return _DriverClaimAmount;
		}
		set
		{
			_DriverClaimAmount = value;
		}
	}

	public decimal TransportClaimAmount
	{
		get
		{
			return _TransportClaimAmount;
		}
		set
		{
			_TransportClaimAmount = value;
		}
	}

	public frmSetCommisions()
	{
		base.Load += frmSetCommisions_Load;
		base.KeyDown += frmSetCommisions_KeyDown;
		__ENCAddToList(this);
		dtSales = new DataTable();
		InitializeComponent();
	}

	[DebuggerNonUserCode]
	private static void __ENCAddToList(object value)
	{
		checked
		{
			lock (__ENCList)
			{
				if (__ENCList.Count == __ENCList.Capacity)
				{
					int num = 0;
					int num2 = __ENCList.Count - 1;
					int num3 = 0;
					while (true)
					{
						int num4 = num3;
						int num5 = num2;
						if (num4 > num5)
						{
							break;
						}
						WeakReference weakReference = __ENCList[num3];
						if (weakReference.IsAlive)
						{
							if (num3 != num)
							{
								__ENCList[num] = __ENCList[num3];
							}
							num++;
						}
						num3++;
					}
					__ENCList.RemoveRange(num, __ENCList.Count - num);
					__ENCList.Capacity = __ENCList.Count;
				}
				__ENCList.Add(new WeakReference(RuntimeHelpers.GetObjectValue(value)));
			}
		}
	}

	[DebuggerNonUserCode]
	protected override void Dispose(bool disposing)
	{
		try
		{
			if ((disposing && components != null) ? true : false)
			{
				components.Dispose();
			}
		}
		finally
		{
			base.Dispose(disposing);
		}
	}

	[System.Diagnostics.DebuggerStepThrough]
	private void InitializeComponent()
	{
		this.components = new System.ComponentModel.Container();
		this.lbluserid = new System.Windows.Forms.Label();
		this.lblUserIdSet = new System.Windows.Forms.Label();
		this.lblTourDriverCom = new System.Windows.Forms.Label();
		this.txtDriverCom = new System.Windows.Forms.TextBox();
		this.txtLeaderCom = new System.Windows.Forms.TextBox();
		this.lblTourLeaderCom = new System.Windows.Forms.Label();
		this.lblGuideCom = new System.Windows.Forms.Label();
		this.lblCompanyCommisions = new System.Windows.Forms.Label();
		this.txtGuideCom = new System.Windows.Forms.TextBox();
		this.txtCompanyCom = new System.Windows.Forms.TextBox();
		this.txtNetSales = new System.Windows.Forms.TextBox();
		this.lblTotalNetSales = new System.Windows.Forms.Label();
		this.chkCompComission = new System.Windows.Forms.CheckBox();
		this.chkguideCom = new System.Windows.Forms.CheckBox();
		this.chkLeaderCom = new System.Windows.Forms.CheckBox();
		this.chkDriverCom = new System.Windows.Forms.CheckBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.txtTaxTotal = new System.Windows.Forms.TextBox();
		this.btnClaimComp = new System.Windows.Forms.Button();
		this.btnClaimGuide = new System.Windows.Forms.Button();
		this.btnClaimLeaderCom = new System.Windows.Forms.Button();
		this.btnClaimDriverCom = new System.Windows.Forms.Button();
		this.txtTransportCom = new System.Windows.Forms.TextBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.chkTransportCom = new System.Windows.Forms.CheckBox();
		this.btnClaimTransportCom = new System.Windows.Forms.Button();
		this.Label3 = new System.Windows.Forms.Label();
		this.CheckBox1 = new System.Windows.Forms.CheckBox();
		this.chkPrintGuide = new System.Windows.Forms.CheckBox();
		this.chkPrintLeader = new System.Windows.Forms.CheckBox();
		this.chkPrintDriver = new System.Windows.Forms.CheckBox();
		this.chkPrintTransport = new System.Windows.Forms.CheckBox();
		this.ToolTip1 = new System.Windows.Forms.ToolTip(this.components);
		this.ToolTip2 = new System.Windows.Forms.ToolTip(this.components);
		this.ToolTip3 = new System.Windows.Forms.ToolTip(this.components);
		this.ToolTip4 = new System.Windows.Forms.ToolTip(this.components);
		this.SuspendLayout();
		this.lbluserid.AutoSize = true;
		System.Windows.Forms.Label label = this.lbluserid;
		System.Drawing.Point location = new System.Drawing.Point(12, 192);
		label.Location = location;
		this.lbluserid.Name = "lbluserid";
		System.Windows.Forms.Label label2 = this.lbluserid;
		System.Drawing.Size size = new System.Drawing.Size(43, 13);
		label2.Size = size;
		this.lbluserid.TabIndex = 0;
		this.lbluserid.Text = "User ID";
		this.lbluserid.Visible = false;
		this.lblUserIdSet.AutoSize = true;
		System.Windows.Forms.Label label3 = this.lblUserIdSet;
		location = new System.Drawing.Point(115, 192);
		label3.Location = location;
		this.lblUserIdSet.Name = "lblUserIdSet";
		System.Windows.Forms.Label label4 = this.lblUserIdSet;
		size = new System.Drawing.Size(39, 13);
		label4.Size = size;
		this.lblUserIdSet.TabIndex = 0;
		this.lblUserIdSet.Text = "Label1";
		this.lblUserIdSet.Visible = false;
		this.lblTourDriverCom.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Label label5 = this.lblTourDriverCom;
		location = new System.Drawing.Point(12, 121);
		label5.Location = location;
		this.lblTourDriverCom.Name = "lblTourDriverCom";
		System.Windows.Forms.Label label6 = this.lblTourDriverCom;
		size = new System.Drawing.Size(100, 15);
		label6.Size = size;
		this.lblTourDriverCom.TabIndex = 20;
		this.lblTourDriverCom.Text = "Tour Driver Com:";
		this.txtDriverCom.Enabled = false;
		System.Windows.Forms.TextBox textBox = this.txtDriverCom;
		location = new System.Drawing.Point(127, 120);
		textBox.Location = location;
		this.txtDriverCom.MaxLength = 50;
		this.txtDriverCom.Name = "txtDriverCom";
		System.Windows.Forms.TextBox textBox2 = this.txtDriverCom;
		size = new System.Drawing.Size(222, 20);
		textBox2.Size = size;
		this.txtDriverCom.TabIndex = 21;
		this.txtLeaderCom.Enabled = false;
		System.Windows.Forms.TextBox textBox3 = this.txtLeaderCom;
		location = new System.Drawing.Point(128, 94);
		textBox3.Location = location;
		this.txtLeaderCom.MaxLength = 250;
		this.txtLeaderCom.Name = "txtLeaderCom";
		System.Windows.Forms.TextBox textBox4 = this.txtLeaderCom;
		size = new System.Drawing.Size(221, 20);
		textBox4.Size = size;
		this.txtLeaderCom.TabIndex = 19;
		this.txtLeaderCom.Tag = "";
		this.lblTourLeaderCom.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Label label7 = this.lblTourLeaderCom;
		location = new System.Drawing.Point(12, 95);
		label7.Location = location;
		this.lblTourLeaderCom.Name = "lblTourLeaderCom";
		System.Windows.Forms.Label label8 = this.lblTourLeaderCom;
		size = new System.Drawing.Size(100, 15);
		label8.Size = size;
		this.lblTourLeaderCom.TabIndex = 18;
		this.lblTourLeaderCom.Text = "Tour Leader Com:";
		this.lblGuideCom.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Label label9 = this.lblGuideCom;
		location = new System.Drawing.Point(13, 71);
		label9.Location = location;
		this.lblGuideCom.Name = "lblGuideCom";
		System.Windows.Forms.Label label10 = this.lblGuideCom;
		size = new System.Drawing.Size(100, 15);
		label10.Size = size;
		this.lblGuideCom.TabIndex = 16;
		this.lblGuideCom.Text = "Tour Guide Com:";
		this.lblCompanyCommisions.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Label label11 = this.lblCompanyCommisions;
		location = new System.Drawing.Point(12, 43);
		label11.Location = location;
		this.lblCompanyCommisions.Name = "lblCompanyCommisions";
		System.Windows.Forms.Label label12 = this.lblCompanyCommisions;
		size = new System.Drawing.Size(109, 15);
		label12.Size = size;
		this.lblCompanyCommisions.TabIndex = 14;
		this.lblCompanyCommisions.Text = "Tour Company Com:";
		this.txtGuideCom.Enabled = false;
		System.Windows.Forms.TextBox textBox5 = this.txtGuideCom;
		location = new System.Drawing.Point(128, 69);
		textBox5.Location = location;
		this.txtGuideCom.MaxLength = 250;
		this.txtGuideCom.Name = "txtGuideCom";
		System.Windows.Forms.TextBox textBox6 = this.txtGuideCom;
		size = new System.Drawing.Size(221, 20);
		textBox6.Size = size;
		this.txtGuideCom.TabIndex = 17;
		this.txtGuideCom.Tag = "IsRequired";
		this.txtCompanyCom.Enabled = false;
		System.Windows.Forms.TextBox textBox7 = this.txtCompanyCom;
		location = new System.Drawing.Point(127, 43);
		textBox7.Location = location;
		this.txtCompanyCom.MaxLength = 250;
		this.txtCompanyCom.Name = "txtCompanyCom";
		System.Windows.Forms.TextBox textBox8 = this.txtCompanyCom;
		size = new System.Drawing.Size(222, 20);
		textBox8.Size = size;
		this.txtCompanyCom.TabIndex = 15;
		this.txtCompanyCom.Tag = "IsRequired";
		this.txtNetSales.Enabled = false;
		System.Windows.Forms.TextBox textBox9 = this.txtNetSales;
		location = new System.Drawing.Point(128, 17);
		textBox9.Location = location;
		this.txtNetSales.MaxLength = 250;
		this.txtNetSales.Name = "txtNetSales";
		System.Windows.Forms.TextBox textBox10 = this.txtNetSales;
		size = new System.Drawing.Size(221, 20);
		textBox10.Size = size;
		this.txtNetSales.TabIndex = 13;
		this.txtNetSales.Tag = "IsRequired";
		this.lblTotalNetSales.BackColor = System.Drawing.Color.Transparent;
		this.lblTotalNetSales.Enabled = false;
		System.Windows.Forms.Label label13 = this.lblTotalNetSales;
		location = new System.Drawing.Point(12, 18);
		label13.Location = location;
		this.lblTotalNetSales.Name = "lblTotalNetSales";
		System.Windows.Forms.Label label14 = this.lblTotalNetSales;
		size = new System.Drawing.Size(100, 15);
		label14.Size = size;
		this.lblTotalNetSales.TabIndex = 12;
		this.lblTotalNetSales.Text = "Total Net Sales";
		this.chkCompComission.AutoSize = true;
		this.chkCompComission.Enabled = false;
		System.Windows.Forms.CheckBox checkBox = this.chkCompComission;
		location = new System.Drawing.Point(370, 45);
		checkBox.Location = location;
		this.chkCompComission.Name = "chkCompComission";
		System.Windows.Forms.CheckBox checkBox2 = this.chkCompComission;
		size = new System.Drawing.Size(121, 17);
		checkBox2.Size = size;
		this.chkCompComission.TabIndex = 22;
		this.chkCompComission.Text = "Commission Claimed";
		this.chkCompComission.UseVisualStyleBackColor = true;
		this.chkguideCom.AutoSize = true;
		this.chkguideCom.Enabled = false;
		System.Windows.Forms.CheckBox checkBox3 = this.chkguideCom;
		location = new System.Drawing.Point(370, 68);
		checkBox3.Location = location;
		this.chkguideCom.Name = "chkguideCom";
		System.Windows.Forms.CheckBox checkBox4 = this.chkguideCom;
		size = new System.Drawing.Size(121, 17);
		checkBox4.Size = size;
		this.chkguideCom.TabIndex = 22;
		this.chkguideCom.Text = "Commission Claimed";
		this.chkguideCom.UseVisualStyleBackColor = true;
		this.chkLeaderCom.AutoSize = true;
		this.chkLeaderCom.Enabled = false;
		System.Windows.Forms.CheckBox checkBox5 = this.chkLeaderCom;
		location = new System.Drawing.Point(370, 95);
		checkBox5.Location = location;
		this.chkLeaderCom.Name = "chkLeaderCom";
		System.Windows.Forms.CheckBox checkBox6 = this.chkLeaderCom;
		size = new System.Drawing.Size(121, 17);
		checkBox6.Size = size;
		this.chkLeaderCom.TabIndex = 22;
		this.chkLeaderCom.Text = "Commission Claimed";
		this.chkLeaderCom.UseVisualStyleBackColor = true;
		this.chkDriverCom.AutoSize = true;
		this.chkDriverCom.Enabled = false;
		System.Windows.Forms.CheckBox checkBox7 = this.chkDriverCom;
		location = new System.Drawing.Point(370, 118);
		checkBox7.Location = location;
		this.chkDriverCom.Name = "chkDriverCom";
		System.Windows.Forms.CheckBox checkBox8 = this.chkDriverCom;
		size = new System.Drawing.Size(121, 17);
		checkBox8.Size = size;
		this.chkDriverCom.TabIndex = 22;
		this.chkDriverCom.Text = "Commission Claimed";
		this.chkDriverCom.UseVisualStyleBackColor = true;
		this.Label1.Enabled = false;
		System.Windows.Forms.Label label15 = this.Label1;
		location = new System.Drawing.Point(371, 18);
		label15.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label16 = this.Label1;
		size = new System.Drawing.Size(100, 15);
		label16.Size = size;
		this.Label1.TabIndex = 12;
		this.Label1.Text = "Total Tax";
		this.txtTaxTotal.Enabled = false;
		System.Windows.Forms.TextBox textBox11 = this.txtTaxTotal;
		location = new System.Drawing.Point(491, 17);
		textBox11.Location = location;
		this.txtTaxTotal.MaxLength = 250;
		this.txtTaxTotal.Name = "txtTaxTotal";
		System.Windows.Forms.TextBox textBox12 = this.txtTaxTotal;
		size = new System.Drawing.Size(217, 20);
		textBox12.Size = size;
		this.txtTaxTotal.TabIndex = 13;
		this.txtTaxTotal.Tag = "IsRequired";
		System.Windows.Forms.Button button = this.btnClaimComp;
		location = new System.Drawing.Point(491, 39);
		button.Location = location;
		this.btnClaimComp.Name = "btnClaimComp";
		System.Windows.Forms.Button button2 = this.btnClaimComp;
		size = new System.Drawing.Size(117, 23);
		button2.Size = size;
		this.btnClaimComp.TabIndex = 23;
		this.btnClaimComp.Text = "Claim Commission";
		this.btnClaimComp.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnClaimGuide;
		location = new System.Drawing.Point(491, 64);
		button3.Location = location;
		this.btnClaimGuide.Name = "btnClaimGuide";
		System.Windows.Forms.Button button4 = this.btnClaimGuide;
		size = new System.Drawing.Size(117, 23);
		button4.Size = size;
		this.btnClaimGuide.TabIndex = 23;
		this.btnClaimGuide.Text = "Claim Commission";
		this.btnClaimGuide.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button5 = this.btnClaimLeaderCom;
		location = new System.Drawing.Point(491, 87);
		button5.Location = location;
		this.btnClaimLeaderCom.Name = "btnClaimLeaderCom";
		System.Windows.Forms.Button button6 = this.btnClaimLeaderCom;
		size = new System.Drawing.Size(117, 23);
		button6.Size = size;
		this.btnClaimLeaderCom.TabIndex = 23;
		this.btnClaimLeaderCom.Text = "Claim Commission";
		this.btnClaimLeaderCom.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button7 = this.btnClaimDriverCom;
		location = new System.Drawing.Point(491, 112);
		button7.Location = location;
		this.btnClaimDriverCom.Name = "btnClaimDriverCom";
		System.Windows.Forms.Button button8 = this.btnClaimDriverCom;
		size = new System.Drawing.Size(117, 23);
		button8.Size = size;
		this.btnClaimDriverCom.TabIndex = 23;
		this.btnClaimDriverCom.Text = "Claim Commission";
		this.btnClaimDriverCom.UseVisualStyleBackColor = true;
		this.txtTransportCom.Enabled = false;
		System.Windows.Forms.TextBox textBox13 = this.txtTransportCom;
		location = new System.Drawing.Point(127, 148);
		textBox13.Location = location;
		this.txtTransportCom.MaxLength = 50;
		this.txtTransportCom.Name = "txtTransportCom";
		System.Windows.Forms.TextBox textBox14 = this.txtTransportCom;
		size = new System.Drawing.Size(222, 20);
		textBox14.Size = size;
		this.txtTransportCom.TabIndex = 21;
		this.Label2.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Label label17 = this.Label2;
		location = new System.Drawing.Point(12, 149);
		label17.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label18 = this.Label2;
		size = new System.Drawing.Size(109, 15);
		label18.Size = size;
		this.Label2.TabIndex = 20;
		this.Label2.Text = "Tour Transport Com:";
		this.chkTransportCom.AutoSize = true;
		this.chkTransportCom.Enabled = false;
		System.Windows.Forms.CheckBox checkBox9 = this.chkTransportCom;
		location = new System.Drawing.Point(370, 147);
		checkBox9.Location = location;
		this.chkTransportCom.Name = "chkTransportCom";
		System.Windows.Forms.CheckBox checkBox10 = this.chkTransportCom;
		size = new System.Drawing.Size(121, 17);
		checkBox10.Size = size;
		this.chkTransportCom.TabIndex = 22;
		this.chkTransportCom.Text = "Commission Claimed";
		this.chkTransportCom.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button9 = this.btnClaimTransportCom;
		location = new System.Drawing.Point(491, 141);
		button9.Location = location;
		this.btnClaimTransportCom.Name = "btnClaimTransportCom";
		System.Windows.Forms.Button button10 = this.btnClaimTransportCom;
		size = new System.Drawing.Size(117, 23);
		button10.Size = size;
		this.btnClaimTransportCom.TabIndex = 23;
		this.btnClaimTransportCom.Text = "Claim Commission";
		this.btnClaimTransportCom.UseVisualStyleBackColor = true;
		this.Label3.AutoSize = true;
		this.Label3.BackColor = System.Drawing.Color.Transparent;
		this.Label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.5f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label3.ForeColor = System.Drawing.Color.Red;
		System.Windows.Forms.Label label19 = this.Label3;
		location = new System.Drawing.Point(12, 234);
		label19.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label20 = this.Label3;
		size = new System.Drawing.Size(494, 16);
		label20.Size = size;
		this.Label3.TabIndex = 0;
		this.Label3.Text = "NOTE: Only Admin/HO user is allowed to claim company's commission";
		this.CheckBox1.AutoSize = true;
		this.CheckBox1.Enabled = false;
		System.Windows.Forms.CheckBox checkBox11 = this.CheckBox1;
		location = new System.Drawing.Point(614, 45);
		checkBox11.Location = location;
		this.CheckBox1.Name = "CheckBox1";
		System.Windows.Forms.CheckBox checkBox12 = this.CheckBox1;
		size = new System.Drawing.Size(82, 17);
		checkBox12.Size = size;
		this.CheckBox1.TabIndex = 24;
		this.CheckBox1.Text = "Print Report";
		this.CheckBox1.UseVisualStyleBackColor = true;
		this.CheckBox1.Visible = false;
		this.chkPrintGuide.AutoSize = true;
		this.chkPrintGuide.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.CheckBox checkBox13 = this.chkPrintGuide;
		location = new System.Drawing.Point(614, 71);
		checkBox13.Location = location;
		this.chkPrintGuide.Name = "chkPrintGuide";
		System.Windows.Forms.CheckBox checkBox14 = this.chkPrintGuide;
		size = new System.Drawing.Size(82, 17);
		checkBox14.Size = size;
		this.chkPrintGuide.TabIndex = 24;
		this.chkPrintGuide.Text = "Print Report";
		this.chkPrintGuide.UseVisualStyleBackColor = false;
		this.chkPrintLeader.AutoSize = true;
		this.chkPrintLeader.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.CheckBox checkBox15 = this.chkPrintLeader;
		location = new System.Drawing.Point(614, 95);
		checkBox15.Location = location;
		this.chkPrintLeader.Name = "chkPrintLeader";
		System.Windows.Forms.CheckBox checkBox16 = this.chkPrintLeader;
		size = new System.Drawing.Size(82, 17);
		checkBox16.Size = size;
		this.chkPrintLeader.TabIndex = 24;
		this.chkPrintLeader.Text = "Print Report";
		this.chkPrintLeader.UseVisualStyleBackColor = false;
		this.chkPrintDriver.AutoSize = true;
		this.chkPrintDriver.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.CheckBox checkBox17 = this.chkPrintDriver;
		location = new System.Drawing.Point(614, 120);
		checkBox17.Location = location;
		this.chkPrintDriver.Name = "chkPrintDriver";
		System.Windows.Forms.CheckBox checkBox18 = this.chkPrintDriver;
		size = new System.Drawing.Size(82, 17);
		checkBox18.Size = size;
		this.chkPrintDriver.TabIndex = 24;
		this.chkPrintDriver.Text = "Print Report";
		this.chkPrintDriver.UseVisualStyleBackColor = false;
		this.chkPrintTransport.AutoSize = true;
		this.chkPrintTransport.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.CheckBox checkBox19 = this.chkPrintTransport;
		location = new System.Drawing.Point(614, 150);
		checkBox19.Location = location;
		this.chkPrintTransport.Name = "chkPrintTransport";
		System.Windows.Forms.CheckBox checkBox20 = this.chkPrintTransport;
		size = new System.Drawing.Size(82, 17);
		checkBox20.Size = size;
		this.chkPrintTransport.TabIndex = 24;
		this.chkPrintTransport.Text = "Print Report";
		this.chkPrintTransport.UseVisualStyleBackColor = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(728, 262);
		this.ClientSize = size;
		this.Controls.Add(this.chkPrintTransport);
		this.Controls.Add(this.chkPrintDriver);
		this.Controls.Add(this.chkPrintLeader);
		this.Controls.Add(this.chkPrintGuide);
		this.Controls.Add(this.CheckBox1);
		this.Controls.Add(this.btnClaimTransportCom);
		this.Controls.Add(this.btnClaimDriverCom);
		this.Controls.Add(this.btnClaimGuide);
		this.Controls.Add(this.btnClaimLeaderCom);
		this.Controls.Add(this.btnClaimComp);
		this.Controls.Add(this.chkTransportCom);
		this.Controls.Add(this.chkDriverCom);
		this.Controls.Add(this.chkguideCom);
		this.Controls.Add(this.chkLeaderCom);
		this.Controls.Add(this.chkCompComission);
		this.Controls.Add(this.Label2);
		this.Controls.Add(this.txtTransportCom);
		this.Controls.Add(this.lblTourDriverCom);
		this.Controls.Add(this.txtDriverCom);
		this.Controls.Add(this.txtLeaderCom);
		this.Controls.Add(this.lblTourLeaderCom);
		this.Controls.Add(this.lblGuideCom);
		this.Controls.Add(this.lblCompanyCommisions);
		this.Controls.Add(this.txtGuideCom);
		this.Controls.Add(this.txtCompanyCom);
		this.Controls.Add(this.txtTaxTotal);
		this.Controls.Add(this.Label1);
		this.Controls.Add(this.txtNetSales);
		this.Controls.Add(this.lblTotalNetSales);
		this.Controls.Add(this.lblUserIdSet);
		this.Controls.Add(this.Label3);
		this.Controls.Add(this.lbluserid);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmSetCommisions";
		this.ShowInTaskbar = false;
		this.Text = "Claim Commissions";
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	public void ApplyGridSettings(string Condition = "")
	{
	}

	void IGeneral.ApplyGridSettings(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ApplyGridSettings
		this.ApplyGridSettings(Condition);
	}

	public void ApplySecurity(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
	}

	void IGeneral.ApplySecurity(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ApplySecurity
		this.ApplySecurity(Mode, Condition);
	}

	public bool Delete(string Condition = "")
	{
		bool result = default(bool);
		return result;
	}

	bool IGeneral.Delete(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Delete
		return this.Delete(Condition);
	}

	public void FillCombos(string Condition = "")
	{
		try
		{
			lblUserIdSet.Text = Conversions.ToString(ModUtlVariables.gObjUserInfo.UserID);
			TourDAL tourDAL = new TourDAL();
			accountId = tourDAL.getAccountId();
			decimal num = 0m;
			if (dtSales.Rows.Count > 0)
			{
				num = Convert.ToDecimal(RuntimeHelpers.GetObjectValue(dtSales.Compute("SUM(NetSales)", string.Empty)));
				decimal num2 = Convert.ToDecimal(RuntimeHelpers.GetObjectValue(dtSales.Compute("SUM(tax)", string.Empty)));
				NetSales = num.ToString();
				txtNetSales.Text = Strings.Format(Math.Round(num, global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
				TotalTax = num2.ToString();
				if ((Conversions.ToDouble(TourCompanyCommision) > 0.0) & (decimal.Compare(CompanyClaimAmount, 0m) == 0) & !Conversions.ToBoolean(OpenCommisionInDisableModel))
				{
					txtCompanyCom.Text = Strings.Format(Math.Round(Convert.ToDouble(num) * (Conversions.ToDouble(TourCompanyCommision) / 100.0), global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
				}
				else
				{
					if (decimal.Compare(CompanyClaimAmount, 0m) > 0)
					{
						txtCompanyCom.Text = Conversions.ToString(CompanyClaimAmount);
						chkCompComission.Checked = true;
					}
					else
					{
						txtCompanyCom.Text = Conversions.ToString(0);
					}
					btnClaimComp.Enabled = false;
				}
				if ((Conversions.ToDouble(TourGuideCommision) > 0.0) & (decimal.Compare(GuideClaimAmount, 0m) == 0) & !Conversions.ToBoolean(OpenCommisionInDisableModel))
				{
					txtGuideCom.Text = Strings.Format(Math.Round(Convert.ToDouble(num) * (Conversions.ToDouble(TourGuideCommision) / 100.0), global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
				}
				else
				{
					if (decimal.Compare(GuideClaimAmount, 0m) > 0)
					{
						txtGuideCom.Text = Conversions.ToString(GuideClaimAmount);
						chkguideCom.Checked = true;
					}
					else
					{
						txtGuideCom.Text = Conversions.ToString(0);
					}
					btnClaimGuide.Enabled = false;
				}
				if ((Conversions.ToDouble(TourDriverCommision) > 0.0) & (decimal.Compare(DriverClaimAmount, 0m) == 0) & !Conversions.ToBoolean(OpenCommisionInDisableModel))
				{
					txtDriverCom.Text = Strings.Format(Math.Round(Convert.ToDouble(num) * (Conversions.ToDouble(TourDriverCommision) / 100.0), global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
				}
				else
				{
					if (decimal.Compare(DriverClaimAmount, 0m) > 0)
					{
						txtDriverCom.Text = Conversions.ToString(DriverClaimAmount);
						chkDriverCom.Checked = true;
					}
					else
					{
						txtDriverCom.Text = Conversions.ToString(0);
					}
					btnClaimDriverCom.Enabled = false;
				}
				if ((Conversions.ToDouble(TourLeaderCommision) > 0.0) & (decimal.Compare(LeaderClaimAmount, 0m) == 0) & !Conversions.ToBoolean(OpenCommisionInDisableModel))
				{
					txtLeaderCom.Text = Strings.Format(Math.Round(Convert.ToDouble(num) * (Conversions.ToDouble(TourLeaderCommision) / 100.0), global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
				}
				else
				{
					if (decimal.Compare(LeaderClaimAmount, 0m) > 0)
					{
						txtLeaderCom.Text = Conversions.ToString(LeaderClaimAmount);
						chkLeaderCom.Checked = true;
					}
					else
					{
						txtLeaderCom.Text = Conversions.ToString(0);
					}
					btnClaimLeaderCom.Enabled = false;
				}
				if ((Conversions.ToDouble(TourTransportCommision) > 0.0) & (decimal.Compare(TransportClaimAmount, 0m) == 0) & !Conversions.ToBoolean(OpenCommisionInDisableModel))
				{
					txtTransportCom.Text = Strings.Format(Math.Round(Convert.ToDouble(num) * (Conversions.ToDouble(TourTransportCommision) / 100.0), global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
				}
				else
				{
					if (decimal.Compare(TransportClaimAmount, 0m) > 0)
					{
						txtTransportCom.Text = Conversions.ToString(TransportClaimAmount);
						chkTransportCom.Checked = true;
					}
					else
					{
						txtTransportCom.Text = Conversions.ToString(0);
					}
					btnClaimTransportCom.Enabled = false;
				}
				if (Operators.CompareString(TotalTax, "", TextCompare: false) != 0)
				{
					txtTaxTotal.Text = Strings.Format(Math.Round(Convert.ToDecimal(TotalTax), global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
				}
				else
				{
					txtTaxTotal.Text = Conversions.ToString(0);
				}
			}
			else
			{
				txtNetSales.Text = Conversions.ToString(0);
				txtCompanyCom.Text = Conversions.ToString(0);
				txtDriverCom.Text = Conversions.ToString(0);
				txtGuideCom.Text = Conversions.ToString(0);
				txtLeaderCom.Text = Conversions.ToString(0);
				txtTaxTotal.Text = Conversions.ToString(0);
				txtTransportCom.Text = Conversions.ToString(0);
				btnClaimComp.Enabled = false;
				btnClaimGuide.Enabled = false;
				btnClaimLeaderCom.Enabled = false;
				btnClaimTransportCom.Enabled = false;
				btnClaimDriverCom.Enabled = false;
			}
			chkCompComission.Visible = false;
			btnClaimComp.Visible = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	void IGeneral.FillCombos(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillCombos
		this.FillCombos(Condition);
	}

	public void FillModel(string Condition = "")
	{
	}

	void IGeneral.FillModel(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillModel
		this.FillModel(Condition);
	}

	public void GetAllRecords(string Condition = "")
	{
	}

	void IGeneral.GetAllRecords(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetAllRecords
		this.GetAllRecords(Condition);
	}

	public bool IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		bool result = default(bool);
		return result;
	}

	bool IGeneral.IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in IsValidate
		return this.IsValidate(Mode, Condition);
	}

	public void ReSetControls(string Condition = "")
	{
	}

	void IGeneral.ReSetControls(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ReSetControls
		this.ReSetControls(Condition);
	}

	public bool Save(string Condition = "")
	{
		bool result = default(bool);
		return result;
	}

	bool IGeneral.Save(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Save
		return this.Save(Condition);
	}

	public void SetButtonImages()
	{
	}

	void IGeneral.SetButtonImages()
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetButtonImages
		this.SetButtonImages();
	}

	public void SetConfigurationBaseSetting()
	{
	}

	void IGeneral.SetConfigurationBaseSetting()
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetConfigurationBaseSetting
		this.SetConfigurationBaseSetting();
	}

	public void SetNavigationButtons(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
	}

	void IGeneral.SetNavigationButtons(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetNavigationButtons
		this.SetNavigationButtons(Mode, Condition);
	}

	public bool Update1(string Condition = "")
	{
		bool result = default(bool);
		return result;
	}

	bool IGeneral.Update(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Update1
		return this.Update1(Condition);
	}

	private void frmSetCommisions_Load(object sender, EventArgs e)
	{
		try
		{
			Icon = Icon.FromHandle(((Bitmap)ModUtlVariables.gobjMyImageListForOperationBar.Images["Candela2"]).GetHicon());
			ToolTip1.SetToolTip(chkPrintDriver, "Check this to print Receipt While Claiming Commission");
			ToolTip2.SetToolTip(chkPrintDriver, "Check this to print Receipt While Claiming Commission");
			ToolTip3.SetToolTip(chkPrintDriver, "Check this to print Receipt While Claiming Commission");
			ToolTip4.SetToolTip(chkPrintDriver, "Check this to print Receipt While Claiming Commission");
			dtSales = SettblSalesByTourID(ShopId, Conversions.ToInteger(TourId));
			if (dtSales.Rows.Count > 0)
			{
				dtSales.Columns.Add(new DataColumn("NetSales", typeof(double)));
				dtSales.Columns["NetSales"].Expression = "iif(showtagprice= 'True', (isnull([Sales],0) - (isnull([Discount],0) + isnull([Cust. Discount],0) + isnull([MKT Discount],0) - isnull([Adj Discount],0)) ) - isnull(Tax,0) ,isnull([Sales],0) - (isnull([Discount],0) + isnull([Cust. Discount],0) + isnull([MKT Discount],0) - isnull([Adj Discount],0)))";
			}
			FillCombos();
			Label3.Font = new Font("Microsoft Sans Serif", 9f, FontStyle.Bold);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private static DataTable SettblSalesByTourID(int ShopID, int tourID)
	{
		try
		{
			string strSql = "SELECT tblDefShops.shop_name AS Shop,CONVERT(datetime, LEFT(tblsales.sale_date, 11)) AS Date,tblsales.sale_date AS Time,tblsales.sale_id AS Invoice,ISNULL(tblsaleslineitems.Unit_price, 0) AS [Retail Price],ISNULL(tblsaleslineitems.qty, 0) AS Quantity,ISNULL((tblsaleslineitems.unit_price * tblsaleslineitems.qty), 0) AS [Sales],ISNULL(tblsaleslineitems.product_discount_amount, 0) * ISNULL(tblsaleslineitems.qty, 0) AS Discount,ISNULL(product_mkt_Discount, 0) AS [Mkt Discount],ISNULL(product_adj_Discount, 0) [Adj Discount], tblSales.Cash_amt AS [Cash Amt], tblSales.Card_amt AS [Credit Card Amt], CASE WHEN (ISNULL(tblsaleslineitems.CustomerDiscount, 0) = 0) THEN ISNULL(tblsaleslineitems.mem_discount_amount, 0) ELSE ISNULL(tblsaleslineitems.CustomerDiscount, 0) END * ISNULL(tblsaleslineitems.qty, 0) AS [Cust. Discount], (CASE WHEN tblSales.isMixSale = 'True' THEN 'Cash and CC' WHEN ISNULL(tblSales.credit_card_id, 0) > 0 THEN 'Credit Card' WHEN ISNULL(tblsales.isCreditSale, 0) > 0 THEN 'Credit Sales' ELSE 'Cash Sales' END) AS [MOP], (ISNULL(tblSalesLineItems.qty, 0) * ISNULL(tblSalesLineItems.avg_Cost, 0)) AS [Cost], CASE WHEN ISNULL(tblSales.showtagprice, 0) = 0 THEN (tblSalesLineItems.qty * tblSalesLineItems.Unit_price) - ((ISNULL(tblSalesLineItems.product_discount_amount, 0) * ISNULL(tblSalesLineItems.qty, 0)) + (CASE WHEN (ISNULL(tblSalesLineItems.CustomerDiscount, 0) = 0) THEN ISNULL(tblSalesLineItems.mem_discount_amount, 0) ELSE ISNULL(tblSalesLineItems.CustomerDiscount, 0) END * ISNULL(tblSalesLineItems.qty, 0)) + ISNULL(tblSalesLineItems.product_mkt_Discount, 0) - ISNULL(tblSalesLineItems.product_adj_Discount, 0)) - (tblSalesLineItems.qty * tblSalesLineItems.avg_Cost) ELSE (tblSalesLineItems.qty * tblSalesLineItems.Unit_price) - (ISNULL(tblsaleslineItems.vatchargedperunit, 0) * (tblSalesLineItems.qty / CASE ISNULL(tblSalesLineItems.pro_weight, 0) WHEN 0 THEN 1 ELSE tblSalesLineItems.pro_weight END)) - ((ISNULL(tblSalesLineItems.product_discount_amount, 0) * ISNULL(tblSalesLineItems.qty, 0)) + (CASE WHEN (ISNULL(tblSalesLineItems.CustomerDiscount, 0) = 0) THEN ISNULL(tblSalesLineItems.mem_discount_amount, 0) ELSE ISNULL(tblSalesLineItems.CustomerDiscount, 0) END * ISNULL(tblSalesLineItems.qty, 0)) + ISNULL(tblSalesLineItems.product_mkt_Discount, 0) - ISNULL(tblSalesLineItems.product_adj_Discount, 0)) - (tblSalesLineItems.qty * tblSalesLineItems.avg_Cost) END AS [Gross Margin], CASE WHEN ISNULL(tblSales.showtagprice, 0) = 0 THEN (tblSalesLineItems.qty * tblSalesLineItems.Unit_price) - ((ISNULL(tblSalesLineItems.product_discount_amount, 0) * ISNULL(tblSalesLineItems.qty, 0)) + (CASE WHEN (ISNULL(tblSalesLineItems.CustomerDiscount, 0) = 0) THEN ISNULL(tblSalesLineItems.mem_discount_amount, 0) ELSE ISNULL(tblSalesLineItems.CustomerDiscount, 0) END * ISNULL(tblSalesLineItems.qty, 0)) + ISNULL(tblSalesLineItems.product_mkt_Discount, 0) - ISNULL(tblSalesLineItems.product_adj_Discount, 0)) + (ISNULL(tblsaleslineItems.vatchargedperunit, 0) * (tblSalesLineItems.qty / CASE ISNULL(tblSalesLineItems.pro_weight, 0) WHEN 0 THEN 1 ELSE tblSalesLineItems.pro_weight END)) ELSE (tblSalesLineItems.qty * tblSalesLineItems.Unit_price) - ((ISNULL(tblSalesLineItems.product_discount_amount, 0) * ISNULL(tblSalesLineItems.qty, 0)) + (CASE WHEN (ISNULL(tblSalesLineItems.CustomerDiscount, 0) = 0) THEN ISNULL(tblSalesLineItems.mem_discount_amount, 0) ELSE ISNULL(tblSalesLineItems.CustomerDiscount, 0) END * ISNULL(tblSalesLineItems.qty, 0)) + ISNULL(tblSalesLineItems.product_mkt_Discount, 0) - ISNULL(tblSalesLineItems.product_adj_Discount, 0)) END AS [Gross Sale], ISNULL(tblsaleslineItems.vatchargedperunit, 0) * (tblSalesLineItems.qty / CASE ISNULL(tblSalesLineItems.pro_weight, 0) WHEN 0 THEN 1 ELSE tblSalesLineItems.pro_weight END) AS Tax, (CASE WHEN (ISNULL(tblsales.OfflineTillSaleID, 0) = 0) THEN 'False' ELSE 'True' END) AS [Offline Sale], (CASE WHEN (ISNULL(tblSalesLineItems.product_discount_amount, 0) = 0) THEN 'Non Discounted' ELSE 'Discounted' END) AS [Is Discounted], ISNULL(tblSales.ShowTagPrice, 0) AS ShowTagPrice, 0 AS [Secondary Cost], tblSales.Additional_Comments, ISNULL(TblDefReturnReasons.ReasonDescription, '') AS [Return Reason], ISNULL(tblDefDiscounts.DisCount_Name, '') AS [DiscountName], ISNULL(tblSales.SaleReturningNo, '') AS [ReturnNo] FROM tblDefProducts INNER JOIN tblDefLineItems ON tblDefProducts.line_item_id = tblDefLineItems.line_item_id INNER JOIN tblSales INNER JOIN tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id LEFT OUTER JOIN tblDefDiscounts ON tblSalesLineItems.discount_ID = tblDefDiscounts.discount_ID INNER JOIN tblDefShops ON tblSales.shop_id = tblDefShops.shop_id INNER JOIN tblProductItem ON tblSalesLineItems.Product_Item_ID = tblProductItem.Product_Item_ID ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id INNER JOIN tblDefCombinitions ON tblProductItem.combinition_id = tblDefCombinitions.combinition_id LEFT OUTER JOIN TblDefReturnReasons ON tblSalesLineItems.ReasonID = TblDefReturnReasons.ReasonID LEFT OUTER JOIN tblmemberinfo ON tblsales.member_id = tblmemberinfo.member_id AND tblsales.membershopid = tblmemberinfo.shop_id WHERE 1 = 1 AND tblDefProductPrice.End_date IS NULL AND tblDefProductPrice.end_date IS NULL and tblsales.tourid=" + Conversions.ToString(tourID) + " and tblsales.shop_id=" + Conversions.ToString(ShopID) + " ORDER BY tbldefshops.shop_name, tblsales.sale_Date, tblsales.sale_id OPTION (FORCE ORDER)";
			return new DAL.DALReports().GetDataTable(strSql);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void btnClaimComp_Click(object sender, EventArgs e)
	{
		Button button = (Button)sender;
		try
		{
			TourDAL tourDAL = new TourDAL();
			if (Operators.CompareString(button.Name, btnClaimComp.Name, TextCompare: false) == 0)
			{
				tourDAL.ClaimCompCom(ShopId, Conversions.ToInteger(TourId), txtNetSales.Text.ToString().Replace(",", ""), txtCompanyCom.Text.Replace(",", ""), txtTaxTotal.Text.ToString().Replace(",", ""), Compname, accountId, ModUtlVariables.gObjUserInfo);
				btnClaimComp.Enabled = false;
				chkCompComission.Checked = true;
			}
			else if (Operators.CompareString(button.Name, btnClaimDriverCom.Name, TextCompare: false) == 0)
			{
				tourDAL.ClaimDriverCom(ShopId, Conversions.ToInteger(TourId), txtNetSales.Text.ToString().Replace(",", ""), txtDriverCom.Text.Replace(",", ""), txtTaxTotal.Text.ToString().Replace(",", ""), DriverName, accountId, ModUtlVariables.gObjUserInfo);
				btnClaimDriverCom.Enabled = false;
				chkDriverCom.Checked = true;
				if (chkPrintDriver.Checked)
				{
					FunAddA4ReportPramaters("Tour Driver Voucher from ");
				}
				else
				{
					ModUtlGlobalFunctions.ShowInformationMessage("Claimed Successfully");
				}
			}
			else if (Operators.CompareString(button.Name, btnClaimGuide.Name, TextCompare: false) == 0)
			{
				tourDAL.ClaimGuideCom(ShopId, Conversions.ToInteger(TourId), txtNetSales.Text.ToString().Replace(",", ""), txtGuideCom.Text.Replace(",", ""), txtTaxTotal.Text.ToString().Replace(",", ""), guideName, accountId, ModUtlVariables.gObjUserInfo);
				btnClaimGuide.Enabled = false;
				chkguideCom.Checked = true;
				if (chkPrintGuide.Checked)
				{
					FunAddA4ReportPramaters("Tour Guide Voucher from ");
				}
				else
				{
					ModUtlGlobalFunctions.ShowInformationMessage("Claimed Successfully");
				}
			}
			else if (Operators.CompareString(button.Name, btnClaimTransportCom.Name, TextCompare: false) == 0)
			{
				tourDAL.ClaimTransportCom(ShopId, Conversions.ToInteger(TourId), txtNetSales.Text.ToString().Replace(",", ""), txtTransportCom.Text.Replace(",", ""), txtTaxTotal.Text.ToString().Replace(",", ""), accountId, ModUtlVariables.gObjUserInfo);
				btnClaimTransportCom.Enabled = false;
				chkTransportCom.Checked = true;
				if (chkPrintTransport.Checked)
				{
					FunAddA4ReportPramaters("Tour Transport Voucher from ");
				}
				else
				{
					ModUtlGlobalFunctions.ShowInformationMessage("Claimed Successfully");
				}
			}
			else
			{
				tourDAL.ClaimLeaderCom(ShopId, Conversions.ToInteger(TourId), txtNetSales.Text.ToString().Replace(",", ""), txtLeaderCom.Text.Replace(",", ""), txtTaxTotal.Text.ToString().Replace(",", ""), leadername, accountId, ModUtlVariables.gObjUserInfo);
				btnClaimLeaderCom.Enabled = false;
				chkLeaderCom.Checked = true;
				if (chkPrintLeader.Checked)
				{
					FunAddA4ReportPramaters("Tour Leader Voucher from ");
				}
				else
				{
					ModUtlGlobalFunctions.ShowInformationMessage("Claimed Successfully");
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmSetCommisions_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.KeyCode == Keys.Escape)
			{
				Close();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public void FunAddA4ReportPramaters(string TransactionType)
	{
		try
		{
			Hashtable hashtable = new Hashtable();
			hashtable.Add("ReportPath", "\\Retail Tourism Receipt\\rptA4TourismReceipt.rpt");
			hashtable.Add("CompanyName", global::Utility.Utility.GetSystemConfigurationValue("Invoice_Company_Name"));
			hashtable.Add("ComClaimBy", ModUtlVariables.gObjUserInfo.UserName);
			hashtable.Add("blnEnablePointInValue", global::Utility.Utility.gintAmountRound);
			int num = default(int);
			if (!TransactionType.Contains("Company"))
			{
				string strSql = "SELECT account_record_id FROM tblAccountTransactions where shop_id=" + Conversions.ToString(ShopId) + " and account_id=" + Conversions.ToString(accountId) + " and Transaction_Entity='Retail Tourism Claim' and Entity_id=" + TourId;
				DataTable dataTable = new DAL.DALReports().GetDataTable(strSql);
				if (dataTable.Rows.Count > 0)
				{
					foreach (DataRow row in dataTable.Rows)
					{
						num = Conversions.ToInteger(row["account_record_id"]);
					}
				}
			}
			else
			{
				num = 0;
			}
			hashtable.Add("TransactionNumber", num);
			ReportViewerFor2005 reportViewerFor = new ReportViewerFor2005();
			reportViewerFor.Print = false;
			reportViewerFor.paramlist = hashtable;
			reportViewerFor.InvoiceType = "RetailTourismReceipt";
			reportViewerFor.RetailTransactionFor = TransactionType;
			reportViewerFor.TourId = Conversions.ToInteger(TourId);
			reportViewerFor.tourShopid = ShopId;
			reportViewerFor.ComClaimByName = ModUtlVariables.gObjUserInfo.UserName;
			reportViewerFor.ShowDialog();
			reportViewerFor.HideDetail = false;
			reportViewerFor.Dispose();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}
}
