using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using AxWMPLib;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmDuplicateDisplay : Form
{
	private enum EnumGridSaleItems
	{
		ProductName,
		UnitRate,
		Qty,
		UnitDiscount,
		TotalDiscount,
		Total
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("AxWindowsMediaPlayer1")]
	private AxWindowsMediaPlayer _AxWindowsMediaPlayer1;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("Label17")]
	private Label _Label17;

	[AccessedThroughProperty("txtDate")]
	private Label _txtDate;

	[AccessedThroughProperty("txtCustomerName")]
	private Label _txtCustomerName;

	[AccessedThroughProperty("Label14")]
	private Label _Label14;

	[AccessedThroughProperty("Label13")]
	private Label _Label13;

	[AccessedThroughProperty("Label12")]
	private Label _Label12;

	[AccessedThroughProperty("Label11")]
	private Label _Label11;

	[AccessedThroughProperty("Label10")]
	private Label _Label10;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("txtGrossTotal")]
	private Label _txtGrossTotal;

	[AccessedThroughProperty("txtVat")]
	private Label _txtVat;

	[AccessedThroughProperty("txtCash")]
	private Label _txtCash;

	[AccessedThroughProperty("txtCustomerDiscount")]
	private Label _txtCustomerDiscount;

	[AccessedThroughProperty("txtAdjustment")]
	private Label _txtAdjustment;

	[AccessedThroughProperty("txtNetTotal")]
	private Label _txtNetTotal;

	[AccessedThroughProperty("txtBalance")]
	private Label _txtBalance;

	[AccessedThroughProperty("txtInvoiceDiscount")]
	private Label _txtInvoiceDiscount;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("sumQuantity")]
	private Label _sumQuantity;

	[AccessedThroughProperty("sumTotal")]
	private Label _sumTotal;

	[AccessedThroughProperty("Label15")]
	private Label _Label15;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("Column6")]
	private DataGridViewTextBoxColumn _Column6;

	[AccessedThroughProperty("Column1")]
	private DataGridViewTextBoxColumn _Column1;

	[AccessedThroughProperty("Column2")]
	private DataGridViewTextBoxColumn _Column2;

	[AccessedThroughProperty("Column3")]
	private DataGridViewTextBoxColumn _Column3;

	[AccessedThroughProperty("Column4")]
	private DataGridViewTextBoxColumn _Column4;

	[AccessedThroughProperty("Column5")]
	private DataGridViewTextBoxColumn _Column5;

	[AccessedThroughProperty("PictureBox1")]
	private PictureBox _PictureBox1;

	[AccessedThroughProperty("txtServiceCharges")]
	private Label _txtServiceCharges;

	[AccessedThroughProperty("Label16")]
	private Label _Label16;

	[AccessedThroughProperty("lblToal")]
	private Label _lblToal;

	public static int QtyConfig = 0;

	public static int ValueConfig = 0;

	public static int PosNo = 0;

	public static bool ConfigValue = false;

	public static string poscode = string.Empty;

	internal virtual GroupBox GroupBox2
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox2 = value;
		}
	}

	internal virtual AxWindowsMediaPlayer AxWindowsMediaPlayer1
	{
		[DebuggerNonUserCode]
		get
		{
			return _AxWindowsMediaPlayer1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_AxWindowsMediaPlayer1 = value;
		}
	}

	internal virtual GroupBox GroupBox1
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox1 = value;
		}
	}

	internal virtual Label Label17
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label17;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label17 = value;
		}
	}

	internal virtual Label txtDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtDate = value;
		}
	}

	internal virtual Label txtCustomerName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCustomerName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCustomerName = value;
		}
	}

	internal virtual Label Label14
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label14;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label14 = value;
		}
	}

	internal virtual Label Label13
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label13;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label13 = value;
		}
	}

	internal virtual Label Label12
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label12 = value;
		}
	}

	internal virtual Label Label11
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label11 = value;
		}
	}

	internal virtual Label Label10
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label10 = value;
		}
	}

	internal virtual DataGridView DataGridView1
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridView1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridView1 = value;
		}
	}

	internal virtual Label Label9
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label9 = value;
		}
	}

	internal virtual Label Label7
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label7 = value;
		}
	}

	internal virtual Label Label8
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label8 = value;
		}
	}

	internal virtual Label Label6
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label6 = value;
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

	internal virtual Label Label5
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label5 = value;
		}
	}

	internal virtual Label Label4
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label4 = value;
		}
	}

	internal virtual Label txtGrossTotal
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtGrossTotal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtGrossTotal = value;
		}
	}

	internal virtual Label txtVat
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtVat;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtVat = value;
		}
	}

	internal virtual Label txtCash
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCash;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCash = value;
		}
	}

	internal virtual Label txtCustomerDiscount
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCustomerDiscount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCustomerDiscount = value;
		}
	}

	internal virtual Label txtAdjustment
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAdjustment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtAdjustment = value;
		}
	}

	internal virtual Label txtNetTotal
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtNetTotal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtNetTotal = value;
		}
	}

	internal virtual Label txtBalance
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtBalance;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtBalance = value;
		}
	}

	internal virtual Label txtInvoiceDiscount
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtInvoiceDiscount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtInvoiceDiscount = value;
		}
	}

	internal virtual GroupBox GroupBox3
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox3 = value;
		}
	}

	internal virtual Label sumQuantity
	{
		[DebuggerNonUserCode]
		get
		{
			return _sumQuantity;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_sumQuantity = value;
		}
	}

	internal virtual Label sumTotal
	{
		[DebuggerNonUserCode]
		get
		{
			return _sumTotal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_sumTotal = value;
		}
	}

	internal virtual Label Label15
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label15;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label15 = value;
		}
	}

	internal virtual Panel Panel1
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel1 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn Column6
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column6 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn Column1
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column1 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn Column2
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column2 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn Column3
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column3 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn Column4
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column4 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn Column5
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column5 = value;
		}
	}

	internal virtual PictureBox PictureBox1
	{
		[DebuggerNonUserCode]
		get
		{
			return _PictureBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PictureBox1 = value;
		}
	}

	internal virtual Label txtServiceCharges
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtServiceCharges;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtServiceCharges = value;
		}
	}

	internal virtual Label Label16
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label16;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label16 = value;
		}
	}

	internal virtual Label lblToal
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblToal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblToal = value;
		}
	}

	[DebuggerNonUserCode]
	public frmDuplicateDisplay()
	{
		base.Load += frmDuplicateDisplay_Load;
		__ENCAddToList(this);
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
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmDuplicateDisplay));
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.PictureBox1 = new System.Windows.Forms.PictureBox();
		this.AxWindowsMediaPlayer1 = new AxWindowsMediaPlayer();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.txtServiceCharges = new System.Windows.Forms.Label();
		this.Label16 = new System.Windows.Forms.Label();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.sumQuantity = new System.Windows.Forms.Label();
		this.sumTotal = new System.Windows.Forms.Label();
		this.txtVat = new System.Windows.Forms.Label();
		this.txtCash = new System.Windows.Forms.Label();
		this.txtCustomerDiscount = new System.Windows.Forms.Label();
		this.txtAdjustment = new System.Windows.Forms.Label();
		this.txtNetTotal = new System.Windows.Forms.Label();
		this.txtBalance = new System.Windows.Forms.Label();
		this.txtInvoiceDiscount = new System.Windows.Forms.Label();
		this.txtGrossTotal = new System.Windows.Forms.Label();
		this.Label17 = new System.Windows.Forms.Label();
		this.txtDate = new System.Windows.Forms.Label();
		this.txtCustomerName = new System.Windows.Forms.Label();
		this.Label14 = new System.Windows.Forms.Label();
		this.Label13 = new System.Windows.Forms.Label();
		this.Label12 = new System.Windows.Forms.Label();
		this.Label11 = new System.Windows.Forms.Label();
		this.Label10 = new System.Windows.Forms.Label();
		this.DataGridView1 = new System.Windows.Forms.DataGridView();
		this.Column6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Label9 = new System.Windows.Forms.Label();
		this.Label7 = new System.Windows.Forms.Label();
		this.Label8 = new System.Windows.Forms.Label();
		this.Label6 = new System.Windows.Forms.Label();
		this.Label3 = new System.Windows.Forms.Label();
		this.Label1 = new System.Windows.Forms.Label();
		this.Label2 = new System.Windows.Forms.Label();
		this.Label5 = new System.Windows.Forms.Label();
		this.Label4 = new System.Windows.Forms.Label();
		this.Label15 = new System.Windows.Forms.Label();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.lblToal = new System.Windows.Forms.Label();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.PictureBox1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.AxWindowsMediaPlayer1).BeginInit();
		this.GroupBox1.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).BeginInit();
		this.SuspendLayout();
		this.GroupBox2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox2.AutoSize = true;
		this.GroupBox2.BackColor = System.Drawing.SystemColors.Window;
		this.GroupBox2.Controls.Add(this.PictureBox1);
		this.GroupBox2.Controls.Add((System.Windows.Forms.Control)(object)this.AxWindowsMediaPlayer1);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		System.Drawing.Point location = new System.Drawing.Point(608, 2);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		System.Drawing.Size size = new System.Drawing.Size(761, 718);
		groupBox2.Size = size;
		this.GroupBox2.TabIndex = 65;
		this.GroupBox2.TabStop = false;
		this.PictureBox1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		System.Windows.Forms.PictureBox pictureBox = this.PictureBox1;
		location = new System.Drawing.Point(3, 15);
		pictureBox.Location = location;
		this.PictureBox1.Name = "PictureBox1";
		System.Windows.Forms.PictureBox pictureBox2 = this.PictureBox1;
		size = new System.Drawing.Size(752, 689);
		pictureBox2.Size = size;
		this.PictureBox1.TabIndex = 2;
		this.PictureBox1.TabStop = false;
		this.PictureBox1.Visible = false;
		((System.Windows.Forms.AxHost)(object)this.AxWindowsMediaPlayer1).Enabled = true;
		AxWindowsMediaPlayer axWindowsMediaPlayer = this.AxWindowsMediaPlayer1;
		location = new System.Drawing.Point(114, 23);
		((System.Windows.Forms.Control)(object)axWindowsMediaPlayer).Location = location;
		((System.Windows.Forms.Control)(object)this.AxWindowsMediaPlayer1).Name = "AxWindowsMediaPlayer1";
		((System.Windows.Forms.AxHost)(object)this.AxWindowsMediaPlayer1).OcxState = (System.Windows.Forms.AxHost.State)resources.GetObject("AxWindowsMediaPlayer1.OcxState");
		AxWindowsMediaPlayer axWindowsMediaPlayer2 = this.AxWindowsMediaPlayer1;
		size = new System.Drawing.Size(547, 482);
		((System.Windows.Forms.Control)(object)axWindowsMediaPlayer2).Size = size;
		((System.Windows.Forms.Control)(object)this.AxWindowsMediaPlayer1).TabIndex = 0;
		this.GroupBox1.BackColor = System.Drawing.SystemColors.Window;
		this.GroupBox1.Controls.Add(this.txtServiceCharges);
		this.GroupBox1.Controls.Add(this.Label16);
		this.GroupBox1.Controls.Add(this.GroupBox3);
		this.GroupBox1.Controls.Add(this.txtVat);
		this.GroupBox1.Controls.Add(this.txtCash);
		this.GroupBox1.Controls.Add(this.txtCustomerDiscount);
		this.GroupBox1.Controls.Add(this.txtAdjustment);
		this.GroupBox1.Controls.Add(this.txtNetTotal);
		this.GroupBox1.Controls.Add(this.txtBalance);
		this.GroupBox1.Controls.Add(this.txtInvoiceDiscount);
		this.GroupBox1.Controls.Add(this.txtGrossTotal);
		this.GroupBox1.Controls.Add(this.Label17);
		this.GroupBox1.Controls.Add(this.txtDate);
		this.GroupBox1.Controls.Add(this.txtCustomerName);
		this.GroupBox1.Controls.Add(this.Label14);
		this.GroupBox1.Controls.Add(this.Label13);
		this.GroupBox1.Controls.Add(this.Label12);
		this.GroupBox1.Controls.Add(this.Label11);
		this.GroupBox1.Controls.Add(this.Label10);
		this.GroupBox1.Controls.Add(this.DataGridView1);
		this.GroupBox1.Controls.Add(this.Label9);
		this.GroupBox1.Controls.Add(this.Label7);
		this.GroupBox1.Controls.Add(this.Label8);
		this.GroupBox1.Controls.Add(this.Label6);
		this.GroupBox1.Controls.Add(this.Label3);
		this.GroupBox1.Controls.Add(this.Label1);
		this.GroupBox1.Controls.Add(this.Label2);
		this.GroupBox1.Controls.Add(this.Label5);
		this.GroupBox1.Controls.Add(this.Label4);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox1;
		location = new System.Drawing.Point(12, 2);
		groupBox3.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox1;
		size = new System.Drawing.Size(694, 700);
		groupBox4.Size = size;
		this.GroupBox1.TabIndex = 66;
		this.GroupBox1.TabStop = false;
		this.txtServiceCharges.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.txtServiceCharges.AutoSize = true;
		System.Windows.Forms.Label label = this.txtServiceCharges;
		location = new System.Drawing.Point(602, 611);
		label.Location = location;
		this.txtServiceCharges.Name = "txtServiceCharges";
		System.Windows.Forms.Label label2 = this.txtServiceCharges;
		size = new System.Drawing.Size(13, 13);
		label2.Size = size;
		this.txtServiceCharges.TabIndex = 83;
		this.txtServiceCharges.Text = "0";
		this.Label16.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.Label16.AutoSize = true;
		this.Label16.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label3 = this.Label16;
		location = new System.Drawing.Point(369, 611);
		label3.Location = location;
		this.Label16.Name = "Label16";
		System.Windows.Forms.Label label4 = this.Label16;
		size = new System.Drawing.Size(104, 15);
		label4.Size = size;
		this.Label16.TabIndex = 82;
		this.Label16.Text = "Service Charge";
		this.GroupBox3.Controls.Add(this.sumQuantity);
		this.GroupBox3.Controls.Add(this.lblToal);
		this.GroupBox3.Controls.Add(this.sumTotal);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox3;
		location = new System.Drawing.Point(3, 508);
		groupBox5.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox3;
		size = new System.Drawing.Size(689, 44);
		groupBox6.Size = size;
		this.GroupBox3.TabIndex = 81;
		this.GroupBox3.TabStop = false;
		this.sumQuantity.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.sumQuantity.AutoSize = true;
		System.Windows.Forms.Label label5 = this.sumQuantity;
		location = new System.Drawing.Point(366, 16);
		label5.Location = location;
		this.sumQuantity.Name = "sumQuantity";
		System.Windows.Forms.Label label6 = this.sumQuantity;
		size = new System.Drawing.Size(13, 13);
		label6.Size = size;
		this.sumQuantity.TabIndex = 2;
		this.sumQuantity.Text = "0";
		this.sumTotal.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.sumTotal.AutoSize = true;
		System.Windows.Forms.Label label7 = this.sumTotal;
		location = new System.Drawing.Point(627, 16);
		label7.Location = location;
		this.sumTotal.Name = "sumTotal";
		System.Windows.Forms.Label label8 = this.sumTotal;
		size = new System.Drawing.Size(13, 13);
		label8.Size = size;
		this.sumTotal.TabIndex = 0;
		this.sumTotal.Text = "0";
		this.txtVat.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.txtVat.AutoSize = true;
		System.Windows.Forms.Label label9 = this.txtVat;
		location = new System.Drawing.Point(231, 611);
		label9.Location = location;
		this.txtVat.Name = "txtVat";
		System.Windows.Forms.Label label10 = this.txtVat;
		size = new System.Drawing.Size(13, 13);
		label10.Size = size;
		this.txtVat.TabIndex = 80;
		this.txtVat.Text = "0";
		this.txtCash.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.txtCash.AutoSize = true;
		System.Windows.Forms.Label label11 = this.txtCash;
		location = new System.Drawing.Point(231, 685);
		label11.Location = location;
		this.txtCash.Name = "txtCash";
		System.Windows.Forms.Label label12 = this.txtCash;
		size = new System.Drawing.Size(13, 13);
		label12.Size = size;
		this.txtCash.TabIndex = 79;
		this.txtCash.Text = "0";
		this.txtCustomerDiscount.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.txtCustomerDiscount.AutoSize = true;
		System.Windows.Forms.Label label13 = this.txtCustomerDiscount;
		location = new System.Drawing.Point(602, 557);
		label13.Location = location;
		this.txtCustomerDiscount.Name = "txtCustomerDiscount";
		System.Windows.Forms.Label label14 = this.txtCustomerDiscount;
		size = new System.Drawing.Size(13, 13);
		label14.Size = size;
		this.txtCustomerDiscount.TabIndex = 78;
		this.txtCustomerDiscount.Text = "0";
		this.txtAdjustment.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.txtAdjustment.AutoSize = true;
		System.Windows.Forms.Label label15 = this.txtAdjustment;
		location = new System.Drawing.Point(602, 582);
		label15.Location = location;
		this.txtAdjustment.Name = "txtAdjustment";
		System.Windows.Forms.Label label16 = this.txtAdjustment;
		size = new System.Drawing.Size(13, 13);
		label16.Size = size;
		this.txtAdjustment.TabIndex = 77;
		this.txtAdjustment.Text = "0";
		this.txtNetTotal.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.txtNetTotal.AutoSize = true;
		System.Windows.Forms.Label label17 = this.txtNetTotal;
		location = new System.Drawing.Point(606, 648);
		label17.Location = location;
		this.txtNetTotal.Name = "txtNetTotal";
		System.Windows.Forms.Label label18 = this.txtNetTotal;
		size = new System.Drawing.Size(13, 13);
		label18.Size = size;
		this.txtNetTotal.TabIndex = 76;
		this.txtNetTotal.Text = "0";
		this.txtBalance.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.txtBalance.AutoSize = true;
		System.Windows.Forms.Label label19 = this.txtBalance;
		location = new System.Drawing.Point(606, 685);
		label19.Location = location;
		this.txtBalance.Name = "txtBalance";
		System.Windows.Forms.Label label20 = this.txtBalance;
		size = new System.Drawing.Size(13, 13);
		label20.Size = size;
		this.txtBalance.TabIndex = 75;
		this.txtBalance.Text = "0";
		this.txtInvoiceDiscount.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.txtInvoiceDiscount.AutoSize = true;
		System.Windows.Forms.Label label21 = this.txtInvoiceDiscount;
		location = new System.Drawing.Point(231, 582);
		label21.Location = location;
		this.txtInvoiceDiscount.Name = "txtInvoiceDiscount";
		System.Windows.Forms.Label label22 = this.txtInvoiceDiscount;
		size = new System.Drawing.Size(13, 13);
		label22.Size = size;
		this.txtInvoiceDiscount.TabIndex = 73;
		this.txtInvoiceDiscount.Text = "0";
		this.txtGrossTotal.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.txtGrossTotal.AutoSize = true;
		System.Windows.Forms.Label label23 = this.txtGrossTotal;
		location = new System.Drawing.Point(231, 557);
		label23.Location = location;
		this.txtGrossTotal.Name = "txtGrossTotal";
		System.Windows.Forms.Label label24 = this.txtGrossTotal;
		size = new System.Drawing.Size(13, 13);
		label24.Size = size;
		this.txtGrossTotal.TabIndex = 72;
		this.txtGrossTotal.Text = "0";
		this.Label17.AutoSize = true;
		System.Windows.Forms.Label label25 = this.Label17;
		location = new System.Drawing.Point(558, 127);
		label25.Location = location;
		this.Label17.Name = "Label17";
		System.Windows.Forms.Label label26 = this.Label17;
		size = new System.Drawing.Size(28, 13);
		label26.Size = size;
		this.Label17.TabIndex = 71;
		this.Label17.Text = "ABC";
		this.txtDate.AutoSize = true;
		System.Windows.Forms.Label label27 = this.txtDate;
		location = new System.Drawing.Point(62, 127);
		label27.Location = location;
		this.txtDate.Name = "txtDate";
		System.Windows.Forms.Label label28 = this.txtDate;
		size = new System.Drawing.Size(59, 13);
		label28.Size = size;
		this.txtDate.TabIndex = 70;
		this.txtDate.Text = "4/18/2024";
		this.txtCustomerName.AutoSize = true;
		System.Windows.Forms.Label label29 = this.txtCustomerName;
		location = new System.Drawing.Point(581, 87);
		label29.Location = location;
		this.txtCustomerName.Name = "txtCustomerName";
		System.Windows.Forms.Label label30 = this.txtCustomerName;
		size = new System.Drawing.Size(28, 13);
		label30.Size = size;
		this.txtCustomerName.TabIndex = 69;
		this.txtCustomerName.Text = "ABC";
		this.Label14.AutoSize = true;
		System.Windows.Forms.Label label31 = this.Label14;
		location = new System.Drawing.Point(79, 87);
		label31.Location = location;
		this.Label14.Name = "Label14";
		System.Windows.Forms.Label label32 = this.Label14;
		size = new System.Drawing.Size(25, 13);
		label32.Size = size;
		this.Label14.TabIndex = 68;
		this.Label14.Text = "000";
		this.Label13.AutoSize = true;
		System.Windows.Forms.Label label33 = this.Label13;
		location = new System.Drawing.Point(457, 127);
		label33.Location = location;
		this.Label13.Name = "Label13";
		System.Windows.Forms.Label label34 = this.Label13;
		size = new System.Drawing.Size(74, 13);
		label34.Size = size;
		this.Label13.TabIndex = 67;
		this.Label13.Text = "Salesperson : ";
		this.Label12.AutoSize = true;
		System.Windows.Forms.Label label35 = this.Label12;
		location = new System.Drawing.Point(457, 87);
		label35.Location = location;
		this.Label12.Name = "Label12";
		System.Windows.Forms.Label label36 = this.Label12;
		size = new System.Drawing.Size(57, 13);
		label36.Size = size;
		this.Label12.TabIndex = 66;
		this.Label12.Text = "Customer :";
		this.Label11.AutoSize = true;
		System.Windows.Forms.Label label37 = this.Label11;
		location = new System.Drawing.Point(6, 127);
		label37.Location = location;
		this.Label11.Name = "Label11";
		System.Windows.Forms.Label label38 = this.Label11;
		size = new System.Drawing.Size(36, 13);
		label38.Size = size;
		this.Label11.TabIndex = 65;
		this.Label11.Text = "Date :";
		this.Label10.AutoSize = true;
		System.Windows.Forms.Label label39 = this.Label10;
		location = new System.Drawing.Point(6, 87);
		label39.Location = location;
		this.Label10.Name = "Label10";
		System.Windows.Forms.Label label40 = this.Label10;
		size = new System.Drawing.Size(54, 13);
		label40.Size = size;
		this.Label10.TabIndex = 64;
		this.Label10.Text = "POS NO :";
		this.DataGridView1.AllowUserToAddRows = false;
		this.DataGridView1.AllowUserToDeleteRows = false;
		this.DataGridView1.BackgroundColor = System.Drawing.SystemColors.Window;
		this.DataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.None;
		this.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this.DataGridView1.Columns.AddRange(this.Column6, this.Column1, this.Column2, this.Column3, this.Column4, this.Column5);
		System.Windows.Forms.DataGridView dataGridView = this.DataGridView1;
		location = new System.Drawing.Point(6, 201);
		dataGridView.Location = location;
		this.DataGridView1.Name = "DataGridView1";
		this.DataGridView1.ReadOnly = true;
		System.Windows.Forms.DataGridView dataGridView2 = this.DataGridView1;
		size = new System.Drawing.Size(682, 305);
		dataGridView2.Size = size;
		this.DataGridView1.TabIndex = 62;
		this.Column6.HeaderText = "SR.";
		this.Column6.Name = "Column6";
		this.Column6.ReadOnly = true;
		this.Column1.HeaderText = "Product Name";
		this.Column1.Name = "Column1";
		this.Column1.ReadOnly = true;
		this.Column1.Width = 160;
		this.Column2.HeaderText = "Rate";
		this.Column2.Name = "Column2";
		this.Column2.ReadOnly = true;
		this.Column2.Width = 130;
		this.Column3.HeaderText = "Qty";
		this.Column3.Name = "Column3";
		this.Column3.ReadOnly = true;
		this.Column3.Width = 130;
		this.Column4.HeaderText = "Disc";
		this.Column4.Name = "Column4";
		this.Column4.ReadOnly = true;
		this.Column4.Width = 130;
		this.Column5.HeaderText = "Total";
		this.Column5.Name = "Column5";
		this.Column5.ReadOnly = true;
		this.Column5.Width = 135;
		this.Label9.AutoSize = true;
		System.Windows.Forms.Label label41 = this.Label9;
		location = new System.Drawing.Point(265, 29);
		label41.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label42 = this.Label9;
		size = new System.Drawing.Size(71, 13);
		label42.Size = size;
		this.Label9.TabIndex = 63;
		this.Label9.Text = "Sales Invoice";
		this.Label7.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.Label7.AutoSize = true;
		this.Label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label43 = this.Label7;
		location = new System.Drawing.Point(369, 685);
		label43.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label44 = this.Label7;
		size = new System.Drawing.Size(86, 15);
		label44.Size = size;
		this.Label7.TabIndex = 44;
		this.Label7.Text = "Change Due";
		this.Label8.AutoSize = true;
		this.Label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label45 = this.Label8;
		location = new System.Drawing.Point(17, 611);
		label45.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label46 = this.Label8;
		size = new System.Drawing.Size(30, 15);
		label46.Size = size;
		this.Label8.TabIndex = 46;
		this.Label8.Text = "Tax";
		this.Label8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.Label6.AutoSize = true;
		this.Label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label47 = this.Label6;
		location = new System.Drawing.Point(17, 685);
		label47.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label48 = this.Label6;
		size = new System.Drawing.Size(88, 15);
		label48.Size = size;
		this.Label6.TabIndex = 42;
		this.Label6.Text = "Amount Paid";
		this.Label3.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.Label3.AutoSize = true;
		this.Label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label49 = this.Label3;
		location = new System.Drawing.Point(369, 645);
		label49.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label50 = this.Label3;
		size = new System.Drawing.Size(39, 15);
		label50.Size = size;
		this.Label3.TabIndex = 38;
		this.Label3.Text = "Total";
		this.Label1.AutoSize = true;
		this.Label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label51 = this.Label1;
		location = new System.Drawing.Point(17, 555);
		label51.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label52 = this.Label1;
		size = new System.Drawing.Size(68, 15);
		label52.Size = size;
		this.Label1.TabIndex = 32;
		this.Label1.Text = "Sub Total";
		this.Label2.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.Label2.AutoSize = true;
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label53 = this.Label2;
		location = new System.Drawing.Point(369, 557);
		label53.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label54 = this.Label2;
		size = new System.Drawing.Size(100, 15);
		label54.Size = size;
		this.Label2.TabIndex = 34;
		this.Label2.Text = "Customer Disc";
		this.Label5.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.Label5.AutoSize = true;
		this.Label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label55 = this.Label5;
		location = new System.Drawing.Point(369, 582);
		label55.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label56 = this.Label5;
		size = new System.Drawing.Size(78, 15);
		label56.Size = size;
		this.Label5.TabIndex = 40;
		this.Label5.Text = "Adjustment";
		this.Label4.AutoSize = true;
		this.Label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label57 = this.Label4;
		location = new System.Drawing.Point(17, 582);
		label57.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label58 = this.Label4;
		size = new System.Drawing.Size(88, 15);
		label58.Size = size;
		this.Label4.TabIndex = 36;
		this.Label4.Text = "Receipt Disc";
		this.Label15.AutoSize = true;
		System.Windows.Forms.Label label59 = this.Label15;
		location = new System.Drawing.Point(721, 68);
		label59.Location = location;
		this.Label15.Name = "Label15";
		System.Windows.Forms.Label label60 = this.Label15;
		size = new System.Drawing.Size(0, 13);
		label60.Size = size;
		this.Label15.TabIndex = 68;
		this.Panel1.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.Panel1.BackColor = System.Drawing.SystemColors.ButtonShadow;
		System.Windows.Forms.Panel panel = this.Panel1;
		location = new System.Drawing.Point(632, 21);
		panel.Location = location;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel2 = this.Panel1;
		size = new System.Drawing.Size(39, 121);
		panel2.Size = size;
		this.Panel1.TabIndex = 2;
		this.lblToal.AutoSize = true;
		System.Windows.Forms.Label label61 = this.lblToal;
		location = new System.Drawing.Point(6, 16);
		label61.Location = location;
		this.lblToal.Name = "lblToal";
		System.Windows.Forms.Label label62 = this.lblToal;
		size = new System.Drawing.Size(31, 13);
		label62.Size = size;
		this.lblToal.TabIndex = 1;
		this.lblToal.Text = "Total";
		this.lblToal.Visible = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1370, 692);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.Label15);
		this.Controls.Add(this.GroupBox1);
		this.Controls.Add(this.GroupBox2);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		this.Name = "frmDuplicateDisplay";
		this.Text = "Customer Display";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.PictureBox1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.AxWindowsMediaPlayer1).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DataGridView1).EndInit();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	public void GetCustomerDisplayData(DataTable table, string GrossTotal, string CustomerDiscount, string InvoiceDiscount, string NetGrossTotal, string Adjustment, string Vat, string NetTotal, string Cash, string Balance, string SalesPersonName, string currentDate, string customerName, string ServiceCharg)
	{
		try
		{
			string text = "F" + Conversions.ToString(ValueConfig);
			txtGrossTotal.Text = GrossTotal;
			txtCustomerDiscount.Text = CustomerDiscount;
			txtInvoiceDiscount.Text = InvoiceDiscount;
			txtAdjustment.Text = Adjustment;
			txtVat.Text = Vat;
			txtNetTotal.Text = NetTotal;
			sumTotal.Text = GrossTotal;
			txtCash.Text = Cash;
			txtServiceCharges.Text = ServiceCharg;
			txtBalance.Text = Balance;
			txtDate.Text = currentDate;
			if (Operators.CompareString(customerName, "ABC", TextCompare: false) != 0)
			{
				txtCustomerName.Text = customerName;
				txtCustomerName.Visible = true;
			}
			if (string.IsNullOrEmpty(customerName))
			{
				txtCustomerName.Visible = false;
			}
			Label17.Visible = true;
			Label17.Text = SalesPersonName;
			ApplyGridSettings();
			ExportToDataGridView(table);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	public void ApplyGridSettings()
	{
		checked
		{
			int num = (int)Math.Round((double)(GroupBox1.ClientSize.Width * 98) / 100.0);
			DataGridView1.Width = num;
			int num2 = (int)Math.Round((double)(DataGridView1.Width * 31) / 100.0);
			int num3 = (int)Math.Round((double)(DataGridView1.Width * 15) / 100.0);
			int num4 = (int)Math.Round((double)(DataGridView1.Width * 14) / 100.0);
			int num5 = (int)Math.Round((double)(DataGridView1.Width * 11) / 100.0);
			DataGridView1.Columns["Column1"].DefaultCellStyle.SelectionBackColor = Color.Transparent;
			DataGridView1.Columns["Column1"].DefaultCellStyle.SelectionForeColor = Color.Black;
			DataGridView1.Columns["Column1"].Width = num2;
			DataGridView1.Columns["Column1"].DefaultCellStyle.Font = new Font(DataGridView1.Font.FontFamily, 9f, FontStyle.Regular);
			DataGridView1.Columns["Column2"].DefaultCellStyle.SelectionBackColor = Color.Transparent;
			DataGridView1.Columns["Column2"].DefaultCellStyle.SelectionForeColor = Color.Black;
			DataGridView1.Columns["Column2"].Width = num3;
			DataGridView1.Columns["Column2"].DefaultCellStyle.Font = new Font(DataGridView1.Font.FontFamily, 10f, FontStyle.Regular);
			DataGridView1.Columns["Column3"].DefaultCellStyle.SelectionBackColor = Color.Transparent;
			DataGridView1.Columns["Column3"].DefaultCellStyle.SelectionForeColor = Color.Black;
			DataGridView1.Columns["Column3"].Width = num3;
			DataGridView1.Columns["Column3"].DefaultCellStyle.Font = new Font(DataGridView1.Font.FontFamily, 10f, FontStyle.Regular);
			DataGridView1.Columns["Column4"].DefaultCellStyle.SelectionBackColor = Color.Transparent;
			DataGridView1.Columns["Column4"].DefaultCellStyle.SelectionForeColor = Color.Black;
			DataGridView1.Columns["Column4"].Width = num3;
			DataGridView1.Columns["Column4"].DefaultCellStyle.Font = new Font(DataGridView1.Font.FontFamily, 10f, FontStyle.Regular);
			DataGridView1.Columns["Column5"].DefaultCellStyle.SelectionBackColor = Color.Transparent;
			DataGridView1.Columns["Column5"].DefaultCellStyle.SelectionForeColor = Color.Black;
			DataGridView1.Columns["Column5"].Width = num4;
			DataGridView1.Columns["Column5"].DefaultCellStyle.Font = new Font(DataGridView1.Font.FontFamily, 10f, FontStyle.Regular);
			DataGridView1.Columns["Column6"].DefaultCellStyle.SelectionBackColor = Color.Transparent;
			DataGridView1.Columns["Column6"].DefaultCellStyle.SelectionForeColor = Color.Black;
			DataGridView1.Columns["Column6"].Width = num5;
			DataGridView1.Columns["Column6"].DefaultCellStyle.Font = new Font(DataGridView1.Font.FontFamily, 9f, FontStyle.Regular);
		}
	}

	private void frmDuplicateDisplay_Load(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				AxWindowsMediaPlayer1.settings.mute = true;
				AxWindowsMediaPlayer1.settings.volume = 0;
				txtCustomerName.Visible = false;
				if (Operators.CompareString(Label17.Text, "ABC", TextCompare: false) == 0)
				{
					Label17.Visible = false;
				}
				int num = Convert.ToInt32(global::Utility.Utility.GetSystemConfigurationValue("InvoiceDisplayPortion"));
				string systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("FetchPromotionURL");
				if (string.IsNullOrEmpty(systemConfigurationValue) || (string.IsNullOrWhiteSpace(systemConfigurationValue) ? true : false))
				{
					GroupBox2.Visible = false;
				}
				string extension = Path.GetExtension(systemConfigurationValue);
				string[] source = new string[9] { ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".tif", ".tiff", ".ico", ".webp" };
				double num2 = num - 5;
				int num3 = (int)Math.Round((double)ClientSize.Width * num2 / 100.0);
				GroupBox1.Width = num3;
				GroupBox1.Height = ClientSize.Height;
				Panel1.BackColor = SystemColors.ButtonShadow;
				int num4 = (int)Math.Round((double)ClientSize.Width * 0.4 / 100.0);
				Panel panel = Panel1;
				Point location = new Point(num3 + 15, 9);
				panel.Location = location;
				Panel1.Width = num4;
				Panel1.Height = GroupBox1.ClientSize.Height;
				object right = 100 - num;
				int num5 = Conversions.ToInteger(Operators.DivideObject(Operators.MultiplyObject(ClientSize.Width, right), 100));
				GroupBox2.Width = num5 - num4;
				GroupBox2.Height = ClientSize.Height;
				int num6 = (((num < 61) & (num > 50)) ? ((int)Math.Round((double)(ClientSize.Width * 62) / 100.0)) : ((!((num < 51) & (num > 40))) ? ((int)Math.Round((double)(ClientSize.Width * 42) / 100.0)) : ((int)Math.Round((double)(ClientSize.Width * 52) / 100.0))));
				int num7 = 0;
				GroupBox groupBox = GroupBox2;
				location = new Point(num6, num7);
				groupBox.Location = location;
				int num8 = (int)Math.Round((double)(GroupBox1.ClientSize.Width * 99) / 100.0);
				GroupBox3.Width = num8;
				if (source.Contains(extension.ToLower()))
				{
					((Control)(object)AxWindowsMediaPlayer1).Visible = false;
					try
					{
						PictureBox1.Image = Image.FromFile(systemConfigurationValue);
						PictureBox1.Visible = true;
					}
					catch (FileNotFoundException ex)
					{
						ProjectData.SetProjectError(ex);
						FileNotFoundException ex2 = ex;
						GroupBox2.Visible = false;
						PictureBox1.Visible = false;
						ProjectData.ClearProjectError();
					}
					catch (Exception ex3)
					{
						ProjectData.SetProjectError(ex3);
						Exception ex4 = ex3;
						GroupBox2.Visible = false;
						PictureBox1.Visible = false;
						ProjectData.ClearProjectError();
					}
					ApplyPictireboxSetting();
				}
				else if (string.IsNullOrWhiteSpace(extension) || (string.IsNullOrEmpty(extension) ? true : false))
				{
					((Control)(object)AxWindowsMediaPlayer1).Visible = false;
				}
				else
				{
					try
					{
						if (File.Exists(systemConfigurationValue))
						{
							AxWindowsMediaPlayer1.URL = systemConfigurationValue;
							GroupBox2.Visible = true;
							((Control)(object)AxWindowsMediaPlayer1).Visible = true;
						}
						else
						{
							GroupBox2.Visible = false;
							((Control)(object)AxWindowsMediaPlayer1).Visible = false;
						}
					}
					catch (FileNotFoundException ex5)
					{
						ProjectData.SetProjectError(ex5);
						FileNotFoundException ex6 = ex5;
						((Control)(object)AxWindowsMediaPlayer1).Visible = false;
						GroupBox2.Visible = false;
						ProjectData.ClearProjectError();
					}
					catch (Exception ex7)
					{
						ProjectData.SetProjectError(ex7);
						Exception ex8 = ex7;
						((Control)(object)AxWindowsMediaPlayer1).Visible = false;
						GroupBox2.Visible = false;
						ProjectData.ClearProjectError();
					}
					ApplyMediaPlayerSetting();
				}
				GroupBox1.FlatStyle = FlatStyle.Flat;
				object right2 = Environment.MachineName.ToString();
				string empty = string.Empty;
				DataTable dataTable = new DataTable();
				DataTable dataTable2 = new DataTable();
				empty = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("Select Top 1 POS_code from tblComputerList  where computer_name like '", right2), "'"));
				SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(empty, SQLHelper.CON_STR);
				sqlDataAdapter.Fill(dataTable2);
				object objectValue = RuntimeHelpers.GetObjectValue(dataTable2.Rows[0][0]);
				poscode = Conversions.ToString(objectValue);
				Label14.Text = poscode;
				DateTime date = DateTime.Now.Date;
				txtDate.Text = Conversions.ToString(date);
				empty = "Select config_value from tblRCMSConfiguration WHERE config_no = 43";
				sqlDataAdapter = new SqlDataAdapter(empty, SQLHelper.CON_STR);
				sqlDataAdapter.Fill(dataTable);
				object objectValue2 = RuntimeHelpers.GetObjectValue(dataTable.Rows[0][0]);
				QtyConfig = Conversions.ToInteger(objectValue2);
				dataTable.Clear();
				empty = "Select config_value from tblRCMSConfiguration WHERE config_no = 89";
				sqlDataAdapter = new SqlDataAdapter(empty, SQLHelper.CON_STR);
				sqlDataAdapter.Fill(dataTable);
				objectValue2 = RuntimeHelpers.GetObjectValue(dataTable.Rows[0][0]);
				ValueConfig = Conversions.ToInteger(objectValue2);
				Icon = Icon.FromHandle(((Bitmap)ModUtlVariables.gobjMyImageListForOperationBar.Images["Candela2"]).GetHicon());
				GridSettings();
				LabelSettings();
			}
			catch (Exception ex9)
			{
				ProjectData.SetProjectError(ex9);
				Exception ex10 = ex9;
				MessageBox.Show("An error occurred: " + ex10.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				ProjectData.ClearProjectError();
			}
		}
	}

	public void ApplyMediaPlayerSetting()
	{
		AxWindowsMediaPlayer1.settings.mute = true;
		AxWindowsMediaPlayer1.settings.volume = 0;
		AxWindowsMediaPlayer1.settings.setMode("loop", true);
		AxWindowsMediaPlayer1.uiMode = "none";
		AxWindowsMediaPlayer1.stretchToFit = true;
		AxWindowsMediaPlayer1.windowlessVideo = true;
		int num = GroupBox2.ClientSize.Width;
		int num2 = GroupBox2.ClientSize.Height;
		((Control)(object)AxWindowsMediaPlayer1).Width = num;
		((Control)(object)AxWindowsMediaPlayer1).Height = num2;
	}

	public void ApplyPictireboxSetting()
	{
		PictureBox1.Height = GroupBox2.ClientSize.Height;
		PictureBox1.Width = GroupBox2.ClientSize.Width;
		PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
	}

	public void LabelSettings()
	{
		checked
		{
			int num = (int)Math.Round((double)(GroupBox1.ClientSize.Width * 45) / 100.0);
			Label9.Font = new Font("Arial", 14f, FontStyle.Bold);
			Label label = Label9;
			Point location = new Point(num, 29);
			label.Location = location;
			int num2 = (int)Math.Round((double)(GroupBox1.ClientSize.Width * 45) / 100.0);
			Label label2 = Label12;
			location = new Point(num2, 87);
			label2.Location = location;
			Label label3 = Label13;
			location = new Point(num2, 127);
			label3.Location = location;
			int num3 = num2 + 100;
			Label label4 = Label17;
			location = new Point(num3, 127);
			label4.Location = location;
			int num4 = num2 + 75;
			Label label5 = txtCustomerName;
			location = new Point(num4 + 15, 87);
			label5.Location = location;
			Label10.Font = new Font("Arial", 10f, FontStyle.Bold);
			Label11.Font = new Font("Arial", 10f, FontStyle.Bold);
			Label12.Font = new Font("Arial", 10f, FontStyle.Bold);
			Label13.Font = new Font("Arial", 10f, FontStyle.Bold);
			Label14.Font = new Font("Arial", 10f);
			txtCustomerName.Font = new Font("Arial", 10f);
			txtDate.Font = new Font("Arial", 10f);
			Label17.Font = new Font("Arial", 10f);
			int num5 = (int)Math.Round((double)GroupBox1.ClientSize.Width * 28.875 / 100.0);
			int num6 = (int)Math.Round((double)GroupBox1.ClientSize.Width * 46.125 / 100.0);
			int num7 = (int)Math.Round((double)GroupBox1.ClientSize.Width * 75.75 / 100.0);
			Label label6 = Label2;
			location = new Point(num6, 557);
			label6.Location = location;
			Label label7 = Label5;
			location = new Point(num6, 582);
			label7.Location = location;
			Label label8 = Label16;
			location = new Point(num6, 611);
			label8.Location = location;
			Label label9 = Label3;
			location = new Point(num6, 645);
			label9.Location = location;
			Label label10 = Label7;
			location = new Point(num6, 685);
			label10.Location = location;
			Label2.Font = new Font("Arial", 11f, FontStyle.Bold);
			Label5.Font = new Font("Arial", 11f, FontStyle.Bold);
			Label16.Font = new Font("Arial", 11f, FontStyle.Bold);
			Label3.Font = new Font("Arial", 16f, FontStyle.Bold);
			Label7.Font = new Font("Arial", 11f, FontStyle.Bold);
			Label1.Font = new Font("Arial", 11f, FontStyle.Bold);
			Label4.Font = new Font("Arial", 11f, FontStyle.Bold);
			Label8.Font = new Font("Arial", 11f, FontStyle.Bold);
			Label6.Font = new Font("Arial", 11f, FontStyle.Bold);
			txtAdjustment.BackColor = Color.White;
			txtBalance.BackColor = Color.White;
			txtCustomerDiscount.BackColor = Color.White;
			txtGrossTotal.BackColor = Color.White;
			txtNetTotal.BackColor = Color.White;
			txtVat.BackColor = Color.White;
			txtInvoiceDiscount.BackColor = Color.White;
			txtCash.BackColor = Color.White;
			txtServiceCharges.BackColor = Color.White;
			txtAdjustment.ForeColor = Color.Black;
			txtBalance.ForeColor = Color.Black;
			txtCustomerDiscount.ForeColor = Color.Black;
			txtGrossTotal.ForeColor = Color.Black;
			txtNetTotal.ForeColor = Color.Black;
			txtVat.ForeColor = Color.Black;
			txtInvoiceDiscount.ForeColor = Color.Black;
			txtCash.ForeColor = Color.Black;
			txtServiceCharges.ForeColor = Color.Black;
			txtAdjustment.Font = new Font("Arial", 11f, FontStyle.Bold);
			txtBalance.Font = new Font("Arial", 11f, FontStyle.Bold);
			txtCustomerDiscount.Font = new Font("Arial", 11f, FontStyle.Bold);
			txtGrossTotal.Font = new Font("Arial", 11f, FontStyle.Bold);
			txtNetTotal.Font = new Font("Arial", 16f, FontStyle.Bold);
			txtVat.Font = new Font("Arial", 11f, FontStyle.Bold);
			txtInvoiceDiscount.Font = new Font("Arial", 11f, FontStyle.Bold);
			txtCash.Font = new Font("Arial", 11f, FontStyle.Bold);
			txtServiceCharges.Font = new Font("Arial", 11f, FontStyle.Bold);
			Label label11 = txtAdjustment;
			location = new Point(num7, 582);
			label11.Location = location;
			Label label12 = txtServiceCharges;
			location = new Point(num7, 611);
			label12.Location = location;
			Label label13 = txtBalance;
			location = new Point(num7, 685);
			label13.Location = location;
			Label label14 = txtCustomerDiscount;
			location = new Point(num7, 557);
			label14.Location = location;
			Label label15 = txtGrossTotal;
			location = new Point(num5, 557);
			label15.Location = location;
			Label label16 = txtNetTotal;
			location = new Point(num7, 646);
			label16.Location = location;
			Label label17 = txtVat;
			location = new Point(num5, 611);
			label17.Location = location;
			Label label18 = txtInvoiceDiscount;
			location = new Point(num5, 582);
			label18.Location = location;
			Label label19 = txtCash;
			location = new Point(num5, 685);
			label19.Location = location;
			lblToal.Font = new Font("Arial", 11f, FontStyle.Bold);
			int num8 = (int)Math.Round((double)(GroupBox1.ClientSize.Width * 59) / 100.0);
			Label label20 = sumQuantity;
			location = new Point(num8, 16);
			label20.Location = location;
			sumQuantity.Font = new Font("Arial", 11f, FontStyle.Bold);
			int num9 = (int)Math.Round((double)(GroupBox1.ClientSize.Width * 85) / 100.0);
			Label label21 = sumTotal;
			location = new Point(num9, 16);
			label21.Location = location;
			sumTotal.Font = new Font("Arial", 11f, FontStyle.Bold);
		}
	}

	public void GridSettings()
	{
		DataGridView1.CellBorderStyle = DataGridViewCellBorderStyle.None;
		DataGridView1.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
		DataGridView1.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
		foreach (DataGridViewColumn column in DataGridView1.Columns)
		{
			DataGridViewCellStyle style = column.HeaderCell.Style;
			Padding padding = new Padding(0);
			style.Padding = padding;
		}
		DataGridView1.AdvancedColumnHeadersBorderStyle.Right = DataGridViewAdvancedCellBorderStyle.None;
		DataGridView1.AllowUserToResizeColumns = false;
		DataGridView1.AllowUserToResizeRows = false;
		DataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font(DataGridView1.Font.FontFamily, 10f, FontStyle.Bold);
		DataGridView1.Columns["Column1"].HeaderCell.Style.Font = new Font(DataGridView1.Font.FontFamily, 9f, FontStyle.Bold);
		DataGridView1.AllowUserToResizeColumns = false;
		DataGridView1.AllowUserToResizeRows = false;
		DataGridView1.AllowUserToOrderColumns = false;
		DataGridView1.ColumnHeadersDefaultCellStyle.BackColor = SystemColors.Window;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.ScrollBars = System.Windows.Forms.ScrollBars.None;
	}

	private void grdSaleReturn_FormattingRow(object sender, RowLoadEventArgs e)
	{
	}

	private void TextBox1_TextChanged(object sender, EventArgs e)
	{
	}

	private void TextBox2_TextChanged(object sender, EventArgs e)
	{
	}

	private void txtNetTotal_TextChanged(object sender, EventArgs e)
	{
	}

	private void TextBox5_TextChanged(object sender, EventArgs e)
	{
	}

	private void Panel1_Paint(object sender, PaintEventArgs e)
	{
	}

	private void MaskedTextBox1_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
	{
	}

	private void TextBox1_TextChanged_1(object sender, EventArgs e)
	{
	}

	private void TextBox2_TextChanged_1(object sender, EventArgs e)
	{
	}

	private void TextBox4_TextChanged(object sender, EventArgs e)
	{
	}

	private void TextBox3_TextChanged(object sender, EventArgs e)
	{
	}

	private void RichTextBox1_TextChanged(object sender, EventArgs e)
	{
	}

	public void ExportToDataGridView(DataTable table)
	{
		checked
		{
			try
			{
				DataGridView1.Rows.Clear();
				int num = 0;
				int num2 = 1;
				string text = "F" + Conversions.ToString(QtyConfig);
				string text2 = "F" + Conversions.ToString(ValueConfig);
				foreach (DataRow row in table.Rows)
				{
					string text3 = row["Product Name"].ToString();
					string text4 = row["Product Code"].ToString();
					string text5 = Convert.ToDouble(RuntimeHelpers.GetObjectValue(row["Rate"])).ToString(text2);
					string text6 = Convert.ToDouble(RuntimeHelpers.GetObjectValue(row["Qty"])).ToString(text);
					num += Convert.ToInt32(RuntimeHelpers.GetObjectValue(row["Qty"]));
					string text7 = Convert.ToDouble(RuntimeHelpers.GetObjectValue(row["Discount"])).ToString(text2);
					string text8 = Convert.ToDouble(RuntimeHelpers.GetObjectValue(row["Total"])).ToString(text2);
					int index = DataGridView1.Rows.Add(num2, text4, text5, text6, text7, text8);
					num2++;
					foreach (DataGridViewCell cell in DataGridView1.Rows[index].Cells)
					{
						if (Operators.CompareString(cell.OwningColumn.Name, "Column1", TextCompare: false) == 0)
						{
							DataGridViewCellStyle style = cell.Style;
							Padding padding = new Padding(0, 7, 0, 0);
							style.Padding = padding;
						}
						else if (Operators.CompareString(cell.OwningColumn.Name, "Column6", TextCompare: false) == 0)
						{
							DataGridViewCellStyle style2 = cell.Style;
							Padding padding = new Padding(0, 7, 22, 0);
							style2.Padding = padding;
						}
						else
						{
							DataGridViewCellStyle style3 = cell.Style;
							Padding padding = new Padding(0, 7, 0, 0);
							style3.Padding = padding;
						}
					}
					int index2 = DataGridView1.Rows.Add(null, text3, null, null, null, null);
					foreach (DataGridViewCell cell2 in DataGridView1.Rows[index2].Cells)
					{
						if (Operators.CompareString(cell2.OwningColumn.Name, "Column1", TextCompare: false) == 0)
						{
							DataGridViewCellStyle style4 = cell2.Style;
							Padding padding = new Padding(5, 0, 0, 5);
							style4.Padding = padding;
						}
					}
				}
				sumQuantity.Text = num.ToString(text);
				if (DataGridView1.Rows.Count > 0)
				{
					DataGridView1.FirstDisplayedScrollingRowIndex = DataGridView1.Rows.Count - 1;
				}
				foreach (DataGridViewRow item in (IEnumerable)DataGridView1.Rows)
				{
					item.Selected = false;
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
		}
	}

	private void Label9_Click(object sender, EventArgs e)
	{
	}

	private void Label10_Click(object sender, EventArgs e)
	{
	}

	private void Label11_Click(object sender, EventArgs e)
	{
	}

	private void Label12_Click(object sender, EventArgs e)
	{
	}

	private void Label2_Click(object sender, EventArgs e)
	{
	}

	private void Label4_Click(object sender, EventArgs e)
	{
	}

	private void Label5_Click(object sender, EventArgs e)
	{
	}

	private void Label3_Click(object sender, EventArgs e)
	{
	}

	private void txtNetTotal_TextChanged_1(object sender, EventArgs e)
	{
	}

	private void txtCustomerDiscount_TextChanged(object sender, EventArgs e)
	{
	}

	private void Label6_Click(object sender, EventArgs e)
	{
	}

	private void txtGrossTotal_TextChanged(object sender, EventArgs e)
	{
	}

	private void Label1_Click(object sender, EventArgs e)
	{
	}

	private void Label8_Click(object sender, EventArgs e)
	{
	}

	private void Label7_Click(object sender, EventArgs e)
	{
	}

	private void txtInvoiceDiscount_TextChanged(object sender, EventArgs e)
	{
	}

	private void DataGridView1_CellMouseEnter(object sender, DataGridViewCellEventArgs e)
	{
		if ((e.RowIndex == -1 && e.ColumnIndex >= 0) ? true : false)
		{
			DataGridView1.ClearSelection();
		}
	}
}
