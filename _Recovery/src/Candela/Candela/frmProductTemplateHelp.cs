using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmProductTemplateHelp : Form, IGeneral
{
	public enum EnumProductTemplate
	{
		TemplateID,
		LineItemID,
		TemplateCode,
		TemplateName,
		SortOrder
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabProductTemplate")]
	private TabControl _TabProductTemplate;

	[AccessedThroughProperty("TabPgProductTemplate")]
	private TabPage _TabPgProductTemplate;

	[AccessedThroughProperty("txtProductName")]
	private TextBox _txtProductName;

	[AccessedThroughProperty("pnlQty")]
	private Panel _pnlQty;

	[AccessedThroughProperty("lblAdjustment")]
	private Label _lblAdjustment;

	[AccessedThroughProperty("txtQty")]
	private TextBox _txtQty;

	[AccessedThroughProperty("txtProductCode")]
	private TextBox _txtProductCode;

	[AccessedThroughProperty("grdHelp")]
	private GridEX _grdHelp;

	private DataTable dtGrid;

	private int _LineItemId;

	private ComboBox _FilterByLineItemCombo;

	internal virtual TabControl TabProductTemplate
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabProductTemplate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabProductTemplate = value;
		}
	}

	internal virtual TabPage TabPgProductTemplate
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgProductTemplate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgProductTemplate = value;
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
			KeyEventHandler value2 = txtProductName_KeyDown;
			KeyEventHandler value3 = txtProductName_KeyUp;
			if (_txtProductName != null)
			{
				_txtProductName.KeyDown -= value2;
				_txtProductName.KeyUp -= value3;
			}
			_txtProductName = value;
			if (_txtProductName != null)
			{
				_txtProductName.KeyDown += value2;
				_txtProductName.KeyUp += value3;
			}
		}
	}

	internal virtual Panel pnlQty
	{
		[DebuggerNonUserCode]
		get
		{
			return _pnlQty;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_pnlQty = value;
		}
	}

	internal virtual Label lblAdjustment
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAdjustment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAdjustment = value;
		}
	}

	internal virtual TextBox txtQty
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtQty;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtQty = value;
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
			KeyEventHandler value3 = txtProductCode_KeyDown;
			if (_txtProductCode != null)
			{
				_txtProductCode.KeyUp -= value2;
				_txtProductCode.KeyDown -= value3;
			}
			_txtProductCode = value;
			if (_txtProductCode != null)
			{
				_txtProductCode.KeyUp += value2;
				_txtProductCode.KeyDown += value3;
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
			EventHandler value2 = grdHelp_SelectionChanged;
			KeyEventHandler value3 = grdHelp_KeyDown;
			RowActionEventHandler value4 = grdHelp_RowDoubleClick;
			if (_grdHelp != null)
			{
				_grdHelp.SelectionChanged -= value2;
				_grdHelp.KeyDown -= value3;
				_grdHelp.RowDoubleClick -= value4;
			}
			_grdHelp = value;
			if (_grdHelp != null)
			{
				_grdHelp.SelectionChanged += value2;
				_grdHelp.KeyDown += value3;
				_grdHelp.RowDoubleClick += value4;
			}
		}
	}

	public int LineItemId
	{
		get
		{
			return _LineItemId;
		}
		set
		{
			_LineItemId = value;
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

	public frmProductTemplateHelp()
	{
		base.KeyDown += frmProductTemplateHelp_KeyDown;
		base.Load += frmProductTemplateHelp_Load;
		__ENCAddToList(this);
		dtGrid = new DataTable();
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
		this.TabProductTemplate = new System.Windows.Forms.TabControl();
		this.TabPgProductTemplate = new System.Windows.Forms.TabPage();
		this.txtProductName = new System.Windows.Forms.TextBox();
		this.pnlQty = new System.Windows.Forms.Panel();
		this.lblAdjustment = new System.Windows.Forms.Label();
		this.txtQty = new System.Windows.Forms.TextBox();
		this.txtProductCode = new System.Windows.Forms.TextBox();
		this.grdHelp = new Janus.Windows.GridEX.GridEX();
		this.TabProductTemplate.SuspendLayout();
		this.TabPgProductTemplate.SuspendLayout();
		this.pnlQty.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdHelp).BeginInit();
		this.SuspendLayout();
		this.TabProductTemplate.Controls.Add(this.TabPgProductTemplate);
		this.TabProductTemplate.Dock = System.Windows.Forms.DockStyle.Fill;
		System.Windows.Forms.TabControl tabProductTemplate = this.TabProductTemplate;
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
		tabProductTemplate.Location = location;
		this.TabProductTemplate.Name = "TabProductTemplate";
		this.TabProductTemplate.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabProductTemplate2 = this.TabProductTemplate;
		System.Drawing.Size size = new System.Drawing.Size(427, 335);
		tabProductTemplate2.Size = size;
		this.TabProductTemplate.TabIndex = 2;
		this.TabProductTemplate.TabStop = false;
		this.TabPgProductTemplate.Controls.Add(this.txtProductName);
		this.TabPgProductTemplate.Controls.Add(this.pnlQty);
		this.TabPgProductTemplate.Controls.Add(this.txtProductCode);
		this.TabPgProductTemplate.Controls.Add(this.grdHelp);
		System.Windows.Forms.TabPage tabPgProductTemplate = this.TabPgProductTemplate;
		location = new System.Drawing.Point(4, 22);
		tabPgProductTemplate.Location = location;
		this.TabPgProductTemplate.Name = "TabPgProductTemplate";
		System.Windows.Forms.TabPage tabPgProductTemplate2 = this.TabPgProductTemplate;
		System.Windows.Forms.Padding padding = new System.Windows.Forms.Padding(3);
		tabPgProductTemplate2.Padding = padding;
		System.Windows.Forms.TabPage tabPgProductTemplate3 = this.TabPgProductTemplate;
		size = new System.Drawing.Size(419, 309);
		tabPgProductTemplate3.Size = size;
		this.TabPgProductTemplate.TabIndex = 0;
		this.TabPgProductTemplate.Text = "Product Template Help";
		this.TabPgProductTemplate.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox = this.txtProductName;
		location = new System.Drawing.Point(161, 11);
		textBox.Location = location;
		this.txtProductName.MaxLength = 50;
		this.txtProductName.Name = "txtProductName";
		System.Windows.Forms.TextBox textBox2 = this.txtProductName;
		size = new System.Drawing.Size(167, 20);
		textBox2.Size = size;
		this.txtProductName.TabIndex = 1;
		this.pnlQty.Controls.Add(this.lblAdjustment);
		this.pnlQty.Controls.Add(this.txtQty);
		System.Windows.Forms.Panel panel = this.pnlQty;
		location = new System.Drawing.Point(332, 9);
		panel.Location = location;
		this.pnlQty.Name = "pnlQty";
		System.Windows.Forms.Panel panel2 = this.pnlQty;
		size = new System.Drawing.Size(80, 23);
		panel2.Size = size;
		this.pnlQty.TabIndex = 2;
		this.pnlQty.Visible = false;
		System.Windows.Forms.Label label = this.lblAdjustment;
		location = new System.Drawing.Point(1, 3);
		label.Location = location;
		this.lblAdjustment.Name = "lblAdjustment";
		System.Windows.Forms.Label label2 = this.lblAdjustment;
		size = new System.Drawing.Size(23, 15);
		label2.Size = size;
		this.lblAdjustment.TabIndex = 1;
		this.lblAdjustment.Text = "Qty";
		System.Windows.Forms.TextBox textBox3 = this.txtQty;
		location = new System.Drawing.Point(28, 2);
		textBox3.Location = location;
		this.txtQty.MaxLength = 50;
		this.txtQty.Name = "txtQty";
		System.Windows.Forms.TextBox textBox4 = this.txtQty;
		size = new System.Drawing.Size(49, 20);
		textBox4.Size = size;
		this.txtQty.TabIndex = 1;
		System.Windows.Forms.TextBox textBox5 = this.txtProductCode;
		location = new System.Drawing.Point(4, 11);
		textBox5.Location = location;
		this.txtProductCode.MaxLength = 50;
		this.txtProductCode.Name = "txtProductCode";
		System.Windows.Forms.TextBox textBox6 = this.txtProductCode;
		size = new System.Drawing.Size(148, 20);
		textBox6.Size = size;
		this.txtProductCode.TabIndex = 0;
		this.grdHelp.AllowCardSizing = false;
		this.grdHelp.AllowColumnDrag = false;
		this.grdHelp.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdHelp.AlternatingColors = true;
		this.grdHelp.ControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdHelp.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdHelp.EnterKeyBehavior = Janus.Windows.GridEX.EnterKeyBehavior.None;
		this.grdHelp.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdHelp.GroupByBoxVisible = false;
		this.grdHelp.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdHelp;
		location = new System.Drawing.Point(4, 37);
		gridEX.Location = location;
		this.grdHelp.Name = "grdHelp";
		this.grdHelp.RecordNavigator = true;
		this.grdHelp.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdHelp;
		size = new System.Drawing.Size(408, 268);
		gridEX2.Size = size;
		this.grdHelp.TabIndex = 3;
		this.grdHelp.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdHelp.TabStop = false;
		this.grdHelp.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2003;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(427, 335);
		this.ClientSize = size;
		this.Controls.Add(this.TabProductTemplate);
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmProductTemplateHelp";
		this.Text = "Product Template Help";
		this.TabProductTemplate.ResumeLayout(false);
		this.TabPgProductTemplate.ResumeLayout(false);
		this.TabPgProductTemplate.PerformLayout();
		this.pnlQty.ResumeLayout(false);
		this.pnlQty.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdHelp).EndInit();
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			grdHelp.RootTable.Columns[0].Visible = false;
			grdHelp.RootTable.Columns[1].Visible = false;
			grdHelp.RootTable.Columns[4].Visible = false;
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, grdHelp.Name, grdHelp);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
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
		try
		{
			DataTable dataTable = new DataTable();
			dataTable = new ProductDAL().GetProductTemplates();
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, Condition);
			dtGrid = filterDataFromDataTable.ToTable();
			grdHelp.DataSource = filterDataFromDataTable;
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

	public bool Update(string Condition = "")
	{
		bool result = default(bool);
		return result;
	}

	bool IGeneral.Update(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Update
		return this.Update(Condition);
	}

	private void frmProductTemplateHelp_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.KeyCode == Keys.Escape)
			{
				Tag = null;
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

	private void frmProductTemplateHelp_Load(object sender, EventArgs e)
	{
		try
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
			if (RightToLeft == RightToLeft.No)
			{
				ModUtlGlobalFunctions.ApplyStyleSheet(this, Name);
			}
			pnlQty.Visible = false;
			StartPosition = FormStartPosition.CenterScreen;
			if ((ModUtlVariables.gintProductHelpLeftLocation > 0) | (ModUtlVariables.gintProductHelpTopLocation > 0))
			{
				StartPosition = FormStartPosition.Manual;
				Left = ModUtlVariables.gintProductHelpLeftLocation;
				Top = ModUtlVariables.gintProductHelpTopLocation;
			}
			Tag = null;
			GetAllRecords(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(" [Line Item ID] ='", _FilterByLineItemCombo.SelectedValue), "'")));
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void grdHelp_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.KeyCode == Keys.Return)
			{
				Tag = grdHelp.GetRow();
				Close();
			}
			else if (e.KeyCode == Keys.Escape)
			{
				Tag = null;
				Close();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void grdHelp_RowDoubleClick(object sender, RowActionEventArgs e)
	{
		try
		{
			Tag = grdHelp.GetRow();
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
				if (e.KeyCode == Keys.Down)
				{
					if ((grdHelp.Row >= 0) & (grdHelp.Row < grdHelp.RowCount - 1))
					{
						grdHelp.Row += 1;
					}
				}
				else if (e.KeyCode == Keys.Up && grdHelp.Row > 0)
				{
					grdHelp.Row -= 1;
				}
				if (e.KeyCode == Keys.Return)
				{
					Tag = grdHelp.GetRow();
					Close();
				}
				else if (e.KeyCode == Keys.Escape)
				{
					Tag = null;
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
				if (e.KeyCode == Keys.Down)
				{
					if ((grdHelp.Row >= 0) & (grdHelp.Row < grdHelp.RowCount - 1))
					{
						grdHelp.Row += 1;
					}
				}
				else if (e.KeyCode == Keys.Up && grdHelp.Row > 0)
				{
					grdHelp.Row -= 1;
				}
				if (e.KeyCode == Keys.Return)
				{
					Tag = grdHelp.GetRow();
					Close();
				}
				else if (e.KeyCode == Keys.Escape)
				{
					Tag = null;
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
	}

	private void txtProductCode_KeyUp(object sender, KeyEventArgs e)
	{
		try
		{
			if (!((e.KeyCode == Keys.Down) | (e.KeyCode == Keys.Up) | (e.KeyCode == Keys.F1) | (e.KeyCode == Keys.F5) | (e.KeyCode == Keys.F6)))
			{
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dtGrid, "[Template ID] <> 0 AND [Template Code] LIKE '" + txtProductCode.Text.Trim().Replace("'", "''").Replace("%", "[%]")
					.ToString() + "%'");
				grdHelp.DataSource = filterDataFromDataTable;
				filterDataFromDataTable = null;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void txtProductName_KeyUp(object sender, KeyEventArgs e)
	{
		try
		{
			if (!((e.KeyCode == Keys.Down) | (e.KeyCode == Keys.Up) | (e.KeyCode == Keys.F1) | (e.KeyCode == Keys.F5) | (e.KeyCode == Keys.F6)))
			{
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dtGrid, "[Template ID] <> 0 AND [Template Name] LIKE '" + txtProductName.Text.Trim().Replace("'", "''").Replace("%", "[%]")
					.ToString() + "%'");
				grdHelp.DataSource = filterDataFromDataTable;
				filterDataFromDataTable = null;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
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
