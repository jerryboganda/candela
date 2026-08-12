using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmAccountHelp : Form
{
	public enum EnumGridHelp
	{
		AccountID,
		MainSubSubID,
		AccountCode,
		AccountName,
		EndDate
	}

	public enum GLAccountLevels
	{
		DetailLevel,
		ThirdLevel
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabControl1")]
	private TabControl _TabControl1;

	[AccessedThroughProperty("TabPage1")]
	private TabPage _TabPage1;

	[AccessedThroughProperty("grdHelp")]
	private GridEX _grdHelp;

	[AccessedThroughProperty("txtAcName")]
	private TextBox _txtAcName;

	[AccessedThroughProperty("txtAcCode")]
	private TextBox _txtAcCode;

	private GLAccountLevels _ShowAccountLevel;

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
			EventHandler value2 = grdHelp_SelectionChanged;
			KeyEventHandler value3 = grdHelp_KeyUp;
			EventHandler value4 = grdHelp_DoubleClick;
			if (_grdHelp != null)
			{
				_grdHelp.SelectionChanged -= value2;
				_grdHelp.KeyUp -= value3;
				_grdHelp.DoubleClick -= value4;
			}
			_grdHelp = value;
			if (_grdHelp != null)
			{
				_grdHelp.SelectionChanged += value2;
				_grdHelp.KeyUp += value3;
				_grdHelp.DoubleClick += value4;
			}
		}
	}

	internal virtual TextBox txtAcName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAcName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtProductName_KeyDown;
			KeyEventHandler value3 = txtAcName_KeyUp;
			if (_txtAcName != null)
			{
				_txtAcName.KeyDown -= value2;
				_txtAcName.KeyUp -= value3;
			}
			_txtAcName = value;
			if (_txtAcName != null)
			{
				_txtAcName.KeyDown += value2;
				_txtAcName.KeyUp += value3;
			}
		}
	}

	internal virtual TextBox txtAcCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAcCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtAcCode_KeyUp;
			KeyEventHandler value3 = txtProductCode_KeyDown;
			if (_txtAcCode != null)
			{
				_txtAcCode.KeyUp -= value2;
				_txtAcCode.KeyDown -= value3;
			}
			_txtAcCode = value;
			if (_txtAcCode != null)
			{
				_txtAcCode.KeyUp += value2;
				_txtAcCode.KeyDown += value3;
			}
		}
	}

	public GLAccountLevels ShowAccountLevel
	{
		get
		{
			return _ShowAccountLevel;
		}
		set
		{
			_ShowAccountLevel = value;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmAccountHelp));
		this.TabControl1 = new System.Windows.Forms.TabControl();
		this.TabPage1 = new System.Windows.Forms.TabPage();
		this.txtAcName = new System.Windows.Forms.TextBox();
		this.txtAcCode = new System.Windows.Forms.TextBox();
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
		System.Drawing.Size size = new System.Drawing.Size(423, 294);
		tabControl2.Size = size;
		this.TabControl1.TabIndex = 0;
		this.TabControl1.TabStop = false;
		this.TabPage1.Controls.Add(this.txtAcName);
		this.TabPage1.Controls.Add(this.txtAcCode);
		this.TabPage1.Controls.Add(this.grdHelp);
		System.Windows.Forms.TabPage tabPage = this.TabPage1;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.TabPage1.Name = "TabPage1";
		System.Windows.Forms.TabPage tabPage2 = this.TabPage1;
		System.Windows.Forms.Padding padding = new System.Windows.Forms.Padding(3);
		tabPage2.Padding = padding;
		System.Windows.Forms.TabPage tabPage3 = this.TabPage1;
		size = new System.Drawing.Size(415, 268);
		tabPage3.Size = size;
		this.TabPage1.TabIndex = 0;
		this.TabPage1.Text = "GL Account Titles";
		this.TabPage1.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox = this.txtAcName;
		location = new System.Drawing.Point(161, 11);
		textBox.Location = location;
		this.txtAcName.MaxLength = 50;
		this.txtAcName.Name = "txtAcName";
		System.Windows.Forms.TextBox textBox2 = this.txtAcName;
		size = new System.Drawing.Size(246, 20);
		textBox2.Size = size;
		this.txtAcName.TabIndex = 1;
		System.Windows.Forms.TextBox textBox3 = this.txtAcCode;
		location = new System.Drawing.Point(4, 11);
		textBox3.Location = location;
		this.txtAcCode.MaxLength = 20;
		this.txtAcCode.Name = "txtAcCode";
		System.Windows.Forms.TextBox textBox4 = this.txtAcCode;
		size = new System.Drawing.Size(148, 20);
		textBox4.Size = size;
		this.txtAcCode.TabIndex = 0;
		this.grdHelp.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdHelp.AlternatingColors = true;
		gridEXLayout.LayoutString = resources.GetString("GridEXLayout1.LayoutString");
		this.grdHelp.DesignTimeLayout = gridEXLayout;
		this.grdHelp.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdHelp.EmptyRows = true;
		this.grdHelp.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdHelp.GroupByBoxVisible = false;
		this.grdHelp.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdHelp;
		location = new System.Drawing.Point(4, 37);
		gridEX.Location = location;
		this.grdHelp.Name = "grdHelp";
		this.grdHelp.RecordNavigator = true;
		this.grdHelp.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.Default;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdHelp;
		size = new System.Drawing.Size(408, 228);
		gridEX2.Size = size;
		this.grdHelp.TabIndex = 2;
		this.grdHelp.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdHelp.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2003;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		size = new System.Drawing.Size(423, 294);
		this.ClientSize = size;
		this.Controls.Add(this.TabControl1);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmAccountHelp";
		this.Text = "GL Account Titles";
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
			grdHelp.AutomaticSort = false;
			grdHelp.EnterKeyBehavior = EnterKeyBehavior.None;
			grdHelp.RootTable.Columns[0].Visible = false;
			grdHelp.RootTable.Columns[1].Visible = false;
			grdHelp.RootTable.Columns[4].Visible = false;
			grdHelp.RootTable.Columns[2].Width = 125;
			grdHelp.RootTable.Columns[3].Width = 230;
			grdHelp.RootTable.Columns[0].FormatString = "";
			grdHelp.RootTable.Columns[1].FormatString = "";
			grdHelp.RootTable.Columns[4].FormatString = "";
			grdHelp.TotalRow = InheritableBoolean.True;
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, grdHelp.Name, grdHelp);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public frmAccountHelp()
	{
		base.KeyDown += frmAccountHelp_KeyDown;
		base.Load += frmProductCodeHelp_Load;
		__ENCAddToList(this);
		_ShowAccountLevel = GLAccountLevels.DetailLevel;
		InitializeComponent();
	}

	private void frmAccountHelp_KeyDown(object sender, KeyEventArgs e)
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
			ProjectData.ClearProjectError();
		}
	}

	private void frmProductCodeHelp_Load(object sender, EventArgs e)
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
		grdHelp.TotalRow = InheritableBoolean.False;
		txtAcCode.Text = "";
		txtAcName.Text = "";
		grdHelp.DataSource = null;
		grdHelp.ClearStructure();
		grdHelp.Refresh();
		DataTable objDataTable = default(DataTable);
		if (_ShowAccountLevel == GLAccountLevels.DetailLevel)
		{
			objDataTable = (DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetGLAccountList.ToString()];
		}
		else if (_ShowAccountLevel == GLAccountLevels.ThirdLevel)
		{
			objDataTable = (DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetGLThirdLevelAccountList.ToString()];
		}
		DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(objDataTable, "[GL Account ID] <> 0");
		grdHelp.DataSource = filterDataFromDataTable.ToTable();
		grdHelp.RetrieveStructure();
		ApplyGridSettings();
	}

	private void txtProductCode_KeyDown(object sender, KeyEventArgs e)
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
				txtAcCode.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdHelp.GetValue(2).ToString()), "", grdHelp.GetValue(2).ToString()));
				txtAcName.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdHelp.GetValue(3).ToString()), "", grdHelp.GetValue(3).ToString()));
			}
			else if (e.KeyCode == Keys.Up)
			{
				if (grdHelp.Row > 0)
				{
					grdHelp.Row -= 1;
				}
				txtAcCode.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdHelp.GetValue(2).ToString()), "", grdHelp.GetValue(2).ToString()));
				txtAcName.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdHelp.GetValue(3).ToString()), "", grdHelp.GetValue(3).ToString()));
			}
		}
	}

	private void txtProductName_KeyDown(object sender, KeyEventArgs e)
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
				txtAcCode.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdHelp.GetValue(2).ToString()), "", grdHelp.GetValue(2).ToString()));
				txtAcName.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdHelp.GetValue(3).ToString()), "", grdHelp.GetValue(3).ToString()));
			}
			else if (e.KeyCode == Keys.Up)
			{
				if (grdHelp.Row > 0)
				{
					grdHelp.Row -= 1;
				}
				txtAcCode.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdHelp.GetValue(2).ToString()), "", grdHelp.GetValue(2).ToString()));
				txtAcName.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdHelp.GetValue(3).ToString()), "", grdHelp.GetValue(3).ToString()));
			}
		}
	}

	private void grdHelp_DoubleClick(object sender, EventArgs e)
	{
		Tag = grdHelp.GetRow();
		Close();
	}

	private void grdHelp_KeyUp(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			Tag = grdHelp.GetRow();
			Close();
		}
	}

	private void txtAcCode_KeyUp(object sender, KeyEventArgs e)
	{
		try
		{
			if (!((e.KeyCode == Keys.Down) | (e.KeyCode == Keys.Up)))
			{
				string text = ((txtAcCode.Text.Trim().Length <= 1) ? txtAcCode.Text.Trim().Replace("'", "''") : (txtAcCode.Text.Trim().Substring(0, 1) + txtAcCode.Text.Trim().Substring(1).Replace("%", "[%]")).ToString().Replace("'", "''"));
				text = text.Replace("*", "[*]");
				DataView filterDataFromDataTable = default(DataView);
				if (_ShowAccountLevel == GLAccountLevels.DetailLevel)
				{
					filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetGLAccountList.ToString()], "[GL Account ID] <> 0 AND [Account Code] like '" + text + "%'");
				}
				else if (_ShowAccountLevel == GLAccountLevels.ThirdLevel)
				{
					filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetGLThirdLevelAccountList.ToString()], "[GL Account ID] <> 0 AND [Account Code] like '" + text + "%'");
				}
				grdHelp.DataSource = filterDataFromDataTable;
				filterDataFromDataTable = null;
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
			if (!((e.KeyCode == Keys.Down) | (e.KeyCode == Keys.Up)))
			{
				string text = ((txtAcName.Text.Trim().Length <= 1) ? txtAcName.Text.Trim().Replace("'", "''") : (txtAcName.Text.Trim().Substring(0, 1) + txtAcName.Text.Trim().Substring(1).Replace("%", "[%]")).ToString().Replace("'", "''"));
				text = text.Replace("*", "[*]");
				DataView filterDataFromDataTable = default(DataView);
				if (_ShowAccountLevel == GLAccountLevels.DetailLevel)
				{
					filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetGLAccountList.ToString()], "[GL Account ID] <> 0 AND [Detail Title] like '" + text + "%'");
				}
				else if (_ShowAccountLevel == GLAccountLevels.ThirdLevel)
				{
					filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetGLThirdLevelAccountList.ToString()], "[GL Account ID] <> 0 AND [Detail Title] like '" + text + "%'");
				}
				grdHelp.DataSource = filterDataFromDataTable;
				filterDataFromDataTable = null;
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
}
