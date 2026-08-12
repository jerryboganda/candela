using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmPOSProductCodeHelp : Form
{
	private enum EnumGrdAllRecords
	{
		LineItemId,
		ProductItemID,
		ProductId,
		ProductCode,
		ItemName,
		SizeCode,
		SizeName,
		CombCode,
		CombName,
		RetailPrice
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabControl1")]
	private TabControl _TabControl1;

	[AccessedThroughProperty("TabPage1")]
	private TabPage _TabPage1;

	[AccessedThroughProperty("txtProductCode")]
	private TextBox _txtProductCode;

	[AccessedThroughProperty("txtProductName")]
	private TextBox _txtProductName;

	[AccessedThroughProperty("btnRefresh")]
	private Button _btnRefresh;

	[AccessedThroughProperty("ImageList1")]
	private ImageList _ImageList1;

	[AccessedThroughProperty("btnKeyBoard")]
	private Button _btnKeyBoard;

	[AccessedThroughProperty("grdHelp")]
	private GridEX _grdHelp;

	[AccessedThroughProperty("ToolTip1")]
	private ToolTip _ToolTip1;

	private Process OSK;

	private string FocusPcode;

	private string FocusPName;

	private DataTable objDT;

	public string productCode;

	private bool _ApplyLineItemFilter;

	private ComboBox _FilterByLineItemCombo;

	private Keys _ProductHelpKey;

	private Keys _WhichKeyPressed;

	private string _WhereCriteria;

	private bool _SelectedLineItemChanged;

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

	internal virtual TextBox txtProductCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtProductCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtProductCode_KeyUp;
			EventHandler value3 = txtProductCode_GotFocus;
			KeyEventHandler value4 = txtProductCode_KeyDown;
			if (_txtProductCode != null)
			{
				_txtProductCode.KeyUp -= value2;
				_txtProductCode.GotFocus -= value3;
				_txtProductCode.KeyDown -= value4;
			}
			_txtProductCode = value;
			if (_txtProductCode != null)
			{
				_txtProductCode.KeyUp += value2;
				_txtProductCode.GotFocus += value3;
				_txtProductCode.KeyDown += value4;
			}
		}
	}

	internal virtual TextBox txtProductName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtProductName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtProductName_KeyUp;
			EventHandler value3 = txtProductName_GotFocus;
			KeyEventHandler value4 = txtProductName_KeyDown;
			if (_txtProductName != null)
			{
				_txtProductName.KeyUp -= value2;
				_txtProductName.GotFocus -= value3;
				_txtProductName.KeyDown -= value4;
			}
			_txtProductName = value;
			if (_txtProductName != null)
			{
				_txtProductName.KeyUp += value2;
				_txtProductName.GotFocus += value3;
				_txtProductName.KeyDown += value4;
			}
		}
	}

	internal virtual Button btnRefresh
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnRefresh;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnRefresh_Click;
			if (_btnRefresh != null)
			{
				_btnRefresh.Click -= value2;
			}
			_btnRefresh = value;
			if (_btnRefresh != null)
			{
				_btnRefresh.Click += value2;
			}
		}
	}

	internal virtual ImageList ImageList1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ImageList1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ImageList1 = value;
		}
	}

	internal virtual Button btnKeyBoard
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnKeyBoard;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnKeyBoard_Click;
			if (_btnKeyBoard != null)
			{
				_btnKeyBoard.Click -= value2;
			}
			_btnKeyBoard = value;
			if (_btnKeyBoard != null)
			{
				_btnKeyBoard.Click += value2;
			}
		}
	}

	public virtual GridEX grdHelp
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
			KeyEventHandler value2 = grdHelp_KeyDown;
			EventHandler value3 = grdHelp_SelectionChanged;
			RowActionEventHandler value4 = grdHelp_RowDoubleClick;
			if (_grdHelp != null)
			{
				_grdHelp.KeyDown -= value2;
				_grdHelp.SelectionChanged -= value3;
				_grdHelp.RowDoubleClick -= value4;
			}
			_grdHelp = value;
			if (_grdHelp != null)
			{
				_grdHelp.KeyDown += value2;
				_grdHelp.SelectionChanged += value3;
				_grdHelp.RowDoubleClick += value4;
			}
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

	public bool ApplyLineItemFilter
	{
		get
		{
			return _ApplyLineItemFilter;
		}
		set
		{
			_ApplyLineItemFilter = value;
		}
	}

	public ComboBox FilterByLineItemCombo
	{
		get
		{
			return _FilterByLineItemCombo;
		}
		set
		{
			_FilterByLineItemCombo = value;
		}
	}

	public Keys ProductHelpKey
	{
		get
		{
			return _ProductHelpKey;
		}
		set
		{
			_ProductHelpKey = value;
		}
	}

	public Keys WhichKeyPressed
	{
		get
		{
			return _WhichKeyPressed;
		}
		set
		{
			_WhichKeyPressed = value;
		}
	}

	public string WhereCriteria
	{
		set
		{
			_WhereCriteria = value;
		}
	}

	public bool SelectedLineItemChanged
	{
		get
		{
			return _SelectedLineItemChanged;
		}
		set
		{
			_SelectedLineItemChanged = value;
		}
	}

	[method: DebuggerNonUserCode]
	public event EventHandler ProductSelected;

	public frmPOSProductCodeHelp()
	{
		base.Activated += frmPOSProductCodeHelp_Activated;
		base.FormClosing += frmPOSProductCodeHelp_FormClosing;
		base.KeyDown += frmPOSProductCodeHelp_KeyDown;
		base.Load += frmPOSProductCodeHelp_Load;
		__ENCAddToList(this);
		FocusPcode = string.Empty;
		FocusPName = string.Empty;
		objDT = null;
		productCode = string.Empty;
		_ProductHelpKey = Keys.None;
		_WhereCriteria = "";
		_SelectedLineItemChanged = true;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmPOSProductCodeHelp));
		this.TabControl1 = new System.Windows.Forms.TabControl();
		this.TabPage1 = new System.Windows.Forms.TabPage();
		this.grdHelp = new Janus.Windows.GridEX.GridEX();
		this.btnKeyBoard = new System.Windows.Forms.Button();
		this.btnRefresh = new System.Windows.Forms.Button();
		this.ImageList1 = new System.Windows.Forms.ImageList(this.components);
		this.txtProductName = new System.Windows.Forms.TextBox();
		this.txtProductCode = new System.Windows.Forms.TextBox();
		this.ToolTip1 = new System.Windows.Forms.ToolTip(this.components);
		this.TabControl1.SuspendLayout();
		this.TabPage1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdHelp).BeginInit();
		this.SuspendLayout();
		this.TabControl1.Controls.Add(this.TabPage1);
		this.TabControl1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TabControl tabControl = this.TabControl1;
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
		tabControl.Location = location;
		this.TabControl1.Name = "TabControl1";
		this.TabControl1.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabControl2 = this.TabControl1;
		System.Drawing.Size size = new System.Drawing.Size(713, 476);
		tabControl2.Size = size;
		this.TabControl1.TabIndex = 0;
		this.TabPage1.Controls.Add(this.grdHelp);
		this.TabPage1.Controls.Add(this.btnKeyBoard);
		this.TabPage1.Controls.Add(this.btnRefresh);
		this.TabPage1.Controls.Add(this.txtProductName);
		this.TabPage1.Controls.Add(this.txtProductCode);
		this.TabPage1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TabPage tabPage = this.TabPage1;
		location = new System.Drawing.Point(4, 27);
		tabPage.Location = location;
		this.TabPage1.Name = "TabPage1";
		System.Windows.Forms.TabPage tabPage2 = this.TabPage1;
		System.Windows.Forms.Padding padding = new System.Windows.Forms.Padding(3);
		tabPage2.Padding = padding;
		System.Windows.Forms.TabPage tabPage3 = this.TabPage1;
		size = new System.Drawing.Size(705, 445);
		tabPage3.Size = size;
		this.TabPage1.TabIndex = 0;
		this.TabPage1.Text = "Product Code Help";
		this.TabPage1.UseVisualStyleBackColor = true;
		this.grdHelp.AllowColumnDrag = false;
		this.grdHelp.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdHelp.AlternatingColors = true;
		this.grdHelp.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdHelp.BuiltInTextsData = "<LocalizableData ID=\"LocalizableStrings\" Collection=\"true\"><FilterRowInfoText>Search......</FilterRowInfoText></LocalizableData>";
		this.grdHelp.ControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdHelp.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdHelp.EnterKeyBehavior = Janus.Windows.GridEX.EnterKeyBehavior.None;
		this.grdHelp.FilterMode = Janus.Windows.GridEX.FilterMode.Automatic;
		this.grdHelp.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdHelp.GroupByBoxVisible = false;
		this.grdHelp.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdHelp;
		location = new System.Drawing.Point(6, 58);
		gridEX.Location = location;
		this.grdHelp.Name = "grdHelp";
		this.grdHelp.RecordNavigator = true;
		this.grdHelp.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdHelp;
		size = new System.Drawing.Size(690, 379);
		gridEX2.Size = size;
		this.grdHelp.TabIndex = 15;
		this.grdHelp.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdHelp.TabStop = false;
		this.grdHelp.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2003;
		this.btnKeyBoard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.Button button = this.btnKeyBoard;
		location = new System.Drawing.Point(372, 7);
		button.Location = location;
		this.btnKeyBoard.Name = "btnKeyBoard";
		System.Windows.Forms.Button button2 = this.btnKeyBoard;
		size = new System.Drawing.Size(46, 47);
		button2.Size = size;
		this.btnKeyBoard.TabIndex = 14;
		this.ToolTip1.SetToolTip(this.btnKeyBoard, "Display On Screen Keyboard");
		this.btnKeyBoard.UseVisualStyleBackColor = true;
		this.btnRefresh.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.btnRefresh.ImageIndex = 3;
		this.btnRefresh.ImageList = this.ImageList1;
		System.Windows.Forms.Button button3 = this.btnRefresh;
		location = new System.Drawing.Point(669, 7);
		button3.Location = location;
		this.btnRefresh.Name = "btnRefresh";
		System.Windows.Forms.Button button4 = this.btnRefresh;
		size = new System.Drawing.Size(27, 27);
		button4.Size = size;
		this.btnRefresh.TabIndex = 12;
		this.btnRefresh.TabStop = false;
		this.btnRefresh.Tag = "HideText";
		this.btnRefresh.Text = " ";
		this.ToolTip1.SetToolTip(this.btnRefresh, "Refresh");
		this.btnRefresh.UseVisualStyleBackColor = true;
		this.ImageList1.ImageStream = (System.Windows.Forms.ImageListStreamer)resources.GetObject("ImageList1.ImageStream");
		this.ImageList1.TransparentColor = System.Drawing.Color.Transparent;
		this.ImageList1.Images.SetKeyName(0, "");
		this.ImageList1.Images.SetKeyName(1, "");
		this.ImageList1.Images.SetKeyName(2, "");
		this.ImageList1.Images.SetKeyName(3, "REFRESH.ICO");
		this.txtProductName.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox = this.txtProductName;
		location = new System.Drawing.Point(171, 8);
		textBox.Location = location;
		this.txtProductName.MaxLength = 50;
		this.txtProductName.Name = "txtProductName";
		System.Windows.Forms.TextBox textBox2 = this.txtProductName;
		size = new System.Drawing.Size(161, 31);
		textBox2.Size = size;
		this.txtProductName.TabIndex = 2;
		this.txtProductCode.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox3 = this.txtProductCode;
		location = new System.Drawing.Point(6, 8);
		textBox3.Location = location;
		this.txtProductCode.MaxLength = 50;
		this.txtProductCode.Name = "txtProductCode";
		System.Windows.Forms.TextBox textBox4 = this.txtProductCode;
		size = new System.Drawing.Size(161, 31);
		textBox4.Size = size;
		this.txtProductCode.TabIndex = 1;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.AutoSize = true;
		this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
		size = new System.Drawing.Size(717, 476);
		this.ClientSize = size;
		this.Controls.Add(this.TabControl1);
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmPOSProductCodeHelp";
		this.Text = "Product Code Help";
		this.TabControl1.ResumeLayout(false);
		this.TabPage1.ResumeLayout(false);
		this.TabPage1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdHelp).EndInit();
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		checked
		{
			try
			{
				grdHelp.RootTable.Columns[0].Visible = false;
				grdHelp.RootTable.Columns[1].Visible = false;
				grdHelp.RootTable.Columns[2].Visible = false;
				grdHelp.RootTable.Columns[5].Visible = false;
				grdHelp.RootTable.Columns[7].Visible = false;
				grdHelp.RootTable.Columns[0].FormatString = "";
				grdHelp.RootTable.Columns[1].FormatString = "";
				grdHelp.RootTable.Columns[2].FormatString = "";
				grdHelp.RootTable.Columns[6].FormatString = "";
				grdHelp.RootTable.Columns[8].FormatString = "";
				grdHelp.RootTable.Columns[3].FormatString = "";
				grdHelp.RootTable.Columns[4].FormatString = "";
				grdHelp.RootTable.Columns[9].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdHelp.RootTable.Columns[3].Width = 140;
				grdHelp.RootTable.Columns[4].Width = 260;
				grdHelp.RootTable.Columns[6].Visible = true;
				grdHelp.RootTable.Columns[8].Visible = true;
				grdHelp.RootTable.Columns[6].Width = 80;
				grdHelp.RootTable.Columns[8].Width = 80;
				grdHelp.RootTable.Columns[9].Visible = true;
				grdHelp.RootTable.Columns[9].Width = 93;
				grdHelp.RootTable.Columns[9].TextAlignment = TextAlignment.Far;
				grdHelp.RootTable.Columns[6].Caption = "Size";
				grdHelp.RootTable.Columns[8].Caption = "Color";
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
					if (grdHelp.RootTable.Columns[num2].Visible)
					{
						grdHelp.RootTable.Columns[num2].FilterEditType = FilterEditType.Combo;
					}
					num2++;
				}
				grdHelp.TotalRow = InheritableBoolean.True;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
		}
	}

	private void frmPOSProductCodeHelp_Activated(object sender, EventArgs e)
	{
		try
		{
			Visible = true;
			Application.DoEvents();
			if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Product_Help_Option"), "1", TextCompare: false) == 0)
			{
				txtProductCode.Focus();
			}
			else if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Product_Help_Option"), "2", TextCompare: false) == 0)
			{
				txtProductName.Focus();
			}
			else
			{
				txtProductCode.Focus();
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

	private void frmPOSProductCodeHelp_FormClosing(object sender, FormClosingEventArgs e)
	{
		try
		{
			e.Cancel = true;
			Hide();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void frmPOSProductCodeHelp_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.KeyCode == Keys.Escape)
			{
				Process[] processesByName = Process.GetProcessesByName("osk");
				if (processesByName.Length >= 1)
				{
					processesByName[0].Kill();
					return;
				}
				productCode = string.Empty;
				ProductSelected?.Invoke(null, null);
			}
			else if (e.Control & (e.KeyCode == Keys.R))
			{
				btnRefresh.PerformClick();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void frmPOSProductCodeHelp_Load(object sender, EventArgs e)
	{
		try
		{
			txtProductCode.Font = new Font("Microsoft Sans Serif", 16f);
			txtProductName.Font = new Font("Microsoft Sans Serif", 16f);
			Icon = Icon.FromHandle(((Bitmap)ModUtlVariables.gobjMyImageListForOperationBar.Images["Candela2"]).GetHicon());
			btnKeyBoard.FlatAppearance.BorderSize = 0;
			btnKeyBoard.Image = Image.FromFile(Application.StartupPath + "\\Images\\keyboard icon.png");
			if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Product_Help_Option"), "1", TextCompare: false) == 0)
			{
				txtProductCode.Focus();
			}
			else if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Product_Help_Option"), "2", TextCompare: false) == 0)
			{
				txtProductName.Focus();
			}
			else
			{
				txtProductCode.Focus();
			}
			txtProductCode.SelectAll();
			txtProductName.SelectAll();
			if (_SelectedLineItemChanged)
			{
				txtProductCode.Text = "";
				txtProductName.Text = "";
			}
			_SelectedLineItemChanged = false;
			string text = "";
			if (txtProductCode.Text.Trim().Length > 0)
			{
				text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(text, Interaction.IIf(text.Trim().Length > 0, " AND ", "")), " [Product Code] Like '"), txtProductCode.Text), "%'"));
			}
			if (txtProductName.Text.Trim().Length > 0)
			{
				text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(text, Interaction.IIf(text.Trim().Length > 0, " AND ", "")), " [Product Name] Like '"), txtProductName.Text), "%'"));
			}
			objDT = null;
			objDT = GetProducts();
			grdHelp.DataSource = global::Utility.Utility.GetFilterDataFromDataTable(objDT, text);
			grdHelp.RetrieveStructure();
			ApplyGridSettings();
			Visible = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void txtProductCode_GotFocus(object sender, EventArgs e)
	{
		try
		{
			FocusPcode = "PC";
			FocusPName = string.Empty;
			txtProductCode.SelectAll();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void txtProductCode_KeyDown(object sender, KeyEventArgs e)
	{
		checked
		{
			try
			{
				if (grdHelp.RowCount < 1)
				{
					return;
				}
				if (e.KeyCode == Keys.Return)
				{
					if (grdHelp.RowCount > 0)
					{
						productCode = Conversions.ToString(grdHelp.GetRow().Cells[3].Value);
						ProductSelected?.Invoke(null, null);
					}
				}
				else if (e.KeyCode == Keys.Down)
				{
					if ((grdHelp.Row >= 0) & (grdHelp.Row < grdHelp.RowCount - 1))
					{
						grdHelp.Row += 1;
					}
				}
				else if (e.KeyCode == Keys.Up)
				{
					if (grdHelp.Row > 0)
					{
						grdHelp.Row -= 1;
					}
				}
				else if (e.KeyCode == Keys.Escape)
				{
					Process[] processesByName = Process.GetProcessesByName("osk");
					if (processesByName.Length >= 1)
					{
						processesByName[0].Kill();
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
	}

	private void txtProductName_GotFocus(object sender, EventArgs e)
	{
		try
		{
			FocusPName = "PN";
			FocusPcode = string.Empty;
			txtProductName.SelectAll();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void txtProductName_KeyDown(object sender, KeyEventArgs e)
	{
		checked
		{
			try
			{
				if (grdHelp.RowCount < 1)
				{
					return;
				}
				if (e.KeyCode == Keys.Return)
				{
					if (grdHelp.RowCount > 0)
					{
						productCode = Conversions.ToString(grdHelp.GetRow().Cells[3].Value);
						ProductSelected?.Invoke(null, null);
					}
				}
				else if (e.KeyCode == Keys.Down)
				{
					if ((grdHelp.Row >= 0) & (grdHelp.Row < grdHelp.RowCount - 1))
					{
						grdHelp.Row += 1;
					}
				}
				else if (e.KeyCode == Keys.Up)
				{
					if (grdHelp.Row > 0)
					{
						grdHelp.Row -= 1;
					}
				}
				else if (e.KeyCode == Keys.Escape)
				{
					Process[] processesByName = Process.GetProcessesByName("osk");
					if (processesByName.Length >= 1)
					{
						processesByName[0].Kill();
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
	}

	private void txtProductCode_KeyUp(object sender, KeyEventArgs e)
	{
		try
		{
			if (((e.KeyCode == Keys.OemOpenBrackets) | (e.KeyCode == Keys.OemCloseBrackets)) || ((e.KeyCode == Keys.Down) | (e.KeyCode == Keys.Up) | (e.KeyCode == Keys.F1) | (e.KeyCode == Keys.F5) | (e.KeyCode == Keys.F6) | (e.KeyCode == Keys.F4) | (e.KeyCode == Keys.Return)))
			{
				return;
			}
			ArrayList arrayList = new ArrayList();
			string text = "";
			string text2;
			if (txtProductCode.Text.Trim().Length > 1)
			{
				if (Operators.CompareString(txtProductCode.Text.Trim().Substring(0, 1), "*", TextCompare: false) == 0)
				{
					text2 = ("%" + txtProductCode.Text.Trim().Substring(1).Replace("*", "[*]")).ToString().Replace("'", "''");
					text2 = ("%" + text2.ToString().Trim().Substring(1)
						.Replace("%", "[%]")).ToString().Replace("'", "''");
				}
				else
				{
					text2 = (txtProductCode.Text.Trim().Substring(0, 1) + txtProductCode.Text.Trim().Substring(1).Replace("*", "[*]")).ToString().Replace("'", "''");
					text2 = (txtProductCode.Text.Trim().Substring(0, 1) + text2.ToString().Trim().Substring(1)
						.Replace("%", "[%]")).ToString().Replace("'", "''");
				}
			}
			else
			{
				text2 = txtProductCode.Text.Trim().Replace("'", "''");
			}
			if (text2.ToString().Trim().Length >= 1)
			{
				grdHelp.DataSource = global::Utility.Utility.GetFilterDataFromDataTable(objDT, "([Product ID] <> 0 AND [Product Code] like '" + text2 + "%')", "[Product Code]");
			}
			else
			{
				grdHelp.DataSource = objDT;
			}
			DataTable dataTable = null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void txtProductName_KeyUp(object sender, KeyEventArgs e)
	{
		try
		{
			if (((e.KeyCode == Keys.OemOpenBrackets) | (e.KeyCode == Keys.OemCloseBrackets)) || ((e.KeyCode == Keys.Down) | (e.KeyCode == Keys.Up) | (e.KeyCode == Keys.F1) | (e.KeyCode == Keys.F5) | (e.KeyCode == Keys.F6) | (e.KeyCode == Keys.F4) | (e.KeyCode == Keys.Return)))
			{
				return;
			}
			string text = "";
			string text2;
			if (txtProductName.Text.Trim().Length > 1)
			{
				if (Operators.CompareString(txtProductName.Text.Trim().Substring(0, 1), "*", TextCompare: false) == 0)
				{
					text2 = "%" + txtProductName.Text.Trim().Substring(1).Replace("*", "[*]");
					text2 = ("%" + text2.ToString().Trim().Substring(1)
						.Replace("%", "[%]")).ToString().Replace("'", "''");
				}
				else
				{
					text2 = txtProductName.Text.Trim().Substring(0, 1) + txtProductName.Text.Trim().Substring(1).Replace("*", "[*]");
					text2 = (txtProductName.Text.Trim().Substring(0, 1) + text2.ToString().Trim().Substring(1)
						.Replace("%", "[%]")).ToString().Replace("'", "''");
				}
			}
			else
			{
				text2 = txtProductName.Text.Trim().Replace("'", "''");
			}
			if (text2.ToString().Trim().Length < 1)
			{
				grdHelp.DataSource = objDT;
			}
			else
			{
				grdHelp.DataSource = global::Utility.Utility.GetFilterDataFromDataTable(objDT, "([Product ID] <> 0 AND [Product Name] like '" + text2 + "%')", "[Product Name]");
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

	private void grdHelp_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.KeyCode == Keys.Return)
			{
				if (grdHelp.RecordCount > 0)
				{
					productCode = Conversions.ToString(grdHelp.GetRow().Cells[3].Value);
					ProductSelected?.Invoke(null, null);
				}
			}
			else if (e.KeyCode == Keys.Escape)
			{
				Process[] processesByName = Process.GetProcessesByName("osk");
				if (processesByName.Length >= 1)
				{
					processesByName[0].Kill();
					return;
				}
				productCode = string.Empty;
				ProductSelected?.Invoke(null, null);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void grdHelp_RowDoubleClick(object sender, RowActionEventArgs e)
	{
		try
		{
			if (grdHelp.RecordCount > 0)
			{
				productCode = Conversions.ToString(grdHelp.GetRow().Cells[3].Value);
				ProductSelected?.Invoke(null, null);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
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

	private DataTable GetProducts()
	{
		SqlDataAdapter sqlDataAdapter = default(SqlDataAdapter);
		try
		{
			string text = "0";
			if ((Operators.CompareString(ModUtlVariables.gObjUserInfo.GroupInfo.GroupType.ToString(), "1", TextCompare: false) != 0 && Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version", SQLHelper.CON_STR), "f"), "3", TextCompare: false) == 0) ? true : false)
			{
				string commandText = "select config_value from tblShopConfiguration where config_name = 'Shop_Line_Items' and shop_id = " + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
				text = Conversions.ToString(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
			}
			string selectCommandText = (((Operators.CompareString(text, "0", TextCompare: false) == 0) | (text == null)) ? ((Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Product_Help_Option"), "1", TextCompare: false) == 0) ? "select tblDefProducts.line_item_id,tblProductItem.Product_Item_ID, tblDefProducts.product_id as [Product ID], CASE WHEN IsNull(IsAssortmentEnabled, 0) = 0 THEN  tblDefProducts.Product_number  ELSE  tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code END AS [Product Code],tblDefProducts.item_name as [Product Name], tblDefSizes.field_code AS SizeCode, tblDefSizes.field_name AS SizeName,tblDefCombinitions.field_code AS CombinitionCode, tblDefCombinitions.field_name AS CombinitionName,tblDefProductPrice.product_price [Retail Price] from tblDefLineItems   INNER JOIN  tblDefProducts  ON tblDefLineItems.line_item_id = tblDefProducts.line_item_id INNER JOIN  tblProductItem ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN  tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id  INNER JOIN  tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id INNER JOIN tblDefProductPrice ON tblDefProductPrice.product_item_id = tblProductItem.Product_Item_ID WHERE 1=1 and tblDefProducts.status <> 0 and tblDefProductPrice.End_Date is null ORDER BY CASE WHEN IsNull(IsAssortmentEnabled, 0) = 0 THEN  tblDefProducts.Product_number  ELSE  tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code END" : ((Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Product_Help_Option"), "2", TextCompare: false) != 0) ? "select tblDefProducts.line_item_id,tblProductItem.Product_Item_ID, tblDefProducts.product_id as [Product ID], CASE WHEN IsNull(IsAssortmentEnabled, 0) = 0 THEN  tblDefProducts.Product_number  ELSE  tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code END AS [Product Code],tblDefProducts.item_name as [Product Name], tblDefSizes.field_code AS SizeCode, tblDefSizes.field_name AS SizeName,tblDefCombinitions.field_code AS CombinitionCode, tblDefCombinitions.field_name AS CombinitionName,tblDefProductPrice.product_price [Retail Price] from tblDefLineItems   INNER JOIN  tblDefProducts  ON tblDefLineItems.line_item_id = tblDefProducts.line_item_id INNER JOIN  tblProductItem ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN  tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id  INNER JOIN  tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id INNER JOIN tblDefProductPrice ON tblDefProductPrice.product_item_id = tblProductItem.Product_Item_ID WHERE 1=1 and tblDefProducts.status <> 0 and tblDefProductPrice.End_Date is null ORDER BY CASE WHEN IsNull(IsAssortmentEnabled, 0) = 0 THEN  tblDefProducts.Product_number  ELSE  tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code END" : "select tblDefProducts.line_item_id,tblProductItem.Product_Item_ID, tblDefProducts.product_id as [Product ID], CASE WHEN IsNull(IsAssortmentEnabled, 0) = 0 THEN  tblDefProducts.Product_number  ELSE  tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code END AS [Product Code],tblDefProducts.item_name as [Product Name], tblDefSizes.field_code AS SizeCode, tblDefSizes.field_name AS SizeName,tblDefCombinitions.field_code AS CombinitionCode, tblDefCombinitions.field_name AS CombinitionName,tblDefProductPrice.product_price [Retail Price] from tblDefLineItems   INNER JOIN  tblDefProducts  ON tblDefLineItems.line_item_id = tblDefProducts.line_item_id INNER JOIN  tblProductItem ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN  tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id  INNER JOIN  tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id INNER JOIN tblDefProductPrice ON tblDefProductPrice.product_item_id = tblProductItem.Product_Item_ID WHERE 1=1 and tblDefProducts.status <> 0 and tblDefProductPrice.End_Date is null ORDER BY tblDefProducts.item_name")) : ((Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Product_Help_Option"), "1", TextCompare: false) == 0) ? Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("select tblDefProducts.line_item_id,tblProductItem.Product_Item_ID, tblDefProducts.product_id as [Product ID], CASE WHEN IsNull(IsAssortmentEnabled, 0) = 0 THEN  tblDefProducts.Product_number  ELSE  tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code END AS [Product Code],tblDefProducts.item_name as [Product Name], tblDefSizes.field_code AS SizeCode, tblDefSizes.field_name AS SizeName,tblDefCombinitions.field_code AS CombinitionCode, tblDefCombinitions.field_name AS CombinitionName,tblDefProductPrice.product_price [Retail Price] from tblDefLineItems   INNER JOIN  tblDefProducts  ON tblDefLineItems.line_item_id = tblDefProducts.line_item_id INNER JOIN  tblProductItem ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN  tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id  INNER JOIN  tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id INNER JOIN tblDefProductPrice ON tblDefProductPrice.product_item_id = tblProductItem.Product_Item_ID WHERE 1=1 and tblDefProducts.status <> 0 and tblDefProducts.line_item_id in (", Interaction.IIf(Information.IsNothing(text) | Information.IsDBNull(text), 0, text)), ") and tblDefProductPrice.End_Date is null ORDER BY CASE WHEN IsNull(IsAssortmentEnabled, 0) = 0 THEN  tblDefProducts.Product_number  ELSE  tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code END")) : ((Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Product_Help_Option"), "2", TextCompare: false) != 0) ? Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("select tblDefProducts.line_item_id,tblProductItem.Product_Item_ID, tblDefProducts.product_id as [Product ID], CASE WHEN IsNull(IsAssortmentEnabled, 0) = 0 THEN  tblDefProducts.Product_number  ELSE  tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code END AS [Product Code],tblDefProducts.item_name as [Product Name], tblDefSizes.field_code AS SizeCode, tblDefSizes.field_name AS SizeName,tblDefCombinitions.field_code AS CombinitionCode, tblDefCombinitions.field_name AS CombinitionName,tblDefProductPrice.product_price [Retail Price] from tblDefLineItems   INNER JOIN  tblDefProducts  ON tblDefLineItems.line_item_id = tblDefProducts.line_item_id INNER JOIN  tblProductItem ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN  tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id  INNER JOIN  tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id INNER JOIN tblDefProductPrice ON tblDefProductPrice.product_item_id = tblProductItem.Product_Item_ID WHERE 1=1 and tblDefProducts.status <> 0 and tblDefProducts.line_item_id in (", Interaction.IIf(Information.IsNothing(text) | Information.IsDBNull(text), 0, text)), ") and tblDefProductPrice.End_Date is null ORDER BY CASE WHEN IsNull(IsAssortmentEnabled, 0) = 0 THEN  tblDefProducts.Product_number  ELSE  tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code END")) : Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("select tblDefProducts.line_item_id,tblProductItem.Product_Item_ID, tblDefProducts.product_id as [Product ID], CASE WHEN IsNull(IsAssortmentEnabled, 0) = 0 THEN  tblDefProducts.Product_number  ELSE  tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code END AS [Product Code],tblDefProducts.item_name as [Product Name], tblDefSizes.field_code AS SizeCode, tblDefSizes.field_name AS SizeName,tblDefCombinitions.field_code AS CombinitionCode, tblDefCombinitions.field_name AS CombinitionName,tblDefProductPrice.product_price [Retail Price] from tblDefLineItems   INNER JOIN  tblDefProducts  ON tblDefLineItems.line_item_id = tblDefProducts.line_item_id INNER JOIN  tblProductItem ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN  tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id  INNER JOIN  tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id INNER JOIN tblDefProductPrice ON tblDefProductPrice.product_item_id = tblProductItem.Product_Item_ID WHERE 1=1 and tblDefProducts.status <> 0 and tblDefProducts.line_item_id in (", Interaction.IIf(Information.IsNothing(text) | Information.IsDBNull(text), 0, text)), ") and tblDefProductPrice.End_Date is null ORDER BY tblDefProducts.item_name")))));
			sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("POSProducts");
			sqlDataAdapter.Fill(dataTable);
			return dataTable;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
			sqlDataAdapter.Dispose();
		}
	}

	private void btnRefresh_Click(object sender, EventArgs e)
	{
		try
		{
			FocusPcode = string.Empty;
			FocusPName = string.Empty;
			frmProgressBar_Dynamic frmProgressBar_Dynamic2 = (frmProgressBar_Dynamic)global::Utility.Utility.ShowProgressBar_Dynamic(Name, 15, "Refreshing product data...");
			frmProgressBar_Dynamic2.PB.Increment(1);
			Application.DoEvents();
			frmProgressBar_Dynamic2.PB.Increment(1);
			Application.DoEvents();
			txtProductCode.Text = "";
			txtProductName.Text = "";
			Application.DoEvents();
			frmProgressBar_Dynamic2.PB.Increment(1);
			Application.DoEvents();
			frmProgressBar_Dynamic2.PB.Increment(1);
			objDT = null;
			objDT = GetProducts();
			Application.DoEvents();
			Application.DoEvents();
			frmProgressBar_Dynamic2.PB.Increment(1);
			Application.DoEvents();
			frmProgressBar_Dynamic2.PB.Increment(1);
			grdHelp.DataSource = objDT;
			grdHelp.RetrieveStructure();
			ApplyGridSettings();
			txtProductCode.Focus();
			frmProgressBar_Dynamic2.Close();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void btnKeyBoard_Click(object sender, EventArgs e)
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
			if (((object)FocusPcode != string.Empty) & ((object)FocusPName == string.Empty))
			{
				txtProductCode.Focus();
			}
			else if (((object)FocusPName != string.Empty) & ((object)FocusPcode == string.Empty))
			{
				txtProductName.Focus();
			}
			else if (((object)FocusPcode == string.Empty && (object)FocusPName == string.Empty) ? true : false)
			{
				txtProductCode.Focus();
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
