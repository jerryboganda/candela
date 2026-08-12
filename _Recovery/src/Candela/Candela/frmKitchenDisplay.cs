using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Media;
using System.Net;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;
using DAL;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmKitchenDisplay : Form
{
	public class GroupedCount
	{
		public int sale_id
		{
			[DebuggerNonUserCode]
			get;
			[DebuggerNonUserCode]
			set;
		}

		public string KOT_number
		{
			[DebuggerNonUserCode]
			get;
			[DebuggerNonUserCode]
			set;
		}

		public int Count
		{
			[DebuggerNonUserCode]
			get;
			[DebuggerNonUserCode]
			set;
		}

		[DebuggerNonUserCode]
		public GroupedCount()
		{
		}
	}

	[CompilerGenerated]
	internal class _Closure_0024__17
	{
		public Color _0024VB_0024Local_borderColor;

		public Button _0024VB_0024Local_btnP;

		public GroupBox _0024VB_0024Local_orderBox;

		public ListBox _0024VB_0024Local_orderList;

		public int _0024VB_0024Local_printno;

		public DataRow _0024VB_0024Local_row;

		public frmKitchenDisplay _0024VB_0024Me;

		[DebuggerNonUserCode]
		public _Closure_0024__17()
		{
		}

		[DebuggerNonUserCode]
		public _Closure_0024__17(_Closure_0024__17 other)
		{
			if (other != null)
			{
				_0024VB_0024Local_printno = other._0024VB_0024Local_printno;
				_0024VB_0024Local_btnP = other._0024VB_0024Local_btnP;
				_0024VB_0024Local_orderList = other._0024VB_0024Local_orderList;
				_0024VB_0024Me = other._0024VB_0024Me;
				_0024VB_0024Local_borderColor = other._0024VB_0024Local_borderColor;
				_0024VB_0024Local_row = other._0024VB_0024Local_row;
				_0024VB_0024Local_orderBox = other._0024VB_0024Local_orderBox;
			}
		}
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("btnPrevious")]
	private Button _btnPrevious;

	[AccessedThroughProperty("KitchenDisplayScreenBox")]
	private GroupBox _KitchenDisplayScreenBox;

	[AccessedThroughProperty("lbldisplaytotalorders")]
	private Label _lbldisplaytotalorders;

	[AccessedThroughProperty("lblgotopage")]
	private Label _lblgotopage;

	[AccessedThroughProperty("lblTotalPages")]
	private Label _lblTotalPages;

	[AccessedThroughProperty("lbltotalorder")]
	private Label _lbltotalorder;

	[AccessedThroughProperty("btnNext")]
	private Button _btnNext;

	[AccessedThroughProperty("ErrorNotificationLabel")]
	private Label _ErrorNotificationLabel;

	[AccessedThroughProperty("TabPage1")]
	private TabPage _TabPage1;

	[AccessedThroughProperty("TabControl1")]
	private TabControl _TabControl1;

	[AccessedThroughProperty("selectmodes")]
	private ComboBox _selectmodes;

	[AccessedThroughProperty("searchbymodes")]
	private Button _searchbymodes;

	[AccessedThroughProperty("NewOrderNotificationLabel")]
	private Label _NewOrderNotificationLabel;

	[AccessedThroughProperty("PreparedRadioButton")]
	private RadioButton _PreparedRadioButton;

	[AccessedThroughProperty("InProcessRadioButton")]
	private RadioButton _InProcessRadioButton;

	[AccessedThroughProperty("lblPageNumber")]
	private Label _lblPageNumber;

	[AccessedThroughProperty("lblorderfrom")]
	private Label _lblorderfrom;

	[AccessedThroughProperty("lblorderto")]
	private Label _lblorderto;

	[AccessedThroughProperty("lblorder")]
	private Label _lblorder;

	[AccessedThroughProperty("lblseparator")]
	private Label _lblseparator;

	private const int PageSize = 6;

	private int CurrentPage;

	private int TotalOrders;

	private DateTime lastQueryTime;

	private System.Windows.Forms.Timer orderCheckTimer;

	private ToolTip toolTip1;

	private ToolTip Reverttooltip;

	private DataTable oldorders;

	private string selectedMode;

	private KDSDAL kdsData;

	private List<GroupedCount> groupedCounts;

	private string retrievedUserID;

	private string KitchenIDs;

	private string DepartmentIds;

	private bool SearchStatus_1;

	private int Shopid;

	private int decreament;

	private Dictionary<string, Color> colorMap;

	private int lastUsedColorIndex;

	private Dictionary<int, Color> professionalColors;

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

	internal virtual Button btnExit
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnExit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnExit_Click;
			if (_btnExit != null)
			{
				_btnExit.Click -= value2;
			}
			_btnExit = value;
			if (_btnExit != null)
			{
				_btnExit.Click += value2;
			}
		}
	}

	internal virtual Button btnPrevious
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnPrevious;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnPrev_Click;
			if (_btnPrevious != null)
			{
				_btnPrevious.Click -= value2;
			}
			_btnPrevious = value;
			if (_btnPrevious != null)
			{
				_btnPrevious.Click += value2;
			}
		}
	}

	internal virtual GroupBox KitchenDisplayScreenBox
	{
		[DebuggerNonUserCode]
		get
		{
			return _KitchenDisplayScreenBox;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_KitchenDisplayScreenBox = value;
		}
	}

	internal virtual Label lbldisplaytotalorders
	{
		[DebuggerNonUserCode]
		get
		{
			return _lbldisplaytotalorders;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = lbldisplaytotalorders_Click;
			if (_lbldisplaytotalorders != null)
			{
				_lbldisplaytotalorders.Click -= value2;
			}
			_lbldisplaytotalorders = value;
			if (_lbldisplaytotalorders != null)
			{
				_lbldisplaytotalorders.Click += value2;
			}
		}
	}

	internal virtual Label lblgotopage
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblgotopage;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblgotopage = value;
		}
	}

	internal virtual Label lblTotalPages
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblTotalPages;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblTotalPages = value;
		}
	}

	internal virtual Label lbltotalorder
	{
		[DebuggerNonUserCode]
		get
		{
			return _lbltotalorder;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lbltotalorder = value;
		}
	}

	internal virtual Button btnNext
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnNext;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnNext_Click;
			if (_btnNext != null)
			{
				_btnNext.Click -= value2;
			}
			_btnNext = value;
			if (_btnNext != null)
			{
				_btnNext.Click += value2;
			}
		}
	}

	internal virtual Label ErrorNotificationLabel
	{
		[DebuggerNonUserCode]
		get
		{
			return _ErrorNotificationLabel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ErrorNotificationLabel = value;
		}
	}

	internal virtual TabPage TabPage1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPage1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPage1 = value;
		}
	}

	internal virtual TabControl TabControl1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabControl1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabControl1 = value;
		}
	}

	internal virtual ComboBox selectmodes
	{
		[DebuggerNonUserCode]
		get
		{
			return _selectmodes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_selectmodes = value;
		}
	}

	internal virtual Button searchbymodes
	{
		[DebuggerNonUserCode]
		get
		{
			return _searchbymodes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = searchbymodes_Click;
			if (_searchbymodes != null)
			{
				_searchbymodes.Click -= value2;
			}
			_searchbymodes = value;
			if (_searchbymodes != null)
			{
				_searchbymodes.Click += value2;
			}
		}
	}

	internal virtual Label NewOrderNotificationLabel
	{
		[DebuggerNonUserCode]
		get
		{
			return _NewOrderNotificationLabel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_NewOrderNotificationLabel = value;
		}
	}

	internal virtual RadioButton PreparedRadioButton
	{
		[DebuggerNonUserCode]
		get
		{
			return _PreparedRadioButton;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PreparedRadioButton = value;
		}
	}

	internal virtual RadioButton InProcessRadioButton
	{
		[DebuggerNonUserCode]
		get
		{
			return _InProcessRadioButton;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = InprocessRadioButton_CheckedChanged;
			if (_InProcessRadioButton != null)
			{
				_InProcessRadioButton.CheckedChanged -= value2;
			}
			_InProcessRadioButton = value;
			if (_InProcessRadioButton != null)
			{
				_InProcessRadioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual Label lblPageNumber
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblPageNumber;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblPageNumber = value;
		}
	}

	internal virtual Label lblorderfrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblorderfrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblorderfrom = value;
		}
	}

	internal virtual Label lblorderto
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblorderto;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = lblorderto_Click;
			if (_lblorderto != null)
			{
				_lblorderto.Click -= value2;
			}
			_lblorderto = value;
			if (_lblorderto != null)
			{
				_lblorderto.Click += value2;
			}
		}
	}

	internal virtual Label lblorder
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblorder;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblorder = value;
		}
	}

	internal virtual Label lblseparator
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblseparator;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblseparator = value;
		}
	}

	public frmKitchenDisplay()
	{
		base.FormClosing += frmKitchenDisplay_FormClosing;
		base.KeyDown += frmKitchenDisplay_KeyDown;
		base.Load += frmKitchenDisplay_Load;
		__ENCAddToList(this);
		CurrentPage = 1;
		TotalOrders = 0;
		orderCheckTimer = new System.Windows.Forms.Timer();
		toolTip1 = new ToolTip();
		Reverttooltip = new ToolTip();
		selectedMode = "All";
		kdsData = new KDSDAL();
		retrievedUserID = string.Empty;
		KitchenIDs = string.Empty;
		DepartmentIds = string.Empty;
		SearchStatus_1 = true;
		Shopid = 0;
		decreament = 0;
		colorMap = new Dictionary<string, Color>();
		lastUsedColorIndex = 0;
		professionalColors = new Dictionary<int, Color>
		{
			{
				1,
				Color.MidnightBlue
			},
			{
				2,
				Color.Teal
			},
			{
				3,
				Color.DarkOliveGreen
			}
		};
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
		this.Panel1 = new System.Windows.Forms.Panel();
		this.lblorderfrom = new System.Windows.Forms.Label();
		this.lblseparator = new System.Windows.Forms.Label();
		this.lblorderto = new System.Windows.Forms.Label();
		this.lblorder = new System.Windows.Forms.Label();
		this.lblPageNumber = new System.Windows.Forms.Label();
		this.btnExit = new System.Windows.Forms.Button();
		this.btnNext = new System.Windows.Forms.Button();
		this.lblTotalPages = new System.Windows.Forms.Label();
		this.lblgotopage = new System.Windows.Forms.Label();
		this.btnPrevious = new System.Windows.Forms.Button();
		this.lbldisplaytotalorders = new System.Windows.Forms.Label();
		this.lbltotalorder = new System.Windows.Forms.Label();
		this.KitchenDisplayScreenBox = new System.Windows.Forms.GroupBox();
		this.ErrorNotificationLabel = new System.Windows.Forms.Label();
		this.TabPage1 = new System.Windows.Forms.TabPage();
		this.PreparedRadioButton = new System.Windows.Forms.RadioButton();
		this.InProcessRadioButton = new System.Windows.Forms.RadioButton();
		this.NewOrderNotificationLabel = new System.Windows.Forms.Label();
		this.searchbymodes = new System.Windows.Forms.Button();
		this.selectmodes = new System.Windows.Forms.ComboBox();
		this.TabControl1 = new System.Windows.Forms.TabControl();
		this.Panel1.SuspendLayout();
		this.TabPage1.SuspendLayout();
		this.TabControl1.SuspendLayout();
		this.SuspendLayout();
		this.Panel1.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.Panel1.Controls.Add(this.lblorderfrom);
		this.Panel1.Controls.Add(this.lblseparator);
		this.Panel1.Controls.Add(this.lblorderto);
		this.Panel1.Controls.Add(this.lblorder);
		this.Panel1.Controls.Add(this.lblPageNumber);
		this.Panel1.Controls.Add(this.btnExit);
		this.Panel1.Controls.Add(this.btnNext);
		this.Panel1.Controls.Add(this.lblTotalPages);
		this.Panel1.Controls.Add(this.lblgotopage);
		this.Panel1.Controls.Add(this.btnPrevious);
		System.Windows.Forms.Panel panel = this.Panel1;
		System.Drawing.Point location = new System.Drawing.Point(0, 556);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		System.Drawing.Size size = new System.Drawing.Size(1030, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 13;
		this.lblorderfrom.AutoSize = true;
		this.lblorderfrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 15f, System.Drawing.FontStyle.Bold);
		System.Windows.Forms.Label label = this.lblorderfrom;
		location = new System.Drawing.Point(83, 16);
		label.Location = location;
		this.lblorderfrom.Name = "lblorderfrom";
		System.Windows.Forms.Label label2 = this.lblorderfrom;
		size = new System.Drawing.Size(24, 25);
		label2.Size = size;
		this.lblorderfrom.TabIndex = 26;
		this.lblorderfrom.Text = "0";
		this.lblseparator.AutoSize = true;
		this.lblseparator.Font = new System.Drawing.Font("Microsoft Sans Serif", 15f, System.Drawing.FontStyle.Bold);
		System.Windows.Forms.Label label3 = this.lblseparator;
		location = new System.Drawing.Point(109, 16);
		label3.Location = location;
		this.lblseparator.Name = "lblseparator";
		System.Windows.Forms.Label label4 = this.lblseparator;
		size = new System.Drawing.Size(20, 25);
		label4.Size = size;
		this.lblseparator.TabIndex = 27;
		this.lblseparator.Text = "-";
		this.lblorderto.AutoSize = true;
		this.lblorderto.Font = new System.Drawing.Font("Microsoft Sans Serif", 15f, System.Drawing.FontStyle.Bold);
		System.Windows.Forms.Label label5 = this.lblorderto;
		location = new System.Drawing.Point(127, 17);
		label5.Location = location;
		this.lblorderto.Name = "lblorderto";
		System.Windows.Forms.Label label6 = this.lblorderto;
		size = new System.Drawing.Size(24, 25);
		label6.Size = size;
		this.lblorderto.TabIndex = 28;
		this.lblorderto.Text = "0";
		this.lblorder.AutoSize = true;
		this.lblorder.Font = new System.Drawing.Font("Microsoft Sans Serif", 17f);
		System.Windows.Forms.Label label7 = this.lblorder;
		location = new System.Drawing.Point(20, 14);
		label7.Location = location;
		this.lblorder.Name = "lblorder";
		System.Windows.Forms.Label label8 = this.lblorder;
		size = new System.Drawing.Size(76, 29);
		label8.Size = size;
		this.lblorder.TabIndex = 29;
		this.lblorder.Text = "Order";
		this.lblPageNumber.AutoSize = true;
		this.lblPageNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label9 = this.lblPageNumber;
		location = new System.Drawing.Point(762, 19);
		label9.Location = location;
		this.lblPageNumber.Name = "lblPageNumber";
		System.Windows.Forms.Label label10 = this.lblPageNumber;
		size = new System.Drawing.Size(16, 16);
		label10.Size = size;
		this.lblPageNumber.TabIndex = 0;
		this.lblPageNumber.Text = "0";
		this.btnExit.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button2.Size = size;
		this.btnExit.TabIndex = 9;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnNext;
		location = new System.Drawing.Point(663, 1);
		button3.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button4 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnNext.TabIndex = 19;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		this.lblTotalPages.AutoSize = true;
		this.lblTotalPages.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label11 = this.lblTotalPages;
		location = new System.Drawing.Point(778, 19);
		label11.Location = location;
		this.lblTotalPages.Name = "lblTotalPages";
		System.Windows.Forms.Label label12 = this.lblTotalPages;
		size = new System.Drawing.Size(16, 16);
		label12.Size = size;
		this.lblTotalPages.TabIndex = 21;
		this.lblTotalPages.Text = "0";
		this.lblgotopage.AutoSize = true;
		this.lblgotopage.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f);
		System.Windows.Forms.Label label13 = this.lblgotopage;
		location = new System.Drawing.Point(717, 18);
		label13.Location = location;
		this.lblgotopage.Name = "lblgotopage";
		System.Windows.Forms.Label label14 = this.lblgotopage;
		size = new System.Drawing.Size(46, 20);
		label14.Size = size;
		this.lblgotopage.TabIndex = 23;
		this.lblgotopage.Text = "Page";
		System.Windows.Forms.Button button5 = this.btnPrevious;
		location = new System.Drawing.Point(590, 1);
		button5.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button6 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnPrevious.TabIndex = 1;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		this.lbldisplaytotalorders.AutoSize = true;
		this.lbldisplaytotalorders.Font = new System.Drawing.Font("Microsoft Sans Serif", 17f, System.Drawing.FontStyle.Bold);
		System.Windows.Forms.Label label15 = this.lbldisplaytotalorders;
		location = new System.Drawing.Point(944, 16);
		label15.Location = location;
		this.lbldisplaytotalorders.Name = "lbldisplaytotalorders";
		System.Windows.Forms.Label label16 = this.lbldisplaytotalorders;
		size = new System.Drawing.Size(27, 29);
		label16.Size = size;
		this.lbldisplaytotalorders.TabIndex = 22;
		this.lbldisplaytotalorders.Text = "0";
		this.lbldisplaytotalorders.TextAlign = System.Drawing.ContentAlignment.TopRight;
		this.lbltotalorder.AutoSize = true;
		this.lbltotalorder.Font = new System.Drawing.Font("Microsoft Sans Serif", 17f, System.Drawing.FontStyle.Bold);
		System.Windows.Forms.Label label17 = this.lbltotalorder;
		location = new System.Drawing.Point(781, 16);
		label17.Location = location;
		this.lbltotalorder.Name = "lbltotalorder";
		System.Windows.Forms.Label label18 = this.lbltotalorder;
		size = new System.Drawing.Size(168, 29);
		label18.Size = size;
		this.lbltotalorder.TabIndex = 20;
		this.lbltotalorder.Text = "Total Orders:";
		this.lbltotalorder.TextAlign = System.Drawing.ContentAlignment.TopRight;
		this.KitchenDisplayScreenBox.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.GroupBox kitchenDisplayScreenBox = this.KitchenDisplayScreenBox;
		location = new System.Drawing.Point(2, 51);
		kitchenDisplayScreenBox.Location = location;
		System.Windows.Forms.GroupBox kitchenDisplayScreenBox2 = this.KitchenDisplayScreenBox;
		margin = new System.Windows.Forms.Padding(20, 3, 3, 3);
		kitchenDisplayScreenBox2.Margin = margin;
		this.KitchenDisplayScreenBox.Name = "KitchenDisplayScreenBox";
		System.Windows.Forms.GroupBox kitchenDisplayScreenBox3 = this.KitchenDisplayScreenBox;
		size = new System.Drawing.Size(1029, 480);
		kitchenDisplayScreenBox3.Size = size;
		this.KitchenDisplayScreenBox.TabIndex = 15;
		this.KitchenDisplayScreenBox.TabStop = false;
		this.ErrorNotificationLabel.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.ErrorNotificationLabel.AutoSize = true;
		this.ErrorNotificationLabel.BackColor = System.Drawing.Color.Red;
		this.ErrorNotificationLabel.ForeColor = System.Drawing.SystemColors.Control;
		System.Windows.Forms.Label errorNotificationLabel = this.ErrorNotificationLabel;
		location = new System.Drawing.Point(0, 0);
		errorNotificationLabel.Location = location;
		this.ErrorNotificationLabel.Name = "ErrorNotificationLabel";
		System.Windows.Forms.Label errorNotificationLabel2 = this.ErrorNotificationLabel;
		size = new System.Drawing.Size(127, 13);
		errorNotificationLabel2.Size = size;
		this.ErrorNotificationLabel.TabIndex = 15;
		this.ErrorNotificationLabel.Text = "Order No ### DELETED";
		this.ErrorNotificationLabel.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		this.ErrorNotificationLabel.Visible = false;
		this.TabPage1.Controls.Add(this.lbldisplaytotalorders);
		this.TabPage1.Controls.Add(this.PreparedRadioButton);
		this.TabPage1.Controls.Add(this.lbltotalorder);
		this.TabPage1.Controls.Add(this.InProcessRadioButton);
		this.TabPage1.Controls.Add(this.ErrorNotificationLabel);
		this.TabPage1.Controls.Add(this.NewOrderNotificationLabel);
		this.TabPage1.Controls.Add(this.searchbymodes);
		this.TabPage1.Controls.Add(this.selectmodes);
		this.TabPage1.Controls.Add(this.KitchenDisplayScreenBox);
		System.Windows.Forms.TabPage tabPage = this.TabPage1;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.TabPage1.Name = "TabPage1";
		System.Windows.Forms.TabPage tabPage2 = this.TabPage1;
		margin = new System.Windows.Forms.Padding(3);
		tabPage2.Padding = margin;
		System.Windows.Forms.TabPage tabPage3 = this.TabPage1;
		size = new System.Drawing.Size(1022, 527);
		tabPage3.Size = size;
		this.TabPage1.TabIndex = 0;
		this.TabPage1.Text = "Kitchen Display";
		this.TabPage1.UseVisualStyleBackColor = true;
		this.PreparedRadioButton.AutoSize = true;
		System.Windows.Forms.RadioButton preparedRadioButton = this.PreparedRadioButton;
		location = new System.Drawing.Point(449, 22);
		preparedRadioButton.Location = location;
		this.PreparedRadioButton.Name = "PreparedRadioButton";
		System.Windows.Forms.RadioButton preparedRadioButton2 = this.PreparedRadioButton;
		size = new System.Drawing.Size(68, 17);
		preparedRadioButton2.Size = size;
		this.PreparedRadioButton.TabIndex = 0;
		this.PreparedRadioButton.TabStop = true;
		this.PreparedRadioButton.Text = "Prepared";
		this.PreparedRadioButton.UseVisualStyleBackColor = true;
		this.InProcessRadioButton.AutoSize = true;
		this.InProcessRadioButton.Checked = true;
		System.Windows.Forms.RadioButton inProcessRadioButton = this.InProcessRadioButton;
		location = new System.Drawing.Point(293, 22);
		inProcessRadioButton.Location = location;
		this.InProcessRadioButton.Name = "InProcessRadioButton";
		System.Windows.Forms.RadioButton inProcessRadioButton2 = this.InProcessRadioButton;
		size = new System.Drawing.Size(75, 17);
		inProcessRadioButton2.Size = size;
		this.InProcessRadioButton.TabIndex = 19;
		this.InProcessRadioButton.TabStop = true;
		this.InProcessRadioButton.Text = "In Process";
		this.InProcessRadioButton.UseVisualStyleBackColor = true;
		this.NewOrderNotificationLabel.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.NewOrderNotificationLabel.AutoSize = true;
		this.NewOrderNotificationLabel.BackColor = System.Drawing.Color.GreenYellow;
		this.NewOrderNotificationLabel.ForeColor = System.Drawing.SystemColors.Control;
		System.Windows.Forms.Label newOrderNotificationLabel = this.NewOrderNotificationLabel;
		location = new System.Drawing.Point(309, 0);
		newOrderNotificationLabel.Location = location;
		this.NewOrderNotificationLabel.Name = "NewOrderNotificationLabel";
		System.Windows.Forms.Label newOrderNotificationLabel2 = this.NewOrderNotificationLabel;
		size = new System.Drawing.Size(127, 13);
		newOrderNotificationLabel2.Size = size;
		this.NewOrderNotificationLabel.TabIndex = 18;
		this.NewOrderNotificationLabel.Text = "Order No ### DELETED";
		this.NewOrderNotificationLabel.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		this.NewOrderNotificationLabel.Visible = false;
		this.searchbymodes.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button7 = this.searchbymodes;
		location = new System.Drawing.Point(186, 7);
		button7.Location = location;
		this.searchbymodes.Name = "searchbymodes";
		System.Windows.Forms.Button button8 = this.searchbymodes;
		size = new System.Drawing.Size(75, 40);
		button8.Size = size;
		this.searchbymodes.TabIndex = 17;
		this.searchbymodes.Text = "Search";
		this.searchbymodes.UseVisualStyleBackColor = true;
		this.selectmodes.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.selectmodes.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.selectmodes.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.selectmodes;
		location = new System.Drawing.Point(6, 10);
		comboBox.Location = location;
		this.selectmodes.Name = "selectmodes";
		System.Windows.Forms.ComboBox comboBox2 = this.selectmodes;
		size = new System.Drawing.Size(160, 28);
		comboBox2.Size = size;
		this.selectmodes.TabIndex = 16;
		this.TabControl1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.TabControl1.Controls.Add(this.TabPage1);
		System.Windows.Forms.TabControl tabControl = this.TabControl1;
		location = new System.Drawing.Point(0, 0);
		tabControl.Location = location;
		this.TabControl1.Name = "TabControl1";
		this.TabControl1.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabControl2 = this.TabControl1;
		size = new System.Drawing.Size(1030, 553);
		tabControl2.Size = size;
		this.TabControl1.SizeMode = System.Windows.Forms.TabSizeMode.FillToRight;
		this.TabControl1.TabIndex = 16;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
		size = new System.Drawing.Size(1030, 607);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabControl1);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.Name = "frmKitchenDisplay";
		this.Tag = "frmKitchenDisplay";
		this.Text = "Kitchen Display";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.Panel1.ResumeLayout(false);
		this.Panel1.PerformLayout();
		this.TabPage1.ResumeLayout(false);
		this.TabPage1.PerformLayout();
		this.TabControl1.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	private void frmKitchenDisplay_Load(object sender, EventArgs e)
	{
		try
		{
			lastQueryTime = CBOCollectionDAL.GetServerDateTime();
			toolTip1.AutoPopDelay = 5000;
			toolTip1.InitialDelay = 200;
			toolTip1.ReshowDelay = 100;
			toolTip1.ShowAlways = true;
			toolTip1.SetToolTip(btnExit, "Exit");
			PreparedRadioButton.Font = new Font("Arial", 14f, FontStyle.Regular);
			InProcessRadioButton.Font = new Font("Arial", 14f, FontStyle.Regular);
			PopulateKDSModes();
			LoadScreen(CurrentPage, 0);
			UpdateOrderRange();
			searchbymodes.PerformClick();
			orderCheckTimer.Interval = 5000;
			orderCheckTimer.Tick += [SpecialName] [DebuggerStepThrough] (object obj, EventArgs e4) =>
			{
				CheckForNewOrders();
			};
			orderCheckTimer.Start();
			lbltotalorder.Font = new Font("Microsoft Sans Serif", 17f, FontStyle.Bold, GraphicsUnit.Point, 0);
			lbltotalorder.Anchor = AnchorStyles.Top | AnchorStyles.Right;
			lbldisplaytotalorders.Anchor = AnchorStyles.Top | AnchorStyles.Right;
			selectmodes.Font = new Font("Microsoft Sans Serif", 14f, FontStyle.Regular, GraphicsUnit.Point, 0);
			lblgotopage.Font = new Font("Microsoft Sans Serif", 12f, FontStyle.Bold, GraphicsUnit.Point, 0);
			lbldisplaytotalorders.Font = new Font("Microsoft Sans Serif", 17f, FontStyle.Bold, GraphicsUnit.Point, 0);
			lblTotalPages.Font = new Font("Microsoft Sans Serif", 12f, FontStyle.Bold, GraphicsUnit.Point, 0);
			lblPageNumber.Font = new Font("Microsoft Sans Serif", 12f, FontStyle.Bold, GraphicsUnit.Point, 0);
			lblorder.Font = new Font("Microsoft Sans Serif", 14f, FontStyle.Bold, GraphicsUnit.Point, 0);
			lblorderfrom.Font = new Font("Microsoft Sans Serif", 14f, FontStyle.Bold, GraphicsUnit.Point, 0);
			lblorderto.Font = new Font("Microsoft Sans Serif", 14f, FontStyle.Bold, GraphicsUnit.Point, 0);
			lblseparator.Font = new Font("Microsoft Sans Serif", 14f, FontStyle.Bold, GraphicsUnit.Point, 0);
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage("An error occurred while loading the Kitchen Display Screen: " + ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmKitchenDisplay_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.Control)
		{
			Keys keyCode = e.KeyCode;
			if (keyCode == Keys.X)
			{
				btnExit_Click(btnExit, new EventArgs());
			}
		}
	}

	private void InitializePagination(int check)
	{
		checked
		{
			try
			{
				TotalOrders -= decreament;
				lbldisplaytotalorders.Text = TotalOrders.ToString();
				int num = (int)Math.Round(Math.Ceiling((double)TotalOrders / 6.0));
				lblTotalPages.Text = "of " + num;
				if (check == 1 && ((unchecked(TotalOrders % 6) == 0) & (TotalOrders != 0)))
				{
					CurrentPage--;
				}
				if (num <= 1)
				{
					btnPrevious.Enabled = false;
					btnNext.Enabled = false;
				}
				else
				{
					btnPrevious.Enabled = CurrentPage > 1;
					btnNext.Enabled = CurrentPage < num;
				}
			}
			catch (Exception ex2)
			{
				ProjectData.SetProjectError(ex2);
				Exception ex3 = ex2;
				ModUtlGlobalFunctions.ShowErrorMessage("An error occurred while initializing pagination: " + ex3.Message);
				ProjectData.ClearProjectError();
			}
		}
	}

	private void LoadScreen(int pageNumber, int check)
	{
		getKdsConfig();
		if (InProcessRadioButton.Checked)
		{
			oldorders = kdsData.GetKDSData(pageNumber, 6, selectedMode, isAll: true, "Billing", "KOT", "Prepared", retrievedUserID, Shopid, KitchenIDs);
		}
		else
		{
			oldorders = kdsData.GetKDSData(pageNumber, 6, selectedMode, isAll: true, "Prepared", "Prepared", "", retrievedUserID, Shopid, KitchenIDs);
		}
		if ((oldorders.Rows.Count > 0 && !Information.IsDBNull(RuntimeHelpers.GetObjectValue(oldorders.Rows[0]["TotalOrders"]))) ? true : false)
		{
			TotalOrders = Convert.ToInt32(RuntimeHelpers.GetObjectValue(oldorders.Rows[0]["TotalOrders"]));
			groupedCounts = (from row in oldorders.AsEnumerable()
				group row by new
				{
					sale_id = row.Field<int>("sale_id"),
					KOT_number = row.Field<string>("KOT_number")
				} into @group
				select new GroupedCount
				{
					sale_id = @group.Key.sale_id,
					KOT_number = @group.Key.KOT_number,
					Count = @group.Count()
				} into item
				where item.Count > 1
				select item).ToList();
		}
		else
		{
			TotalOrders = 0;
		}
		CurrentPage = pageNumber;
		InitializePagination(check);
		LoadOrders(CurrentPage);
	}

	private void InprocessRadioButton_CheckedChanged(object sender, EventArgs e)
	{
		CurrentPage = 1;
		lblPageNumber.Text = "1";
		LoadScreen(CurrentPage, 0);
	}

	private void LoadOrders(int pageNumber)
	{
		checked
		{
			try
			{
				decreament = 0;
				if ((pageNumber == 0) | (pageNumber < 1))
				{
					pageNumber = 1;
					CurrentPage = 1;
				}
				DataTable dataTable = ((!InProcessRadioButton.Checked) ? kdsData.GetKDSData(pageNumber, 6, selectedMode, isAll: false, "Prepared", "Prepared", "", retrievedUserID, Shopid, KitchenIDs) : kdsData.GetKDSData(pageNumber, 6, selectedMode, isAll: false, "Billing", "KOT", "Prepared", retrievedUserID, Shopid, KitchenIDs));
				lblPageNumber.Text = pageNumber.ToString();
				KitchenDisplayScreenBox.Controls.Clear();
				if ((dataTable.Rows.Count == 0 && !SearchStatus_1) ? true : false)
				{
					pageNumber = 1;
					Label label = new Label();
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(selectmodes.Text, "No KDS Found", TextCompare: false) == 0)
					{
						label.Text = "No KDS is Configured...";
					}
					else
					{
						label.Text = "No Orders Yet...";
					}
					label.Font = new Font("Arial", 20f, FontStyle.Bold);
					label.ForeColor = Color.Red;
					label.AutoSize = true;
					Point location = new Point((int)unchecked((long)checked(Screen.PrimaryScreen.WorkingArea.Width - 100) / 2L), unchecked(checked(Screen.PrimaryScreen.WorkingArea.Height - (Panel1.Height + Panel1.Height + 130 + label.Height)) / 2));
					label.Location = location;
					KitchenDisplayScreenBox.Controls.Add(label);
					lblorderfrom.Text = "0";
					lblorderto.Text = "0";
					return;
				}
				SearchStatus_1 = false;
				int num = (int)Math.Round((double)Screen.PrimaryScreen.WorkingArea.Width / 3.0 - 20.0);
				int num2 = (int)Math.Round((double)(Screen.PrimaryScreen.WorkingArea.Height - (Panel1.Height + Panel1.Height + 13)) / 2.0 - 100.0);
				int num3 = 10;
				int num4 = 10;
				int num5 = 0;
				IEnumerator enumerator = dataTable.Rows.GetEnumerator();
				try
				{
					_Closure_0024__17 obj = default(_Closure_0024__17);
					while (enumerator.MoveNext())
					{
						obj = new _Closure_0024__17(obj);
						obj._0024VB_0024Local_row = (DataRow)enumerator.Current;
						obj._0024VB_0024Me = this;
						obj._0024VB_0024Local_borderColor = Color.SteelBlue;
						string text = "";
						if ((obj._0024VB_0024Local_row.Table.Columns.Contains("printno") && !Information.IsDBNull(RuntimeHelpers.GetObjectValue(obj._0024VB_0024Local_row["printno"]))) ? true : false)
						{
							int num6 = Convert.ToInt32(RuntimeHelpers.GetObjectValue(obj._0024VB_0024Local_row["printno"]));
							text = ((num6 > 1) ? (" (Rep " + num6 + ")") : "");
						}
						string text2 = obj._0024VB_0024Local_row["KOT_number"].ToString();
						int num7 = Convert.ToInt32(RuntimeHelpers.GetObjectValue(obj._0024VB_0024Local_row["sale_id"]));
						GroupedCount groupedCount = null;
						foreach (GroupedCount groupedCount2 in groupedCounts)
						{
							if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(groupedCount2.KOT_number, text2, TextCompare: false) == 0 && groupedCount2.sale_id == num7) ? true : false)
							{
								groupedCount = groupedCount2;
								break;
							}
						}
						Color backColor;
						if (groupedCount != null)
						{
							if (!colorMap.ContainsKey(text2))
							{
								lastUsedColorIndex = unchecked(lastUsedColorIndex % professionalColors.Count) + 1;
								Color value = professionalColors[lastUsedColorIndex];
								colorMap[text2] = value;
							}
							backColor = colorMap[text2];
						}
						else
						{
							backColor = Color.SlateGray;
						}
						GroupBox groupBox = new GroupBox();
						groupBox.Text = "Order# " + obj._0024VB_0024Local_row["KOT_number"].ToString() + text;
						groupBox.Width = num;
						groupBox.Height = num2;
						Padding padding = new Padding(10, 10, 10, 30);
						groupBox.Padding = padding;
						groupBox.BackColor = backColor;
						groupBox.Font = new Font("Arial", 14f, FontStyle.Bold);
						groupBox.FlatStyle = FlatStyle.Flat;
						groupBox.ForeColor = Color.White;
						obj._0024VB_0024Local_orderBox = groupBox;
						obj._0024VB_0024Local_orderBox.Paint += delegate(object sender, PaintEventArgs e)
				{
					int radius = 1;
					int borderWidth = 1;
					Rectangle rect = new Rectangle(0, 0, obj._0024VB_0024Local_orderBox.Width - 1, obj._0024VB_0024Local_orderBox.Height - 1);
					System.Drawing.Drawing2D.GraphicsPath graphicsPath = new System.Drawing.Drawing2D.GraphicsPath();
					try
					{
						graphicsPath.AddArc(rect.X, rect.Y, radius, radius, 176f, 90f);
						graphicsPath.AddArc(rect.Right - radius, rect.Y, radius, radius, 256f, 90f);
						graphicsPath.AddArc(rect.Right - radius, rect.Bottom - radius, radius, radius, 0f, 90f);
						graphicsPath.AddArc(rect.X, rect.Bottom - radius, radius, radius, 90f, 90f);
						graphicsPath.CloseFigure();
						e.Graphics.FillPath(new SolidBrush(obj._0024VB_0024Local_orderBox.BackColor), graphicsPath);
						Pen pen = new Pen(obj._0024VB_0024Local_borderColor, borderWidth);
						try
						{
							e.Graphics.DrawPath(pen, graphicsPath);
						}
						finally
						{
							if (pen != null)
							{
								((IDisposable)pen).Dispose();
							}
						}
					}
					finally
					{
						if (graphicsPath != null)
						{
							((IDisposable)graphicsPath).Dispose();
						}
					}
					TextRenderer.DrawText(e.Graphics, obj._0024VB_0024Local_orderBox.Text, obj._0024VB_0024Local_orderBox.Font, new Point(10, 10), obj._0024VB_0024Local_orderBox.ForeColor);
				};
						int num8;
						int num9;
						GroupBox groupBox2;
						unchecked
						{
							num8 = num5 / 3;
							num9 = num5 % 3;
							groupBox2 = obj._0024VB_0024Local_orderBox;
						}
						Point location = new Point(num9 * (num + num3), num8 * (num2 + num4));
						groupBox2.Location = location;
						int num10 = obj._0024VB_0024Local_orderBox.Width;
						Label label2 = new Label();
						DateTime dateTime = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(obj._0024VB_0024Local_row["detailtime"])) ? Convert.ToDateTime(RuntimeHelpers.GetObjectValue(obj._0024VB_0024Local_row["sale_date"])) : Convert.ToDateTime(RuntimeHelpers.GetObjectValue(obj._0024VB_0024Local_row["detailtime"])));
						label2.Text = dateTime.ToString("hh:mm tt");
						label2.Font = new Font("Arial", 9f, FontStyle.Italic);
						label2.ForeColor = Color.White;
						label2.AutoSize = true;
						location = new Point(10, 50);
						label2.Location = location;
						obj._0024VB_0024Local_orderBox.Controls.Add(label2);
						int num11 = num10 - label2.Width - 40;
						string text3 = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(obj._0024VB_0024Local_row["mode"].ToString(), "Fine Dining", TextCompare: false) == 0) ? (obj._0024VB_0024Local_row["TableName"].ToString() + " (" + obj._0024VB_0024Local_row["GroupName"].ToString() + ")") : "");
						Label label3 = new Label();
						label3.Text = text3;
						label3.Font = new Font("Arial", 12f, FontStyle.Bold);
						label3.ForeColor = Color.White;
						label3.AutoSize = true;
						Label label4;
						string mode;
						unchecked
						{
							location = new Point(checked(obj._0024VB_0024Local_orderBox.Width - label3.Width) / 2, 50);
							label3.Location = location;
							obj._0024VB_0024Local_orderBox.Controls.Add(label3);
							label4 = new Label();
							mode = obj._0024VB_0024Local_row["mode"].ToString();
							string shortMode = GetShortMode(mode);
							label4.Text = shortMode;
							label4.Font = new Font("Arial", 11f, FontStyle.Bold);
							label4.ForeColor = Color.White;
							label4.AutoSize = true;
							label4.Width = 35;
						}
						location = new Point(obj._0024VB_0024Local_orderBox.Width - label4.Width - 10, 50);
						label4.Location = location;
						obj._0024VB_0024Local_orderBox.Controls.Add(label4);
						ListBox listBox = new ListBox();
						location = new Point(10, 70);
						listBox.Location = location;
						listBox.Width = num - 20;
						listBox.Height = num2 - 80;
						listBox.ScrollAlwaysVisible = false;
						listBox.HorizontalScrollbar = false;
						listBox.BorderStyle = BorderStyle.FixedSingle;
						listBox.Font = new Font("Arial", 12f, FontStyle.Regular);
						listBox.BackColor = Color.Azure;
						listBox.ForeColor = Color.DarkSlateBlue;
						listBox.DrawMode = DrawMode.OwnerDrawVariable;
						obj._0024VB_0024Local_orderList = listBox;
						obj._0024VB_0024Local_orderBox.Controls.Add(obj._0024VB_0024Local_orderList);
						obj._0024VB_0024Local_orderList.DrawItem += delegate(object sender, DrawItemEventArgs e)
						{
							if (e.Index >= 0)
							{
								string itemText = obj._0024VB_0024Local_orderList.Items[e.Index].ToString();
								e.Graphics.FillRectangle(new SolidBrush(Color.Azure), e.Bounds);
								Rectangle rect = new Rectangle(e.Bounds.X + 5, e.Bounds.Y + 5, e.Bounds.Width - 10, e.Bounds.Height - 10);
								e.Graphics.DrawString(itemText, e.Font, new SolidBrush(Color.DarkSlateBlue), (RectangleF)rect);
								if ((e.State & DrawItemState.Selected) == DrawItemState.Selected)
								{
									e.Graphics.DrawRectangle(Pens.DarkSlateBlue, e.Bounds.Left, e.Bounds.Top, e.Bounds.Width - 1, e.Bounds.Height - 1);
								}
								e.Graphics.DrawLine(Pens.LightGray, e.Bounds.Left, e.Bounds.Bottom - 1, e.Bounds.Right, e.Bounds.Bottom - 1);
								e.DrawFocusRectangle();
							}
						};
						obj._0024VB_0024Local_orderList.MeasureItem += delegate(object sender, MeasureItemEventArgs e)
						{
							string itemText2 = obj._0024VB_0024Local_orderList.Items[e.Index].ToString();
							using (Graphics g = obj._0024VB_0024Local_orderList.CreateGraphics())
							{
								e.ItemHeight = (int)Math.Round((double)g.MeasureString(itemText2, obj._0024VB_0024Local_orderList.Font, obj._0024VB_0024Local_orderList.Width - 20).Height) + 10;
							}
							int textWidth = TextRenderer.MeasureText(itemText2, obj._0024VB_0024Local_orderList.Font).Width;
							if (textWidth > obj._0024VB_0024Local_orderList.HorizontalExtent)
							{
								obj._0024VB_0024Local_orderList.HorizontalExtent = textWidth + 0;
							}
						};
						obj._0024VB_0024Local_printno = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(obj._0024VB_0024Local_row["printno"])) ? 1 : Convert.ToInt32(RuntimeHelpers.GetObjectValue(obj._0024VB_0024Local_row["printno"])));
						string saleId = obj._0024VB_0024Local_row["sale_id"].ToString();
						string shopId = obj._0024VB_0024Local_row["shop_id"].ToString();
						string status = obj._0024VB_0024Local_row["tablestatus"].ToString();
						int pkid = ((!Information.IsDBNull(RuntimeHelpers.GetObjectValue(obj._0024VB_0024Local_row["pk_id"]))) ? Convert.ToInt32(RuntimeHelpers.GetObjectValue(obj._0024VB_0024Local_row["pk_id"])) : 0);
						List<KDSOrderItem> list = ((!InProcessRadioButton.Checked) ? kdsData.GetPreparedOrderItems(saleId, shopId, obj._0024VB_0024Local_printno, label4.Text, pkid, KitchenIDs, DepartmentIds) : kdsData.GetOrderItems(saleId, shopId, obj._0024VB_0024Local_printno, status, KitchenIDs, DepartmentIds, mode));
						foreach (KDSOrderItem item2 in list)
						{
							double num12 = Math.Round(item2.Quantity, global::Utility.Utility.gintAmountRound);
							string text4 = ((num12 != Math.Floor(num12)) ? ((num12 != Math.Round(num12, 1)) ? ((num12 != Math.Round(num12, 2)) ? ((num12 != Math.Round(num12, 3)) ? num12.ToString("0.0000") : num12.ToString("0.000")) : num12.ToString("0.00")) : num12.ToString("0.0")) : num12.ToString("0"));
							string text5 = ((!string.IsNullOrEmpty(item2.Comment)) ? (Environment.NewLine + "  (" + item2.Comment + ")") : "");
							string text6 = ((!string.IsNullOrEmpty(item2.Comment)) ? (Environment.NewLine + "       (" + item2.Comment + ")") : "");
							string item = ((item2.IsRelatedItem != 0) ? ("     - " + text4 + " x " + item2.Name + text6 + " ") : ("- " + text4 + " x " + item2.Name + text5));
							obj._0024VB_0024Local_orderList.Items.Add(item);
						}
						if (InProcessRadioButton.Checked)
						{
							DateTime serverDateTime = CBOCollectionDAL.GetServerDateTime();
							int num13 = (int)Math.Round((serverDateTime - dateTime).TotalSeconds);
							Label label5 = new Label();
							label5.Font = new Font("Arial", 14f, FontStyle.Bold);
							label5.ForeColor = Color.Lime;
							label5.AutoSize = true;
							Label label6 = label5;
							location = new Point((int)Math.Round((double)obj._0024VB_0024Local_orderBox.Width / 2.35), 10);
							label6.Location = location;
							obj._0024VB_0024Local_orderBox.Controls.Add(label5);
							System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();
							timer.Interval = 1000;
							timer.Tick += [SpecialName] [DebuggerStepThrough] (object obj3, EventArgs e4) =>
							{
								((VB_0024AnonymousDelegate_3)([SpecialName] () =>
								{
									num13++;
									unchecked
									{
										int num19 = num13 / 3600;
										int num20 = num13 % 3600 / 60;
										int num21 = num13 % 60;
										if (num19 > 0)
										{
											label5.Text = Conversions.ToString(num19) + " hr " + num20.ToString("D2") + " min ";
										}
										else
										{
											label5.Text = num20.ToString("D2") + " min ";
										}
									}
								}))();
							};
							unchecked
							{
								int num14 = num13 / 3600;
								int num15 = num13 % 3600 / 60;
								int num16 = num13 % 60;
								if (num14 > 0)
								{
									label5.Text = Conversions.ToString(num14) + " hr " + num15.ToString("D2") + " min ";
								}
								else
								{
									label5.Text = num15.ToString("D2") + " min ";
								}
								timer.Start();
							}
						}
						obj._0024VB_0024Local_btnP = new Button();
						obj._0024VB_0024Local_btnP.Text = (InProcessRadioButton.Checked ? "P" : "R");
						obj._0024VB_0024Local_btnP.Width = 40;
						obj._0024VB_0024Local_btnP.Height = 30;
						obj._0024VB_0024Local_btnP.BackColor = Color.LightGreen;
						ToolTip toolTip = new ToolTip();
						toolTip.AutoPopDelay = 5000;
						toolTip.InitialDelay = 200;
						toolTip.ReshowDelay = 100;
						toolTip.ShowAlways = true;
						if (InProcessRadioButton.Checked)
						{
							toolTip.SetToolTip(obj._0024VB_0024Local_btnP, "Prepare");
						}
						else
						{
							toolTip.SetToolTip(obj._0024VB_0024Local_btnP, "Revert Back");
						}
						obj._0024VB_0024Local_btnP.ForeColor = Color.Black;
						obj._0024VB_0024Local_btnP.Font = new Font("Arial", 11f, FontStyle.Bold);
						Button button = obj._0024VB_0024Local_btnP;
						location = new Point(obj._0024VB_0024Local_orderBox.Width - obj._0024VB_0024Local_btnP.Width - 10, 10);
						button.Location = location;
						obj._0024VB_0024Local_btnP.MouseEnter += delegate
						{
							obj._0024VB_0024Local_btnP.BackColor = Color.SeaGreen;
						};
						obj._0024VB_0024Local_btnP.MouseLeave += delegate
						{
							obj._0024VB_0024Local_btnP.BackColor = Color.LightGreen;
						};
						obj._0024VB_0024Local_btnP.Click += delegate
						{
							obj._0024VB_0024Me.UpdateOrderStatus(obj._0024VB_0024Local_row["sale_id"].ToString(), obj._0024VB_0024Local_row["shop_id"].ToString(), Conversions.ToInteger(obj._0024VB_0024Local_row["pk_id"]), obj._0024VB_0024Local_row["mode"].ToString(), obj._0024VB_0024Local_printno, obj._0024VB_0024Local_row["tableStatus"].ToString(), obj._0024VB_0024Local_row["DetailStatus"].ToString());
						};
						obj._0024VB_0024Local_orderBox.Controls.Add(obj._0024VB_0024Local_btnP);
						if (list.Count > 4)
						{
							_Closure_0024__17 obj2 = obj;
							Button button2 = new Button();
							button2.Text = "▼";
							button2.Width = 40;
							button2.Height = 30;
							button2.BackColor = Color.LightGray;
							toolTip1.SetToolTip(button2, "Expand/Collapse");
							button2.ForeColor = Color.Black;
							button2.Font = new Font("Arial", 11f, FontStyle.Bold);
							Button button3 = button2;
							location = new Point(obj._0024VB_0024Local_orderBox.Width - obj._0024VB_0024Local_btnP.Width - button2.Width - 20, 10);
							button3.Location = location;
							int num17 = obj._0024VB_0024Local_orderBox.Height;
							int num18 = Screen.PrimaryScreen.WorkingArea.Height - (Panel1.Height + Panel1.Height + 200);
							Point location2 = obj._0024VB_0024Local_orderBox.Location;
							bool flag = false;
							button2.Click += [SpecialName] (object obj3, EventArgs e4) =>
							{
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button2.Text, "▼", TextCompare: false) == 0)
								{
									obj2._0024VB_0024Local_orderBox.Height = num18;
									button2.Text = "▲";
									obj2._0024VB_0024Local_orderBox.BringToFront();
									if (obj2._0024VB_0024Local_orderBox.Location.Y > 0)
									{
										GroupBox groupBox3 = obj2._0024VB_0024Local_orderBox;
										Point location3 = new Point(obj2._0024VB_0024Local_orderBox.Location.X, 0);
										groupBox3.Location = location3;
									}
									obj2._0024VB_0024Local_orderList.Height += num18 - num17;
									flag = true;
								}
								else
								{
									obj2._0024VB_0024Local_orderBox.SendToBack();
									obj2._0024VB_0024Local_orderBox.Height = num17;
									button2.Text = "▼";
									obj2._0024VB_0024Local_orderBox.Location = location2;
									obj2._0024VB_0024Local_orderList.Height -= num18 - num17;
									flag = false;
								}
							};
							obj._0024VB_0024Local_orderBox.Controls.Add(button2);
						}
						if (list.Count == 0)
						{
							decreament++;
							continue;
						}
						KitchenDisplayScreenBox.Controls.Add(obj._0024VB_0024Local_orderBox);
						num5++;
					}
				}
				finally
				{
					IDisposable disposable = enumerator as IDisposable;
					if (disposable != null)
					{
						disposable.Dispose();
					}
				}
				TotalOrders -= decreament;
				lbldisplaytotalorders.Text = TotalOrders.ToString();
				UpdateOrderRange();
			}
			catch (Exception ex2)
			{
				ProjectData.SetProjectError(ex2);
				Exception ex3 = ex2;
				ModUtlGlobalFunctions.ShowErrorMessage("An error occurred while loading orders: " + ex3.Message);
				ProjectData.ClearProjectError();
			}
		}
	}

	private void CheckForDeletedOrders()
	{
		try
		{
			DataTable deletedOrders = kdsData.GetDeletedOrders(lastQueryTime, selectedMode, oldorders);
			if (deletedOrders.Rows.Count > 0)
			{
				ShowDeletedOrderNotifications(deletedOrders);
				lastQueryTime = CBOCollectionDAL.GetServerDateTime();
			}
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage("An error occurred while checking for deleted orders: " + ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void ShowDeletedOrderNotifications(DataTable deletedOrders)
	{
		try
		{
			lock (this)
			{
				foreach (DataRow row in deletedOrders.Rows)
				{
					ErrorNotificationLabel.Font = new Font("Arial", 16f, FontStyle.Bold);
					ErrorNotificationLabel.ForeColor = Color.White;
					ErrorNotificationLabel.BackColor = Color.Red;
					ErrorNotificationLabel.TextAlign = ContentAlignment.MiddleCenter;
					ErrorNotificationLabel.AutoSize = false;
					ErrorNotificationLabel.Width = 300;
					ErrorNotificationLabel.Height = 50;
					ErrorNotificationLabel.Visible = true;
					ErrorNotificationLabel.BringToFront();
					Label errorNotificationLabel = ErrorNotificationLabel;
					Point location = new Point(checked(Screen.PrimaryScreen.WorkingArea.Width - ErrorNotificationLabel.Width - 20), 35);
					errorNotificationLabel.Location = location;
					ErrorNotificationLabel.BringToFront();
					string text = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["KOT_number"])) ? null : row["KOT_number"].ToString());
					if (string.IsNullOrEmpty(text))
					{
						ErrorNotificationLabel.Text = "Order Deleted!";
					}
					else
					{
						ErrorNotificationLabel.Text = "Order No: " + text + " Deleted!";
					}
					Application.DoEvents();
					Thread.Sleep(3000);
					ErrorNotificationLabel.Visible = false;
					LoadScreen(1, 0);
				}
			}
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage("An error occurred while showing Deleted Order Notifications: " + ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void ShowNewOrderNotifications()
	{
		try
		{
			NewOrderNotificationLabel.Font = new Font("Arial", 16f, FontStyle.Bold);
			NewOrderNotificationLabel.ForeColor = Color.White;
			NewOrderNotificationLabel.BackColor = Color.Green;
			NewOrderNotificationLabel.TextAlign = ContentAlignment.MiddleCenter;
			NewOrderNotificationLabel.AutoSize = false;
			NewOrderNotificationLabel.Width = 300;
			NewOrderNotificationLabel.Height = 50;
			NewOrderNotificationLabel.Visible = true;
			NewOrderNotificationLabel.BringToFront();
			Label newOrderNotificationLabel = NewOrderNotificationLabel;
			Point location = new Point(20, 35);
			newOrderNotificationLabel.Location = location;
			NewOrderNotificationLabel.BringToFront();
			NewOrderNotificationLabel.Text = "New Orders Added!";
			Application.DoEvents();
			Thread.Sleep(3000);
			NewOrderNotificationLabel.Visible = false;
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage("An error occurred while showing new order notifications: " + ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void PopulateKDSModes()
	{
		try
		{
			selectmodes.Items.Clear();
			string cmdText = ((ModUtlVariables.gObjUserInfo.ShopInfo.ShopID != 0) ? "SELECT * FROM tblDefKDS WHERE (@ShopID = 0 OR ShopId = @ShopID) AND (UserId = @UserID OR (NOT Exists(SELECT 1 FROM tblDefKDS WHERE (@ShopID = 0 OR ShopId = @ShopID) AND UserId = @UserID AND IsActive = 1) AND UserId IS NULL)) AND IsActive = 1" : "SELECT * FROM tblDefKDS WHERE (@ShopID = 0 OR ShopId = @ShopID) AND IsActive = 1");
			DataTable dataTable = new DataTable();
			using (SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR))
			{
				using SqlCommand sqlCommand = new SqlCommand(cmdText, sqlConnection);
				sqlCommand.Parameters.AddWithValue("@ShopID", ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
				sqlCommand.Parameters.AddWithValue("@UserID", ModUtlVariables.gObjUserInfo.UserID);
				sqlConnection.Open();
				using SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand);
				sqlDataAdapter.Fill(dataTable);
			}
			DataRow dataRow = dataTable.NewRow();
			if (dataTable.Rows.Count > 0)
			{
				selectmodes.DataSource = dataTable;
				selectmodes.DisplayMember = "KDSName";
				selectmodes.ValueMember = "KDSId";
				int num = Convert.ToInt32(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["KDSId"]));
				if (selectmodes.Items.Count == 1)
				{
					selectmodes.SelectedValue = num;
					selectmodes.Enabled = false;
				}
			}
			else
			{
				oldorders = new DataTable();
				CurrentPage = 1;
				dataRow["KDSId"] = 0;
				dataRow["KDSName"] = "No KDS Found";
				dataTable.Rows.InsertAt(dataRow, 0);
				selectmodes.DataSource = dataTable;
				selectmodes.DisplayMember = "KDSName";
				selectmodes.ValueMember = "KDSId";
			}
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ProjectData.ClearProjectError();
		}
	}

	private string GetShortMode(string mode)
	{
		return mode switch
		{
			"Home Delivery" => "HD", 
			"Quick Serve" => "QS", 
			"Fine Dining" => "FD", 
			"Take Away" => "TA", 
			_ => mode, 
		};
	}

	private void UpdateOrderStatus(string saleId, string shop_id, int pk_id, string mode, int printno, string tablestatus, string detailstatus)
	{
		try
		{
			KDSDAL kDSDAL = new KDSDAL();
			if (InProcessRadioButton.Checked)
			{
				kDSDAL.UpdateOrderStatusAndTimes(saleId, shop_id, pk_id, mode, printno, "Update", tablestatus, "Prepared", "Prepared", detailstatus);
			}
			else
			{
				kDSDAL.UpdateOrderStatusAndTimes(saleId, shop_id, pk_id, mode, printno, "Revert", tablestatus, "KOT", "Billing", detailstatus);
			}
			LoadScreen(CurrentPage, 1);
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage("An error occurred while updating order status: " + ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnNext_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				int num = (int)Math.Round(Math.Ceiling((double)TotalOrders / 6.0));
				if (CurrentPage < num)
				{
					CurrentPage++;
					UpdateOrderRange();
					lblPageNumber.Text = CurrentPage.ToString();
					LoadScreen(CurrentPage, 0);
				}
			}
			catch (Exception ex2)
			{
				ProjectData.SetProjectError(ex2);
				Exception ex3 = ex2;
				ModUtlGlobalFunctions.ShowErrorMessage("An error occurred while navigating to the next page: " + ex3.Message);
				ProjectData.ClearProjectError();
			}
		}
	}

	private void btnPrev_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				if (CurrentPage > 1)
				{
					CurrentPage--;
					UpdateOrderRange();
					lblPageNumber.Text = CurrentPage.ToString();
					LoadScreen(CurrentPage, 0);
				}
			}
			catch (Exception ex2)
			{
				ProjectData.SetProjectError(ex2);
				Exception ex3 = ex2;
				ModUtlGlobalFunctions.ShowErrorMessage("An error occurred while navigating to the previous page: " + ex3.Message);
				ProjectData.ClearProjectError();
			}
		}
	}

	private void UpdateOrderRange()
	{
		checked
		{
			if (TotalOrders > 0)
			{
				if (InProcessRadioButton.Checked)
				{
					int num = (CurrentPage - 1) * 6 + 1;
					int num2 = Math.Min(CurrentPage * 6, TotalOrders);
					lblorderfrom.Text = num.ToString();
					lblorderto.Text = num2.ToString();
				}
				else
				{
					int num3 = (CurrentPage - 1) * 6 + 1;
					int num4 = Math.Min(CurrentPage * 6, TotalOrders);
					lblorderfrom.Text = num3.ToString();
					lblorderto.Text = num4.ToString();
				}
			}
			else
			{
				lblorderfrom.Text = "0";
				lblorderto.Text = "0";
				lbldisplaytotalorders.Text = "0";
			}
		}
	}

	public bool CheckInternetConnectivity()
	{
		bool result;
		try
		{
			Application.DoEvents();
			object obj = new WebClient();
			try
			{
				object objectValue = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(obj, null, "OpenRead", new object[1] { "http://www.google.com" }, null, null, null));
				try
				{
					Application.DoEvents();
					result = true;
				}
				finally
				{
					if (objectValue != null)
					{
						((IDisposable)objectValue).Dispose();
					}
				}
			}
			finally
			{
				if (obj != null)
				{
					((IDisposable)obj).Dispose();
				}
			}
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			result = false;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private void CheckForNewOrders()
	{
		try
		{
			lock (this)
			{
				if (!CheckInternetConnectivity())
				{
					return;
				}
				CheckForDeletedOrders();
				DateTime dateTime = DateTime.Now.AddMinutes(-1.0);
				KDSDAL kDSDAL = new KDSDAL();
				DataTable dataTable = ((!InProcessRadioButton.Checked) ? kDSDAL.GetKDSData(0, 6, selectedMode, isAll: true, "Prepared", "Prepared", "", retrievedUserID, Shopid, KitchenIDs) : kDSDAL.GetKDSData(0, 6, selectedMode, isAll: true, "Billing", "KOT", "Prepared", retrievedUserID, Shopid, KitchenIDs));
				if (dataTable.Rows.Count != oldorders.Rows.Count || !AreDataTablesEqual(oldorders, dataTable))
				{
					SystemSounds.Asterisk.Play();
					if (dataTable.Rows.Count > 6)
					{
						ShowNewOrderNotifications();
					}
					if (oldorders != null)
					{
						oldorders.Clear();
					}
					oldorders = dataTable.Copy();
					lblPageNumber.Text = CurrentPage.ToString();
					LoadScreen(CurrentPage, 0);
				}
			}
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage("An error occurred while checking for new orders: " + ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	private bool AreDataTablesEqual(DataTable dt1, DataTable dt2)
	{
		if ((dt1 == null || dt2 == null || dt1.Rows.Count != dt2.Rows.Count) ? true : false)
		{
			return false;
		}
		checked
		{
			int num = dt1.Rows.Count - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				int num5 = dt1.Columns.Count - 1;
				int num6 = 0;
				while (true)
				{
					int num7 = num6;
					num4 = num5;
					if (num7 > num4)
					{
						break;
					}
					if (!dt1.Rows[num2][num6].Equals(RuntimeHelpers.GetObjectValue(dt2.Rows[num2][num6])))
					{
						return false;
					}
					num6++;
				}
				num2++;
			}
			return true;
		}
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		try
		{
			Close();
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage("An error occurred while closing the form: " + ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmKitchenDisplay_FormClosing(object sender, FormClosingEventArgs e)
	{
		try
		{
			orderCheckTimer.Stop();
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage("An error occurred while stopping the timer: " + ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void notificationLabel_Click(object sender, EventArgs e)
	{
	}

	private void getKdsConfig()
	{
		try
		{
			decreament = 0;
			object obj = Convert.ToInt32(RuntimeHelpers.GetObjectValue(selectmodes.SelectedValue));
			string cmdText = "SELECT * FROM tblDefKDS WHERE KdsId= @KdsId AND IsActive = 1 and (@ShopID = 0 OR ShopId = @ShopID) ";
			DataTable dataTable = new DataTable();
			using (SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR))
			{
				using SqlCommand sqlCommand = new SqlCommand(cmdText, sqlConnection);
				sqlCommand.Parameters.AddWithValue("@ShopID", ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
				sqlCommand.Parameters.AddWithValue("@KdsId", RuntimeHelpers.GetObjectValue(obj));
				sqlConnection.Open();
				using SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand);
				sqlDataAdapter.Fill(dataTable);
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(selectmodes.Text, "No KDS Found", TextCompare: false) == 0)
			{
				oldorders = new DataTable();
				CurrentPage = 1;
			}
			else if (!SearchStatus_1)
			{
				if (dataTable.Rows.Count > 0)
				{
					Shopid = Conversions.ToInteger(dataTable.Rows[0]["ShopId"]);
					retrievedUserID = dataTable.Rows[0]["userid"].ToString();
					selectedMode = dataTable.Rows[0]["RestaurantModes"].ToString();
					KitchenIDs = string.Empty;
					DepartmentIds = dataTable.Rows[0]["DepartmentIds"].ToString();
				}
				else
				{
					Shopid = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
					selectedMode = string.Empty;
					retrievedUserID = Conversions.ToString(ModUtlVariables.gObjUserInfo.UserID);
					KitchenIDs = string.Empty;
					DepartmentIds = string.Empty;
				}
			}
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage("An error occurred while getting kdsConfig " + ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void searchbymodes_Click(object sender, EventArgs e)
	{
		try
		{
			CurrentPage = 1;
			LoadScreen(CurrentPage, 0);
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage("An error occurred while searching by mode: " + ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void lbldisplaytotalorders_Click(object sender, EventArgs e)
	{
	}

	private void lblorderto_Click(object sender, EventArgs e)
	{
	}
}
