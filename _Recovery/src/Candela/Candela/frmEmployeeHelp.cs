using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmEmployeeHelp : Form
{
	public enum EnumGridHelp
	{
		EmployeeID,
		ShopID,
		EmployeeCode,
		EmployeeName,
		EmployeeType,
		Salary,
		StartDdate,
		EndDate,
		IsSalePerson,
		SortOrder,
		IsReadOnly
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabControl1")]
	private TabControl _TabControl1;

	[AccessedThroughProperty("TabPage1")]
	private TabPage _TabPage1;

	[AccessedThroughProperty("txtEmployeeName")]
	private TextBox _txtEmployeeName;

	[AccessedThroughProperty("txtEmployeeCode")]
	private TextBox _txtEmployeeCode;

	[AccessedThroughProperty("grdHelp")]
	private GridEX _grdHelp;

	[AccessedThroughProperty("btnExitHelp")]
	private Button _btnExitHelp;

	[AccessedThroughProperty("btnOSK")]
	private Button _btnOSK;

	private int _FilterByShopID;

	private bool _ShowSalesPersonOnly;

	private Process OSK;

	private string currentfocusMainScreen;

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

	internal virtual TextBox txtEmployeeName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtEmployeeName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtCustomerName_KeyDown;
			KeyEventHandler value3 = txtAcName_KeyUp;
			EventHandler value4 = txtEmployeeName_Enter;
			if (_txtEmployeeName != null)
			{
				_txtEmployeeName.KeyDown -= value2;
				_txtEmployeeName.KeyUp -= value3;
				_txtEmployeeName.Enter -= value4;
			}
			_txtEmployeeName = value;
			if (_txtEmployeeName != null)
			{
				_txtEmployeeName.KeyDown += value2;
				_txtEmployeeName.KeyUp += value3;
				_txtEmployeeName.Enter += value4;
			}
		}
	}

	internal virtual TextBox txtEmployeeCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtEmployeeCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtEmployeeCode_Enter;
			KeyEventHandler value3 = txtAcCode_KeyUp;
			KeyEventHandler value4 = txtCustomerCode_KeyDown;
			if (_txtEmployeeCode != null)
			{
				_txtEmployeeCode.Enter -= value2;
				_txtEmployeeCode.KeyUp -= value3;
				_txtEmployeeCode.KeyDown -= value4;
			}
			_txtEmployeeCode = value;
			if (_txtEmployeeCode != null)
			{
				_txtEmployeeCode.Enter += value2;
				_txtEmployeeCode.KeyUp += value3;
				_txtEmployeeCode.KeyDown += value4;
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

	public bool ShowSalesPersonOnly
	{
		get
		{
			return _ShowSalesPersonOnly;
		}
		set
		{
			_ShowSalesPersonOnly = value;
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
		Janus.Windows.GridEX.GridEXLayout gridEXLayout = new Janus.Windows.GridEX.GridEXLayout();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmEmployeeHelp));
		this.TabControl1 = new System.Windows.Forms.TabControl();
		this.TabPage1 = new System.Windows.Forms.TabPage();
		this.btnExitHelp = new System.Windows.Forms.Button();
		this.btnOSK = new System.Windows.Forms.Button();
		this.txtEmployeeName = new System.Windows.Forms.TextBox();
		this.txtEmployeeCode = new System.Windows.Forms.TextBox();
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
		System.Drawing.Size size = new System.Drawing.Size(612, 377);
		tabControl2.Size = size;
		this.TabControl1.TabIndex = 2;
		this.TabControl1.TabStop = false;
		this.TabPage1.Controls.Add(this.btnExitHelp);
		this.TabPage1.Controls.Add(this.btnOSK);
		this.TabPage1.Controls.Add(this.txtEmployeeName);
		this.TabPage1.Controls.Add(this.txtEmployeeCode);
		this.TabPage1.Controls.Add(this.grdHelp);
		System.Windows.Forms.TabPage tabPage = this.TabPage1;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.TabPage1.Name = "TabPage1";
		System.Windows.Forms.TabPage tabPage2 = this.TabPage1;
		System.Windows.Forms.Padding padding = new System.Windows.Forms.Padding(3);
		tabPage2.Padding = padding;
		System.Windows.Forms.TabPage tabPage3 = this.TabPage1;
		size = new System.Drawing.Size(604, 351);
		tabPage3.Size = size;
		this.TabPage1.TabIndex = 0;
		this.TabPage1.Text = "Employee Help";
		this.TabPage1.UseVisualStyleBackColor = true;
		this.btnExitHelp.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button = this.btnExitHelp;
		location = new System.Drawing.Point(558, 11);
		button.Location = location;
		this.btnExitHelp.Name = "btnExitHelp";
		System.Windows.Forms.Button button2 = this.btnExitHelp;
		size = new System.Drawing.Size(40, 38);
		button2.Size = size;
		this.btnExitHelp.TabIndex = 15;
		this.btnExitHelp.UseVisualStyleBackColor = true;
		this.btnOSK.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button3 = this.btnOSK;
		location = new System.Drawing.Point(442, 11);
		button3.Location = location;
		this.btnOSK.Name = "btnOSK";
		System.Windows.Forms.Button button4 = this.btnOSK;
		size = new System.Drawing.Size(111, 38);
		button4.Size = size;
		this.btnOSK.TabIndex = 14;
		this.btnOSK.UseVisualStyleBackColor = true;
		this.txtEmployeeName.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.TextBox textBox = this.txtEmployeeName;
		location = new System.Drawing.Point(161, 11);
		textBox.Location = location;
		this.txtEmployeeName.MaxLength = 50;
		this.txtEmployeeName.Name = "txtEmployeeName";
		System.Windows.Forms.TextBox textBox2 = this.txtEmployeeName;
		size = new System.Drawing.Size(271, 20);
		textBox2.Size = size;
		this.txtEmployeeName.TabIndex = 1;
		System.Windows.Forms.TextBox textBox3 = this.txtEmployeeCode;
		location = new System.Drawing.Point(4, 11);
		textBox3.Location = location;
		this.txtEmployeeCode.MaxLength = 20;
		this.txtEmployeeCode.Name = "txtEmployeeCode";
		System.Windows.Forms.TextBox textBox4 = this.txtEmployeeCode;
		size = new System.Drawing.Size(148, 20);
		textBox4.Size = size;
		this.txtEmployeeCode.TabIndex = 0;
		this.grdHelp.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdHelp.AlternatingColors = true;
		gridEXLayout.LayoutString = resources.GetString("grdHelp_DesignTimeLayout.LayoutString");
		this.grdHelp.DesignTimeLayout = gridEXLayout;
		this.grdHelp.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdHelp.EnterKeyBehavior = Janus.Windows.GridEX.EnterKeyBehavior.None;
		this.grdHelp.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdHelp.GroupByBoxVisible = false;
		this.grdHelp.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdHelp;
		location = new System.Drawing.Point(4, 55);
		gridEX.Location = location;
		this.grdHelp.Name = "grdHelp";
		this.grdHelp.RecordNavigator = true;
		this.grdHelp.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.Default;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdHelp;
		size = new System.Drawing.Size(594, 288);
		gridEX2.Size = size;
		this.grdHelp.TabIndex = 2;
		this.grdHelp.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdHelp.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2003;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.AutoSize = true;
		size = new System.Drawing.Size(612, 377);
		this.ClientSize = size;
		this.Controls.Add(this.TabControl1);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmEmployeeHelp";
		this.Text = "Employee Help";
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
			grdHelp.RootTable.Columns[0].FormatString = "";
			grdHelp.RootTable.Columns[1].FormatString = "";
			grdHelp.RootTable.Columns[2].FormatString = "";
			grdHelp.RootTable.Columns[4].FormatString = "";
			grdHelp.RootTable.Columns[5].FormatString = "";
			grdHelp.TotalRow = InheritableBoolean.True;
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
			grdHelp.RootTable.Columns[3].Width = 270;
			grdHelp.RootTable.Columns[2].Width = 200;
			grdHelp.RootTable.Columns[3].Caption = "Store Employee Name";
			grdHelp.RootTable.Columns[2].Caption = "Store Employee Code";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public frmEmployeeHelp()
	{
		base.KeyDown += frmEmployeeHelp_KeyDown;
		base.Load += frmEmployeeHelp_Load;
		__ENCAddToList(this);
		_ShowSalesPersonOnly = false;
		currentfocusMainScreen = string.Empty;
		InitializeComponent();
	}

	private void frmEmployeeHelp_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (OSK != null)
			{
				if ((!OSK.HasExited && e.KeyCode == Keys.Escape) ? true : false)
				{
					try
					{
						OSK.Kill();
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						ProjectData.ClearProjectError();
					}
				}
				OSK.Close();
				OSK = null;
			}
			else if (e.KeyCode == Keys.Escape)
			{
				Close();
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ProjectData.ClearProjectError();
		}
	}

	private void frmEmployeeHelp_Load(object sender, EventArgs e)
	{
		try
		{
			Icon = Icon.FromHandle(((Bitmap)ModUtlVariables.gobjMyImageListForOperationBar.Images["Candela2"]).GetHicon());
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		txtEmployeeCode.Font = new Font("Microsoft Sans Serif", 17f, FontStyle.Regular, GraphicsUnit.Point, 0);
		txtEmployeeName.Font = new Font("Microsoft Sans Serif", 17f, FontStyle.Regular, GraphicsUnit.Point, 0);
		btnExitHelp.Image = Image.FromFile(Application.StartupPath + "\\Images\\exit_popups.jpg");
		btnOSK.BackgroundImage = Image.FromFile(Application.StartupPath + "\\Images\\keyboard.jpg");
		btnOSK.BackgroundImageLayout = ImageLayout.Stretch;
		Text = "Employee Help";
		DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLanguageBasedControlList.ToString()], "[Form ID] in (  '9999' ) AND [Control Name] Like  'frmEmployeeHelp%'");
		checked
		{
			if (filterDataFromDataTable != null && filterDataFromDataTable.Count != 0)
			{
				int num = filterDataFromDataTable.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					foreach (Control control in Controls)
					{
						string[] array = (string[])NewLateBinding.LateGet(filterDataFromDataTable[num2][filterDataFromDataTable.Table.Columns["Control Name"].ColumnName], null, "Split", new object[1] { "." }, null, null, null);
						if (Operators.CompareString(Name, array[1], TextCompare: false) == 0)
						{
							Text = Conversions.ToString(filterDataFromDataTable[num2][filterDataFromDataTable.Table.Columns[global::Utility.Utility.gstrSystemLanguage].ColumnName]);
							break;
						}
					}
					num2++;
				}
			}
			grdHelp.TotalRow = InheritableBoolean.False;
			txtEmployeeCode.Text = "";
			txtEmployeeName.Text = "";
			grdHelp.DataSource = null;
			grdHelp.Refresh();
			DataTable dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetShopEmployeeList.ToString()]).Copy();
			if (Operators.ConditionalCompareObjectEqual(dataTable.Rows[0]["Shop Employee Name"], ModUtlVariables.gstrComboZeroIndexString, TextCompare: false))
			{
				dataTable.Rows[0].Delete();
				dataTable.AcceptChanges();
			}
			DataView filterDataFromDataTable2 = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, Conversions.ToString(Interaction.IIf(_FilterByShopID > 0, Operators.ConcatenateObject("[Shop ID] =" + Conversions.ToString(_FilterByShopID), Interaction.IIf(_ShowSalesPersonOnly, " AND [Is Sales Person]= '1'", "")), "")));
			grdHelp.DataSource = filterDataFromDataTable2;
			ApplyGridSettings();
			dataTable = null;
		}
	}

	private void txtEmployeeCode_Enter(object sender, EventArgs e)
	{
		try
		{
			currentfocusMainScreen = "txtEmployeeCode";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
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
			if (e.KeyCode == Keys.Return)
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
				txtEmployeeCode.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdHelp.GetValue(2).ToString()), "", grdHelp.GetValue(2).ToString()));
				txtEmployeeName.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdHelp.GetValue(3).ToString()), "", grdHelp.GetValue(3).ToString()));
			}
			else if (e.KeyCode == Keys.Up)
			{
				if (grdHelp.Row > 0)
				{
					grdHelp.Row -= 1;
				}
				txtEmployeeCode.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdHelp.GetValue(2).ToString()), "", grdHelp.GetValue(2).ToString()));
				txtEmployeeName.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdHelp.GetValue(3).ToString()), "", grdHelp.GetValue(3).ToString()));
			}
		}
	}

	private void txtEmployeeName_Enter(object sender, EventArgs e)
	{
		try
		{
			currentfocusMainScreen = "txtEmployeeName";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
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
			if (e.KeyCode == Keys.Return)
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
				txtEmployeeCode.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdHelp.GetValue(2).ToString()), "", grdHelp.GetValue(2).ToString()));
				txtEmployeeName.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdHelp.GetValue(3).ToString()), "", grdHelp.GetValue(3).ToString()));
			}
			else if (e.KeyCode == Keys.Up)
			{
				if (grdHelp.Row > 0)
				{
					grdHelp.Row -= 1;
				}
				txtEmployeeCode.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdHelp.GetValue(2).ToString()), "", grdHelp.GetValue(2).ToString()));
				txtEmployeeName.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdHelp.GetValue(3).ToString()), "", grdHelp.GetValue(3).ToString()));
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
		try
		{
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
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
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
			string text;
			if (txtEmployeeCode.Text.Trim().Length > 1)
			{
				if (Operators.CompareString(txtEmployeeCode.Text.Trim().Substring(0, 1), "*", TextCompare: false) == 0)
				{
					text = ("%" + txtEmployeeCode.Text.Trim().Substring(1).Replace("*", "[*]")).ToString().Replace("'", "''");
					text = ("%" + text.ToString().Trim().Substring(1)
						.Replace("%", "[%]")).ToString().Replace("'", "''");
				}
				else
				{
					text = (txtEmployeeCode.Text.Trim().Substring(0, 1) + txtEmployeeCode.Text.Trim().Substring(1).Replace("*", "[*]")).ToString().Replace("'", "''");
					text = (txtEmployeeCode.Text.Trim().Substring(0, 1) + text.ToString().Trim().Substring(1)
						.Replace("%", "[%]")).ToString().Replace("'", "''");
				}
			}
			else
			{
				text = txtEmployeeCode.Text.Trim().Replace("'", "''");
			}
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetShopEmployeeList.ToString()], Conversions.ToString(Operators.ConcatenateObject(string.Concat(" ([Shop Employee ID] <> 0 AND [Shop Employee Code] like '" + text, "%')"), Interaction.IIf(_FilterByShopID > 0, Operators.ConcatenateObject(" AND [Shop ID] =" + Conversions.ToString(_FilterByShopID), Interaction.IIf(_ShowSalesPersonOnly, " AND [Is Sales Person]= '1'", "")), ""))));
			grdHelp.DataSource = filterDataFromDataTable;
			filterDataFromDataTable = null;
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
			if (txtEmployeeName.Text.Trim().Length > 1)
			{
				if (Operators.CompareString(txtEmployeeName.Text.Trim().Substring(0, 1), "*", TextCompare: false) == 0)
				{
					text = ("%" + txtEmployeeName.Text.Trim().Substring(1).Replace("*", "[*]")).ToString().Replace("'", "''");
					text = ("%" + text.ToString().Trim().Substring(1)
						.Replace("%", "[%]")).ToString().Replace("'", "''");
				}
				else
				{
					text = (txtEmployeeName.Text.Trim().Substring(0, 1) + txtEmployeeName.Text.Trim().Substring(1).Replace("*", "[*]")).ToString().Replace("'", "''");
					text = (txtEmployeeName.Text.Trim().Substring(0, 1) + text.ToString().Trim().Substring(1)
						.Replace("%", "[%]")).ToString().Replace("'", "''");
				}
			}
			else
			{
				text = txtEmployeeName.Text.Trim().Replace("'", "''");
			}
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetShopEmployeeList.ToString()], Conversions.ToString(Operators.ConcatenateObject(string.Concat("([Shop Employee ID] <> 0 AND [Shop Employee Name] like '" + text, "%')"), Interaction.IIf(_FilterByShopID > 0, Operators.ConcatenateObject(" AND [Shop ID] =" + Conversions.ToString(_FilterByShopID), Interaction.IIf(_ShowSalesPersonOnly, " AND [Is Sales Person]= '1'", "")), ""))));
			grdHelp.DataSource = filterDataFromDataTable;
			filterDataFromDataTable = null;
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
			if (Operators.CompareString(currentfocusMainScreen, "txtEmployeeCode", TextCompare: false) == 0)
			{
				txtEmployeeCode.Focus();
			}
			else if (Operators.CompareString(currentfocusMainScreen, "txtEmployeeName", TextCompare: false) == 0)
			{
				txtEmployeeName.Focus();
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
}
