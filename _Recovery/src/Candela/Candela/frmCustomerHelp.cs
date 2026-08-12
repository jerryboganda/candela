using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Candela.My.Resources;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmCustomerHelp : Form
{
	public enum EnumGridHelp
	{
		CustomerID = 0,
		ShopID = 1,
		CustomerNo = 2,
		CustomerName = 3,
		CustomerSecurityCode = 4,
		CustomerCreditLimit = 5,
		AllowCredit = 6,
		DiscountPercentage = 7,
		MobilePhone = 8,
		CustomerTypeID = 9,
		EndDate = 10,
		CardCashDiscount = 11,
		CardPoints = 12,
		OnePointValue = 13,
		PinCode = 14,
		MinPointForRedemption = 15,
		CardStatus = 16,
		AlternateCardNo = 17,
		AllowCreditOnAllShops = 18,
		IsSecurityOn = 19,
		CustomerAddress = 20,
		DefaultBranch = 22,
		MobileNetwork = 23,
		CustomerCNIC = 24,
		Email = 27
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabControl1")]
	private TabControl _TabControl1;

	[AccessedThroughProperty("TabPage1")]
	private TabPage _TabPage1;

	[AccessedThroughProperty("txtCustomerName")]
	private TextBox _txtCustomerName;

	[AccessedThroughProperty("txtCurstomerCode")]
	private TextBox _txtCurstomerCode;

	[AccessedThroughProperty("grdHelp")]
	private GridEX _grdHelp;

	[AccessedThroughProperty("btnSearch")]
	private Button _btnSearch;

	[AccessedThroughProperty("txtPhone")]
	private TextBox _txtPhone;

	[AccessedThroughProperty("btnExitHelp")]
	private Button _btnExitHelp;

	[AccessedThroughProperty("btnOSK")]
	private Button _btnOSK;

	[AccessedThroughProperty("btnAdjust")]
	private Button _btnAdjust;

	private string strTotalRecords;

	private string DynamicWhereClause;

	private bool _FirstCall;

	private DataTable _GrdData;

	private bool _ApplySecurity;

	private Process OSK;

	private string currentfocusMainScreen;

	private int _FilterByShopID;

	private bool _ShowOnlyCreditCustomers;

	private bool _IsHomeDelivery;

	private int _Mobile_Network;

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

	internal virtual TextBox txtCustomerName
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
			EventHandler value2 = txtCustomerName_Enter;
			KeyEventHandler value3 = txtAcName_KeyUp;
			KeyEventHandler value4 = txtCustomerName_KeyDown;
			if (_txtCustomerName != null)
			{
				_txtCustomerName.Enter -= value2;
				_txtCustomerName.KeyUp -= value3;
				_txtCustomerName.KeyDown -= value4;
			}
			_txtCustomerName = value;
			if (_txtCustomerName != null)
			{
				_txtCustomerName.Enter += value2;
				_txtCustomerName.KeyUp += value3;
				_txtCustomerName.KeyDown += value4;
			}
		}
	}

	internal virtual TextBox txtCurstomerCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCurstomerCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtAcCode_KeyUp;
			EventHandler value3 = txtCurstomerCode_Enter;
			KeyEventHandler value4 = txtCustomerCode_KeyDown;
			if (_txtCurstomerCode != null)
			{
				_txtCurstomerCode.KeyUp -= value2;
				_txtCurstomerCode.Enter -= value3;
				_txtCurstomerCode.KeyDown -= value4;
			}
			_txtCurstomerCode = value;
			if (_txtCurstomerCode != null)
			{
				_txtCurstomerCode.KeyUp += value2;
				_txtCurstomerCode.Enter += value3;
				_txtCurstomerCode.KeyDown += value4;
			}
		}
	}

	internal virtual GridEX grdHelp
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdHelp;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			ColumnActionEventHandler value2 = grdHelp_ColumnButtonClick;
			EventHandler value3 = grdHelp_SelectionChanged;
			KeyEventHandler value4 = grdHelp_KeyUp;
			EventHandler value5 = grdHelp_DoubleClick;
			if (_grdHelp != null)
			{
				_grdHelp.ColumnButtonClick -= value2;
				_grdHelp.SelectionChanged -= value3;
				_grdHelp.KeyUp -= value4;
				_grdHelp.DoubleClick -= value5;
			}
			_grdHelp = value;
			if (_grdHelp != null)
			{
				_grdHelp.ColumnButtonClick += value2;
				_grdHelp.SelectionChanged += value3;
				_grdHelp.KeyUp += value4;
				_grdHelp.DoubleClick += value5;
			}
		}
	}

	internal virtual Button btnSearch
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSearch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSearch_Click;
			if (_btnSearch != null)
			{
				_btnSearch.Click -= value2;
			}
			_btnSearch = value;
			if (_btnSearch != null)
			{
				_btnSearch.Click += value2;
			}
		}
	}

	internal virtual TextBox txtPhone
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPhone;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtPhone_Enter;
			if (_txtPhone != null)
			{
				_txtPhone.Enter -= value2;
			}
			_txtPhone = value;
			if (_txtPhone != null)
			{
				_txtPhone.Enter += value2;
			}
		}
	}

	internal virtual Button btnExitHelp
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnExitHelp;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnExitHelp_Click;
			if (_btnExitHelp != null)
			{
				_btnExitHelp.Click -= value2;
			}
			_btnExitHelp = value;
			if (_btnExitHelp != null)
			{
				_btnExitHelp.Click += value2;
			}
		}
	}

	internal virtual Button btnOSK
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnOSK;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnOSK_Click;
			if (_btnOSK != null)
			{
				_btnOSK.Click -= value2;
			}
			_btnOSK = value;
			if (_btnOSK != null)
			{
				_btnOSK.Click += value2;
			}
		}
	}

	internal virtual Button btnAdjust
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnAdjust;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnAdjust_Click;
			if (_btnAdjust != null)
			{
				_btnAdjust.Click -= value2;
			}
			_btnAdjust = value;
			if (_btnAdjust != null)
			{
				_btnAdjust.Click += value2;
			}
		}
	}

	public bool FirstCall
	{
		get
		{
			return _FirstCall;
		}
		set
		{
			_FirstCall = value;
		}
	}

	public DataTable GrdData
	{
		get
		{
			return _GrdData;
		}
		set
		{
			_GrdData = value;
		}
	}

	public bool ApplySecurity
	{
		get
		{
			return _ApplySecurity;
		}
		set
		{
			_ApplySecurity = value;
		}
	}

	public int FilterByShopID
	{
		get
		{
			return _FilterByShopID;
		}
		set
		{
			_FilterByShopID = value;
		}
	}

	public bool ShowOnlyCreditCustomers
	{
		get
		{
			return _ShowOnlyCreditCustomers;
		}
		set
		{
			_ShowOnlyCreditCustomers = value;
		}
	}

	public bool IsHomeDelivery
	{
		get
		{
			return _IsHomeDelivery;
		}
		set
		{
			_IsHomeDelivery = value;
		}
	}

	public int Mobile_Network
	{
		get
		{
			return _Mobile_Network;
		}
		set
		{
			_Mobile_Network = value;
		}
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
		if ((disposing && components != null) ? true : false)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	[System.Diagnostics.DebuggerStepThrough]
	private void InitializeComponent()
	{
		Janus.Windows.GridEX.GridEXLayout gridEXLayout = new Janus.Windows.GridEX.GridEXLayout();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmCustomerHelp));
		this.TabControl1 = new System.Windows.Forms.TabControl();
		this.TabPage1 = new System.Windows.Forms.TabPage();
		this.btnAdjust = new System.Windows.Forms.Button();
		this.btnExitHelp = new System.Windows.Forms.Button();
		this.btnOSK = new System.Windows.Forms.Button();
		this.btnSearch = new System.Windows.Forms.Button();
		this.txtPhone = new System.Windows.Forms.TextBox();
		this.txtCustomerName = new System.Windows.Forms.TextBox();
		this.txtCurstomerCode = new System.Windows.Forms.TextBox();
		this.grdHelp = new Janus.Windows.GridEX.GridEX();
		this.TabControl1.SuspendLayout();
		this.TabPage1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdHelp).BeginInit();
		this.SuspendLayout();
		this.TabControl1.Controls.Add(this.TabPage1);
		this.TabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
		System.Windows.Forms.TabControl tabControl = this.TabControl1;
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
		tabControl.Location = location;
		this.TabControl1.Name = "TabControl1";
		this.TabControl1.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabControl2 = this.TabControl1;
		System.Drawing.Size size = new System.Drawing.Size(841, 510);
		tabControl2.Size = size;
		this.TabControl1.TabIndex = 1;
		this.TabControl1.TabStop = false;
		this.TabPage1.Controls.Add(this.btnAdjust);
		this.TabPage1.Controls.Add(this.btnExitHelp);
		this.TabPage1.Controls.Add(this.btnOSK);
		this.TabPage1.Controls.Add(this.btnSearch);
		this.TabPage1.Controls.Add(this.txtPhone);
		this.TabPage1.Controls.Add(this.txtCustomerName);
		this.TabPage1.Controls.Add(this.txtCurstomerCode);
		this.TabPage1.Controls.Add(this.grdHelp);
		System.Windows.Forms.TabPage tabPage = this.TabPage1;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.TabPage1.Name = "TabPage1";
		System.Windows.Forms.TabPage tabPage2 = this.TabPage1;
		System.Windows.Forms.Padding padding = new System.Windows.Forms.Padding(3);
		tabPage2.Padding = padding;
		System.Windows.Forms.TabPage tabPage3 = this.TabPage1;
		size = new System.Drawing.Size(833, 484);
		tabPage3.Size = size;
		this.TabPage1.TabIndex = 0;
		this.TabPage1.Text = "Customer Help";
		this.TabPage1.UseVisualStyleBackColor = true;
		this.btnAdjust.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.btnAdjust.Image = Candela.My.Resources.Resources.Adjust;
		System.Windows.Forms.Button button = this.btnAdjust;
		location = new System.Drawing.Point(637, 6);
		button.Location = location;
		this.btnAdjust.Name = "btnAdjust";
		System.Windows.Forms.Button button2 = this.btnAdjust;
		size = new System.Drawing.Size(40, 38);
		button2.Size = size;
		this.btnAdjust.TabIndex = 14;
		this.btnAdjust.TabStop = false;
		this.btnAdjust.Tag = "HideText";
		this.btnAdjust.Text = " ";
		this.btnAdjust.UseVisualStyleBackColor = true;
		this.btnExitHelp.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button3 = this.btnExitHelp;
		location = new System.Drawing.Point(784, 6);
		button3.Location = location;
		this.btnExitHelp.Name = "btnExitHelp";
		System.Windows.Forms.Button button4 = this.btnExitHelp;
		size = new System.Drawing.Size(40, 38);
		button4.Size = size;
		this.btnExitHelp.TabIndex = 13;
		this.btnExitHelp.UseVisualStyleBackColor = true;
		this.btnOSK.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button5 = this.btnOSK;
		location = new System.Drawing.Point(683, 6);
		button5.Location = location;
		this.btnOSK.Name = "btnOSK";
		System.Windows.Forms.Button button6 = this.btnOSK;
		size = new System.Drawing.Size(96, 38);
		button6.Size = size;
		this.btnOSK.TabIndex = 12;
		this.btnOSK.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button7 = this.btnSearch;
		location = new System.Drawing.Point(564, 6);
		button7.Location = location;
		this.btnSearch.Name = "btnSearch";
		System.Windows.Forms.Button button8 = this.btnSearch;
		size = new System.Drawing.Size(67, 38);
		button8.Size = size;
		this.btnSearch.TabIndex = 4;
		this.btnSearch.Text = "&Search";
		this.btnSearch.UseVisualStyleBackColor = true;
		this.btnSearch.Visible = false;
		System.Windows.Forms.TextBox textBox = this.txtPhone;
		location = new System.Drawing.Point(410, 11);
		textBox.Location = location;
		this.txtPhone.MaxLength = 20;
		this.txtPhone.Name = "txtPhone";
		System.Windows.Forms.TextBox textBox2 = this.txtPhone;
		size = new System.Drawing.Size(148, 20);
		textBox2.Size = size;
		this.txtPhone.TabIndex = 3;
		this.txtPhone.Visible = false;
		System.Windows.Forms.TextBox textBox3 = this.txtCustomerName;
		location = new System.Drawing.Point(158, 11);
		textBox3.Location = location;
		this.txtCustomerName.MaxLength = 50;
		this.txtCustomerName.Name = "txtCustomerName";
		System.Windows.Forms.TextBox textBox4 = this.txtCustomerName;
		size = new System.Drawing.Size(246, 20);
		textBox4.Size = size;
		this.txtCustomerName.TabIndex = 1;
		System.Windows.Forms.TextBox textBox5 = this.txtCurstomerCode;
		location = new System.Drawing.Point(4, 11);
		textBox5.Location = location;
		this.txtCurstomerCode.MaxLength = 20;
		this.txtCurstomerCode.Name = "txtCurstomerCode";
		System.Windows.Forms.TextBox textBox6 = this.txtCurstomerCode;
		size = new System.Drawing.Size(148, 20);
		textBox6.Size = size;
		this.txtCurstomerCode.TabIndex = 0;
		this.grdHelp.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdHelp.AlternatingColors = true;
		gridEXLayout.LayoutString = resources.GetString("grdHelp_DesignTimeLayout.LayoutString");
		this.grdHelp.DesignTimeLayout = gridEXLayout;
		this.grdHelp.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdHelp.EnterKeyBehavior = Janus.Windows.GridEX.EnterKeyBehavior.None;
		this.grdHelp.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdHelp.GroupByBoxVisible = false;
		this.grdHelp.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdHelp;
		location = new System.Drawing.Point(4, 56);
		gridEX.Location = location;
		this.grdHelp.Name = "grdHelp";
		this.grdHelp.RecordNavigator = true;
		this.grdHelp.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.Default;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdHelp;
		size = new System.Drawing.Size(827, 425);
		gridEX2.Size = size;
		this.grdHelp.TabIndex = 2;
		this.grdHelp.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdHelp.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2003;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(841, 510);
		this.ClientSize = size;
		this.Controls.Add(this.TabControl1);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmCustomerHelp";
		this.ShowInTaskbar = false;
		this.Text = "Customer Help";
		this.TabControl1.ResumeLayout(false);
		this.TabPage1.ResumeLayout(false);
		this.TabPage1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdHelp).EndInit();
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			if (grdHelp.RootTable.Columns.Contains("Load"))
			{
				grdHelp.RootTable.Columns.Remove("Load");
			}
			grdHelp.AutomaticSort = false;
			grdHelp.RootTable.Columns[0].Visible = false;
			grdHelp.RootTable.Columns[1].Visible = false;
			grdHelp.RootTable.Columns[4].Visible = false;
			grdHelp.RootTable.Columns[5].Visible = false;
			grdHelp.RootTable.Columns[6].Visible = false;
			grdHelp.RootTable.Columns[7].Visible = false;
			grdHelp.RootTable.Columns[8].Visible = false;
			grdHelp.RootTable.Columns[9].Visible = false;
			grdHelp.RootTable.Columns[10].Visible = false;
			grdHelp.RootTable.Columns[20].Visible = false;
			grdHelp.RootTable.Columns[12].Visible = false;
			grdHelp.RootTable.Columns[11].Visible = false;
			grdHelp.RootTable.Columns[13].Visible = false;
			grdHelp.RootTable.Columns[14].Visible = false;
			grdHelp.RootTable.Columns[15].Visible = false;
			grdHelp.RootTable.Columns[16].Visible = false;
			grdHelp.RootTable.Columns[17].Visible = true;
			grdHelp.RootTable.Columns[17].Caption = "Alternate Card No.";
			grdHelp.RootTable.Columns[18].Visible = false;
			grdHelp.RootTable.Columns[19].Visible = false;
			grdHelp.RootTable.Columns[2].Width = 125;
			grdHelp.RootTable.Columns[3].Width = 230;
			grdHelp.RootTable.Columns[0].FormatString = "";
			grdHelp.RootTable.Columns[1].FormatString = "";
			grdHelp.RootTable.Columns[4].FormatString = "";
			grdHelp.RootTable.Columns[5].FormatString = "";
			grdHelp.RootTable.Columns[6].FormatString = "";
			grdHelp.RootTable.Columns[7].FormatString = "";
			grdHelp.RootTable.Columns[10].FormatString = Conversions.ToString(global::Utility.Utility.gstrDisplayDateFormat);
			if (global::Utility.Utility.blnIsLoyaltyClubOn)
			{
				grdHelp.RootTable.Columns[11].FormatString = "";
				grdHelp.RootTable.Columns[12].FormatString = "";
				grdHelp.RootTable.Columns[13].FormatString = "";
				grdHelp.RootTable.Columns[14].FormatString = "";
				grdHelp.RootTable.Columns[15].FormatString = "";
				grdHelp.RootTable.Columns[16].FormatString = "";
				grdHelp.RootTable.Columns[17].FormatString = "";
			}
			grdHelp.RootTable.Columns[18].FormatString = "";
			grdHelp.TotalRow = InheritableBoolean.True;
			grdHelp.RootTable.Columns[22].Visible = false;
			grdHelp.RootTable.Columns[23].Visible = false;
			grdHelp.RootTable.Columns[24].Visible = true;
			grdHelp.RootTable.Columns[8].Caption = "Mobile No.";
			grdHelp.RootTable.Columns[27].Visible = false;
			grdHelp.RootTable.Columns[25].Visible = false;
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, grdHelp.Name, grdHelp);
			grdHelp.RootTable.Columns.Add("Load", ColumnType.Text);
			grdHelp.RootTable.Columns["Load"].Selectable = true;
			grdHelp.RootTable.Columns["Load"].ButtonStyle = ButtonStyle.ButtonCell;
			grdHelp.RootTable.Columns["Load"].ButtonDisplayMode = CellButtonDisplayMode.Always;
			grdHelp.RootTable.Columns["Load"].ButtonText = "Load";
			grdHelp.RootTable.Columns["Load"].Visible = true;
			grdHelp.RootTable.Columns["Load"].Width = 120;
			grdHelp.Font = new Font("Microsoft Sans Serif", 12f, FontStyle.Regular, GraphicsUnit.Point, 0);
			grdHelp.RootTable.RowHeight = 40;
			grdHelp.HeaderFormatStyle.FontSize = 13f;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public frmCustomerHelp()
	{
		base.Activated += frmCustomerHelp_Activated;
		base.FormClosing += frmCustomerHelp_FormClosing;
		base.KeyDown += frmCustomerHelp_KeyDown;
		base.Load += frmCustomerHelp_Load;
		__ENCAddToList(this);
		strTotalRecords = string.Empty;
		DynamicWhereClause = string.Empty;
		_FirstCall = false;
		_ApplySecurity = false;
		currentfocusMainScreen = string.Empty;
		_IsHomeDelivery = false;
		_Mobile_Network = 0;
		InitializeComponent();
	}

	private void frmCustomerHelp_Activated(object sender, EventArgs e)
	{
		Visible = true;
	}

	private void frmCustomerHelp_FormClosing(object sender, FormClosingEventArgs e)
	{
		e.Cancel = true;
		Hide();
	}

	private void frmCustomerHelp_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.KeyCode == Keys.Escape)
			{
				if (OSK == null)
				{
					Close();
				}
				else if (!OSK.HasExited)
				{
					OSK.Kill();
				}
				else
				{
					Close();
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void frmCustomerHelp_Load(object sender, EventArgs e)
	{
		try
		{
			Icon = Icon.FromHandle(((Bitmap)ModUtlVariables.gobjMyImageListForOperationBar.Images["Candela2"]).GetHicon());
			txtCurstomerCode.Font = new Font("Microsoft Sans Serif", 17f, FontStyle.Regular, GraphicsUnit.Point, 0);
			txtCustomerName.Font = new Font("Microsoft Sans Serif", 17f, FontStyle.Regular, GraphicsUnit.Point, 0);
			txtPhone.Font = new Font("Microsoft Sans Serif", 17f, FontStyle.Regular, GraphicsUnit.Point, 0);
			btnExitHelp.Image = Image.FromFile(Application.StartupPath + "\\Images\\exit_popups.jpg");
			btnOSK.BackgroundImage = Image.FromFile(Application.StartupPath + "\\Images\\keyboard.jpg");
			btnOSK.BackgroundImageLayout = ImageLayout.Stretch;
			if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ExcludeCustomerCollection").ToUpper(), "TRUE", TextCompare: false) == 0)
			{
				txtCurstomerCode.KeyDown -= txtCustomerCode_KeyDown;
				txtCurstomerCode.KeyUp -= txtAcCode_KeyUp;
				txtCustomerName.KeyDown -= txtCustomerName_KeyDown;
				txtCustomerName.KeyUp -= txtAcName_KeyUp;
				txtPhone.Visible = true;
				btnSearch.Visible = true;
				if (_ApplySecurity)
				{
					DynamicWhereClause = Conversions.ToString(Operators.ConcatenateObject(" isnull(tblDefMemberTypes.IsSecurityOn,0) = 'False' ", Interaction.IIf(_FilterByShopID > 0, Operators.ConcatenateObject(" AND tblMemberInfo.shop_id =" + Conversions.ToString(_FilterByShopID), Interaction.IIf(_ShowOnlyCreditCustomers, " AND tblMemberInfo.allow_credit= 1", "")), RuntimeHelpers.GetObjectValue(Interaction.IIf(_ShowOnlyCreditCustomers, " tblMemberInfo.allow_credit= True", "")))));
				}
				else
				{
					DynamicWhereClause = Conversions.ToString(Interaction.IIf(_FilterByShopID > 0, Operators.ConcatenateObject(" tblMemberInfo.shop_id =" + Conversions.ToString(_FilterByShopID), Interaction.IIf(_ShowOnlyCreditCustomers, " AND tblMemberInfo.allow_credit= 1", "")), RuntimeHelpers.GetObjectValue(Interaction.IIf(_ShowOnlyCreditCustomers, " tblMemberInfo.allow_credit= True", ""))));
				}
				if (IsHomeDelivery)
				{
					if (DynamicWhereClause.Length == 0)
					{
						DynamicWhereClause = " isnull(tblMemberInfo.DefaultBranch,0) > 0 ";
					}
					else
					{
						DynamicWhereClause += " AND isnull(tblMemberInfo.DefaultBranch,0) > 0 ";
					}
				}
				return;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		if (!FirstCall)
		{
			FirstCall = true;
			grdHelp.TotalRow = InheritableBoolean.False;
			txtCurstomerCode.Text = "";
			txtCustomerName.Text = "";
			grdHelp.DataSource = null;
			grdHelp.ClearStructure();
			grdHelp.Refresh();
			DataTable objDataTable = (DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.FetchCustomersList.ToString()];
			string empty = string.Empty;
			empty = ((!_ApplySecurity) ? Conversions.ToString(Interaction.IIf(_FilterByShopID > 0, Operators.ConcatenateObject(" [Shop ID] =" + Conversions.ToString(_FilterByShopID), Interaction.IIf(_ShowOnlyCreditCustomers, " AND [Allow Credit]= 1", "")), RuntimeHelpers.GetObjectValue(Interaction.IIf(_ShowOnlyCreditCustomers, " [Allow Credit]= True", "")))) : Conversions.ToString(Operators.ConcatenateObject(" IsSecurityOn = False", Interaction.IIf(_FilterByShopID > 0, Operators.ConcatenateObject(" AND [Shop ID] =" + Conversions.ToString(_FilterByShopID), Interaction.IIf(_ShowOnlyCreditCustomers, " AND [Allow Credit]= 1", "")), RuntimeHelpers.GetObjectValue(Interaction.IIf(_ShowOnlyCreditCustomers, " [Allow Credit]= True", ""))))));
			if (IsHomeDelivery)
			{
				empty = ((empty.Length != 0) ? (empty + " AND isnull([Default Branch],0) > 0 ") : " isnull([Default Branch],0) > 0 ");
			}
			GrdData = global::Utility.Utility.GetFilterDataFromDataTable(objDataTable, empty).ToTable();
			grdHelp.DataSource = GrdData;
			grdHelp.RetrieveStructure();
			ApplyGridSettings();
			objDataTable = null;
		}
		else
		{
			txtCurstomerCode.Text = "";
			txtCustomerName.Text = "";
			grdHelp.DataSource = RuntimeHelpers.GetObjectValue(Interaction.IIf(IsHomeDelivery, global::Utility.Utility.GetFilterDataFromDataTable(GrdData, "isnull([Default Branch],0) > 0").ToTable(), GrdData));
			grdHelp.RetrieveStructure();
			ApplyGridSettings();
		}
	}

	private void txtCustomerCode_KeyDown(object sender, KeyEventArgs e)
	{
		if (grdHelp.RowCount < 1)
		{
			return;
		}
		checked
		{
			if (e.KeyCode == Keys.Escape)
			{
				Tag = null;
			}
			else if (e.KeyCode == Keys.Return)
			{
				Tag = grdHelp.GetRow();
				Close();
			}
			else if (e.KeyCode == Keys.Down)
			{
				if ((grdHelp.Row >= 0) & (grdHelp.Row < grdHelp.RowCount - 1))
				{
					grdHelp.Row += 1;
				}
				txtCurstomerCode.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdHelp.GetValue(2).ToString()), "", grdHelp.GetValue(2).ToString()));
				txtCustomerName.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdHelp.GetValue(3).ToString()), "", grdHelp.GetValue(3).ToString()));
			}
			else if (e.KeyCode == Keys.Up)
			{
				if (grdHelp.Row > 0)
				{
					grdHelp.Row -= 1;
				}
				txtCurstomerCode.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdHelp.GetValue(2).ToString()), "", grdHelp.GetValue(2).ToString()));
				txtCustomerName.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdHelp.GetValue(3).ToString()), "", grdHelp.GetValue(3).ToString()));
			}
		}
	}

	private void txtCustomerName_KeyDown(object sender, KeyEventArgs e)
	{
		if (grdHelp.RowCount < 1)
		{
			return;
		}
		checked
		{
			if (e.KeyCode == Keys.Escape)
			{
				Tag = null;
				Close();
			}
			else if (e.KeyCode == Keys.Return)
			{
				Tag = grdHelp.GetRow();
				Close();
			}
			else if (e.KeyCode == Keys.Down)
			{
				if ((grdHelp.Row >= 0) & (grdHelp.Row < grdHelp.RowCount - 1))
				{
					grdHelp.Row += 1;
				}
				txtCurstomerCode.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdHelp.GetValue(2).ToString()), "", grdHelp.GetValue(2).ToString()));
				txtCustomerName.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdHelp.GetValue(3).ToString()), "", grdHelp.GetValue(3).ToString()));
			}
			else if (e.KeyCode == Keys.Up)
			{
				if (grdHelp.Row > 0)
				{
					grdHelp.Row -= 1;
				}
				txtCurstomerCode.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdHelp.GetValue(2).ToString()), "", grdHelp.GetValue(2).ToString()));
				txtCustomerName.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdHelp.GetValue(3).ToString()), "", grdHelp.GetValue(3).ToString()));
			}
		}
	}

	private void grdHelp_ColumnButtonClick(object sender, ColumnActionEventArgs e)
	{
		try
		{
			grdHelp_DoubleClick(null, null);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void grdHelp_DoubleClick(object sender, EventArgs e)
	{
		if (grdHelp.RecordCount == 0)
		{
			return;
		}
		if (grdHelp.RecordCount > 0)
		{
			if (grdHelp.GetRow().RowType == RowType.FilterRow)
			{
				grdHelp.Row = 0;
			}
			if (grdHelp.GetRow().RowType == RowType.Record)
			{
				Tag = grdHelp.GetRow();
				Close();
			}
		}
		else
		{
			Close();
		}
	}

	private void grdHelp_KeyUp(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Tag = null;
			Close();
		}
		else
		{
			if (e.KeyCode != Keys.Return)
			{
				return;
			}
			if (grdHelp.RecordCount > 0)
			{
				if (grdHelp.GetRow().RowType == RowType.FilterRow)
				{
					grdHelp.Row = 0;
				}
				Tag = grdHelp.GetRow();
				Close();
			}
			else
			{
				Close();
			}
		}
	}

	private void txtAcCode_KeyUp(object sender, KeyEventArgs e)
	{
		try
		{
			if ((e.KeyCode == Keys.Down) | (e.KeyCode == Keys.Up))
			{
				return;
			}
			if (txtCurstomerCode.Text.Trim().Length > 1)
			{
				string text;
				if (Operators.CompareString(txtCurstomerCode.Text.Trim().Substring(0, 1), "*", TextCompare: false) == 0)
				{
					text = ("%" + txtCurstomerCode.Text.Trim().Substring(1).Replace("*", "[*]")).ToString().Replace("'", "''");
					text = ("%" + text.ToString().Trim().Substring(1)
						.Replace("%", "[%]")).ToString().Replace("'", "''");
				}
				else
				{
					text = (txtCurstomerCode.Text.Trim().Substring(0, 1) + txtCurstomerCode.Text.Trim().Substring(1).Replace("*", "[*]")).ToString().Replace("'", "''");
					text = (txtCurstomerCode.Text.Trim().Substring(0, 1) + text.ToString().Trim().Substring(1)
						.Replace("%", "[%]")).ToString().Replace("'", "''");
				}
				string empty = string.Empty;
				DataView dataSource = ((!_ApplySecurity) ? global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.FetchCustomersList.ToString()], Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat("  [Customer No] like '" + text, "%'"), Interaction.IIf(_FilterByShopID > 0, " AND [Shop ID] =" + Conversions.ToString(_FilterByShopID), "")), Interaction.IIf(_ShowOnlyCreditCustomers, " AND [Allow Credit]= 1", "")))) : global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.FetchCustomersList.ToString()], Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat("  IsSecurityOn = False and [Customer No] like '" + text, "%'"), Interaction.IIf(_FilterByShopID > 0, " AND [Shop ID] =" + Conversions.ToString(_FilterByShopID), "")), Interaction.IIf(_ShowOnlyCreditCustomers, " AND [Allow Credit]= 1", "")))));
				grdHelp.DataSource = dataSource;
				dataSource = null;
			}
			else
			{
				string text = txtCurstomerCode.Text.Trim().Replace("'", "''");
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void txtAcName_KeyUp(object sender, KeyEventArgs e)
	{
		try
		{
			if ((e.KeyCode == Keys.Down) | (e.KeyCode == Keys.Up))
			{
				return;
			}
			string text;
			if (txtCustomerName.Text.Trim().Length > 1)
			{
				if (Operators.CompareString(txtCustomerName.Text.Trim().Substring(0, 1), "*", TextCompare: false) == 0)
				{
					text = ("%" + txtCustomerName.Text.Trim().Substring(1).Replace("*", "[*]")).ToString().Replace("'", "''");
					text = ("%" + text.ToString().Trim().Substring(1)
						.Replace("%", "[%]")).ToString().Replace("'", "''");
				}
				else
				{
					text = (txtCustomerName.Text.Trim().Substring(0, 1) + txtCustomerName.Text.Trim().Substring(1).Replace("*", "[*]")).ToString().Replace("'", "''");
					text = (txtCustomerName.Text.Trim().Substring(0, 1) + text.ToString().Trim().Substring(1)
						.Replace("%", "[%]")).ToString().Replace("'", "''");
				}
			}
			else
			{
				text = txtCustomerName.Text.Trim().Replace("'", "''");
			}
			string empty = string.Empty;
			DataView dataSource = ((!_ApplySecurity) ? global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.FetchCustomersList.ToString()], Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat(" [Customer Name] like '" + text, "%'"), Interaction.IIf(_FilterByShopID > 0, " AND [Shop ID] =" + Conversions.ToString(_FilterByShopID), "")), Interaction.IIf(_ShowOnlyCreditCustomers, " AND [Allow Credit]= 1", "")))) : global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.FetchCustomersList.ToString()], Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat(" IsSecurityOn = False AND [Customer Name] like '" + text, "%'"), Interaction.IIf(_FilterByShopID > 0, " AND [Shop ID] =" + Conversions.ToString(_FilterByShopID), "")), Interaction.IIf(_ShowOnlyCreditCustomers, " AND [Allow Credit]= 1", "")))));
			grdHelp.DataSource = dataSource;
			dataSource = null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void grdHelp_SelectionChanged(object sender, EventArgs e)
	{
		try
		{
			if (grdHelp.RowCount > 0 && grdHelp.GetRow().RowType == RowType.TotalRow)
			{
				grdHelp.MoveLast();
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

	private void btnSearch_Click(object sender, EventArgs e)
	{
		try
		{
			if ((Operators.CompareString(txtCustomerName.Text.Trim(), string.Empty, TextCompare: false) == 0 && Operators.CompareString(txtCurstomerCode.Text.Trim(), string.Empty, TextCompare: false) == 0 && Operators.CompareString(txtPhone.Text.Trim(), string.Empty, TextCompare: false) == 0) ? true : false)
			{
				ModUtlGlobalFunctions.ShowValidationMessage("Provide some filter criteria.");
				return;
			}
			string text = string.Empty;
			if (txtCurstomerCode.Text.Trim().Length > 0)
			{
				text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Interaction.IIf(DynamicWhereClause.Length == 0, "", " and"), " RIGHT('000' + tblDefShops.ShopMembershipCode, 3) + '-' + RIGHT('000000' + CONVERT(varchar(6), tblMemberInfo.member_no), 6) "), "+ '-' + RIGHT('0' + CONVERT(varchar(2), tblMemberInfo.card_duplicate_no), 2)  like '%"), txtCurstomerCode.Text.Trim().Replace("'", "''")), "%'"));
			}
			string text2 = string.Empty;
			if (txtCustomerName.Text.Trim().Length > 0)
			{
				text2 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Interaction.IIf((DynamicWhereClause.Length == 0 && text.Length == 0) ? true : false, "", " and"), "  tblMemberInfo.member_name  like '%"), txtCustomerName.Text.Trim().Replace("'", "''")), "%'"));
			}
			string text3 = string.Empty;
			if (txtPhone.Text.Trim().Length > 0)
			{
				text3 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Interaction.IIf((DynamicWhereClause.Length == 0 && text.Length == 0 && text2.Length == 0) ? true : false, "", " and"), " tblMemberInfo.phone_Mobile  like '%"), txtPhone.Text.Trim().Replace("'", "''")), "%'"));
			}
			DataView defaultView = new CustomerDAL().PopulateCustomerList(ModUtlVariables.gObjUserInfo, DynamicWhereClause + text + text2 + text3).DefaultView;
			grdHelp.DataSource = defaultView;
			grdHelp.RetrieveStructure();
			ApplyGridSettings();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnExitHelp_Click(object sender, EventArgs e)
	{
		try
		{
			Close();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnOSK_Click(object sender, EventArgs e)
	{
		try
		{
			object obj = "C:\\Windows\\WinSxS\\amd64_microsoft-windows-osk_31bf3856ad364e35_10.0.15063.0_none_bbd0aca592bd6ae9\\osk.exe";
			object obj2 = "C:\\windows\\system32\\osk.exe";
			if (!File.Exists(Conversions.ToString(obj)))
			{
				obj = "C:\\Windows\\winsxs\\amd64_microsoft-windows-osk_31bf3856ad364e35_6.1.7600.16385_none_06b1c513739fb828\\osk.exe";
				if (!File.Exists(Conversions.ToString(obj)))
				{
					obj = "C:\\windows\\system32\\osk.exe";
				}
			}
			object objectValue = RuntimeHelpers.GetObjectValue(Environment.Is64BitOperatingSystem ? obj : obj2);
			Type typeFromHandle = typeof(Process);
			object[] array = new object[1] { RuntimeHelpers.GetObjectValue(objectValue) };
			bool[] array2 = new bool[1] { true };
			object obj3 = NewLateBinding.LateGet(null, typeFromHandle, "Start", array, null, null, array2);
			if (array2[0])
			{
				objectValue = RuntimeHelpers.GetObjectValue(array[0]);
			}
			OSK = (Process)obj3;
			if (Operators.CompareString(currentfocusMainScreen, "txtCurstomerCode", TextCompare: false) == 0)
			{
				txtCurstomerCode.Focus();
			}
			else if (Operators.CompareString(currentfocusMainScreen, "txtCustomerName", TextCompare: false) == 0)
			{
				txtCustomerName.Focus();
			}
			else if (Operators.CompareString(currentfocusMainScreen, "txtPhone", TextCompare: false) == 0)
			{
				txtPhone.Focus();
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

	private void txtCurstomerCode_Enter(object sender, EventArgs e)
	{
		try
		{
			currentfocusMainScreen = "txtCurstomerCode";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void txtCustomerName_Enter(object sender, EventArgs e)
	{
		try
		{
			currentfocusMainScreen = "txtCustomerName";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void txtPhone_Enter(object sender, EventArgs e)
	{
		try
		{
			currentfocusMainScreen = "txtPhone";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnAdjust_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				frmProgressBar_Dynamic frmProgressBar_Dynamic2 = (frmProgressBar_Dynamic)global::Utility.Utility.ShowProgressBar_Dynamic(Name, grdHelp.RootTable.Columns.Count, "Adjusting Columns...");
				int num = grdHelp.RootTable.Columns.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					Application.DoEvents();
					frmProgressBar_Dynamic2.PB.Increment(1);
					Application.DoEvents();
					grdHelp.RootTable.Columns[num2].AutoSize();
					Application.DoEvents();
					num2++;
				}
				frmProgressBar_Dynamic2.Close();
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
}
