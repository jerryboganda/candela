using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Candela.My;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmProductTemplates : Form, IGeneral
{
	private enum EnumAllRecords
	{
		RID,
		Region,
		SID,
		Supplier,
		MinQty,
		MaxQty,
		Rate,
		Sampling,
		Scheme,
		FOC,
		StartDate
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabProductTemplate")]
	private TabControl _TabProductTemplate;

	[AccessedThroughProperty("TabPgProductTemplate")]
	private TabPage _TabPgProductTemplate;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("ChkMaxQty")]
	private CheckBox _ChkMaxQty;

	[AccessedThroughProperty("chkMinQty")]
	private CheckBox _chkMinQty;

	public int _ProductItemId;

	public int _RegionID;

	public double _POQty;

	private NameValueCollection mobjControlList;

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

	internal virtual GridEX grdAllRecords
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdAllRecords;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			RowActionEventHandler value2 = grdAllRecords_RowDoubleClick;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.RowDoubleClick -= value2;
			}
			_grdAllRecords = value;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.RowDoubleClick += value2;
			}
		}
	}

	internal virtual uiCtrlGridBar UiCtrlGridBar1
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlGridBar1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlGridBar1 = value;
		}
	}

	internal virtual CheckBox ChkMaxQty
	{
		[DebuggerNonUserCode]
		get
		{
			return _ChkMaxQty;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ChkMaxQty_CheckedChanged;
			if (_ChkMaxQty != null)
			{
				_ChkMaxQty.CheckedChanged -= value2;
			}
			_ChkMaxQty = value;
			if (_ChkMaxQty != null)
			{
				_ChkMaxQty.CheckedChanged += value2;
			}
		}
	}

	internal virtual CheckBox chkMinQty
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkMinQty;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkMinQty_CheckedChanged;
			if (_chkMinQty != null)
			{
				_chkMinQty.CheckedChanged -= value2;
			}
			_chkMinQty = value;
			if (_chkMinQty != null)
			{
				_chkMinQty.CheckedChanged += value2;
			}
		}
	}

	public int ProductItemId
	{
		get
		{
			return _ProductItemId;
		}
		set
		{
			_ProductItemId = value;
		}
	}

	public int RegionID
	{
		get
		{
			return _RegionID;
		}
		set
		{
			_RegionID = value;
		}
	}

	public double POQty
	{
		get
		{
			return _POQty;
		}
		set
		{
			_POQty = value;
		}
	}

	public frmProductTemplates()
	{
		base.KeyDown += frmProductTemplates_KeyDown;
		base.Load += frmProductTemplates_Load;
		__ENCAddToList(this);
		_ProductItemId = 0;
		_RegionID = 0;
		_POQty = 0.0;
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
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.chkMinQty = new System.Windows.Forms.CheckBox();
		this.ChkMaxQty = new System.Windows.Forms.CheckBox();
		this.TabProductTemplate.SuspendLayout();
		this.TabPgProductTemplate.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.SuspendLayout();
		this.TabProductTemplate.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.TabProductTemplate.Controls.Add(this.TabPgProductTemplate);
		System.Windows.Forms.TabControl tabProductTemplate = this.TabProductTemplate;
		System.Drawing.Point location = new System.Drawing.Point(0, 3);
		tabProductTemplate.Location = location;
		System.Windows.Forms.TabControl tabProductTemplate2 = this.TabProductTemplate;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabProductTemplate2.Margin = margin;
		this.TabProductTemplate.Name = "TabProductTemplate";
		System.Windows.Forms.TabControl tabProductTemplate3 = this.TabProductTemplate;
		location = new System.Drawing.Point(0, 0);
		tabProductTemplate3.Padding = location;
		this.TabProductTemplate.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabProductTemplate4 = this.TabProductTemplate;
		System.Drawing.Size size = new System.Drawing.Size(803, 505);
		tabProductTemplate4.Size = size;
		this.TabProductTemplate.TabIndex = 7;
		this.TabPgProductTemplate.Controls.Add(this.GroupBox2);
		System.Windows.Forms.TabPage tabPgProductTemplate = this.TabPgProductTemplate;
		location = new System.Drawing.Point(4, 22);
		tabPgProductTemplate.Location = location;
		System.Windows.Forms.TabPage tabPgProductTemplate2 = this.TabPgProductTemplate;
		margin = new System.Windows.Forms.Padding(0);
		tabPgProductTemplate2.Margin = margin;
		this.TabPgProductTemplate.Name = "TabPgProductTemplate";
		System.Windows.Forms.TabPage tabPgProductTemplate3 = this.TabPgProductTemplate;
		size = new System.Drawing.Size(795, 479);
		tabPgProductTemplate3.Size = size;
		this.TabPgProductTemplate.TabIndex = 0;
		this.TabPgProductTemplate.Text = "Product Templates";
		this.TabPgProductTemplate.UseVisualStyleBackColor = true;
		this.GroupBox2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox2.Controls.Add(this.ChkMaxQty);
		this.GroupBox2.Controls.Add(this.chkMinQty);
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		location = new System.Drawing.Point(4, 7);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		size = new System.Drawing.Size(786, 469);
		groupBox2.Size = size;
		this.GroupBox2.TabIndex = 9;
		this.GroupBox2.TabStop = false;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(6, 70);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(774, 395);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 4;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.UiCtrlGridBar1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(4, 39);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(773, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 3;
		this.UiCtrlGridBar1.TabStop = false;
		this.chkMinQty.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkMinQty;
		location = new System.Drawing.Point(9, 15);
		checkBox.Location = location;
		this.chkMinQty.Name = "chkMinQty";
		System.Windows.Forms.CheckBox checkBox2 = this.chkMinQty;
		size = new System.Drawing.Size(136, 17);
		checkBox2.Size = size;
		this.chkMinQty.TabIndex = 5;
		this.chkMinQty.Text = "Load Minimum Quantity";
		this.chkMinQty.UseVisualStyleBackColor = true;
		this.ChkMaxQty.AutoSize = true;
		System.Windows.Forms.CheckBox chkMaxQty = this.ChkMaxQty;
		location = new System.Drawing.Point(161, 15);
		chkMaxQty.Location = location;
		this.ChkMaxQty.Name = "ChkMaxQty";
		System.Windows.Forms.CheckBox chkMaxQty2 = this.ChkMaxQty;
		size = new System.Drawing.Size(139, 17);
		chkMaxQty2.Size = size;
		this.ChkMaxQty.TabIndex = 6;
		this.ChkMaxQty.Text = "Load Maximum Quantity";
		this.ChkMaxQty.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(803, 506);
		this.ClientSize = size;
		this.Controls.Add(this.TabProductTemplate);
		this.KeyPreview = true;
		this.MaximizeBox = false;
		size = new System.Drawing.Size(819, 545);
		this.MaximumSize = size;
		this.MinimizeBox = false;
		size = new System.Drawing.Size(819, 545);
		this.MinimumSize = size;
		this.Name = "frmProductTemplates";
		this.Text = "Product Templates";
		this.TabProductTemplate.ResumeLayout(false);
		this.TabPgProductTemplate.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			grdAllRecords.RootTable.Columns[0].Visible = false;
			grdAllRecords.RootTable.Columns[2].Visible = false;
			grdAllRecords.RootTable.Columns[4].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[4].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[4].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[5].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[5].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[5].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[6].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[6].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[6].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[7].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[7].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[7].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[8].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[8].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[8].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[9].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[9].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[9].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[10].Visible = false;
			grdAllRecords.RootTable.Columns[9].Width = 70;
			grdAllRecords.RootTable.Columns[7].Width = 70;
			grdAllRecords.RootTable.Columns[8].Width = 70;
			grdAllRecords.RootTable.Columns[3].Width = 143;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	void IGeneral.ApplyGridSettings(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ApplyGridSettings
		this.ApplyGridSettings(Condition);
	}

	public void ApplySecurity(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		try
		{
			if (mobjControlList["btnExport"] == null)
			{
				UiCtrlGridBar1.btnExport.Enabled = false;
				UiCtrlGridBar1.btnCSV.Enabled = false;
			}
			if (mobjControlList["btnPrint"] == null)
			{
				UiCtrlGridBar1.btnPrint.Enabled = false;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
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
			string strSql = ";WITH cte AS ( select ROW_NUMBER() OVER (PARTITION BY tblTemplate.supplierID,tblDetailTemplate.ProductItemId,tblDetailTemplate.MinQuantity,tblDetailTemplate.MaxQuantity ORDER BY StartDate DESC) as rn , cboTableCollection.engl_us as Region,tblTemplate.supplierID, field_name [Supplier], MinQuantity [Minimum Qty], MaxQuantity [Max Quantity], DiscountPrice [Rate], Sampling,Scheme,FOC,StartDate   From tblTemplate Inner Join  tblDetailTemplate on tblDetailTemplate.P_Id = tblTemplate.Id Inner Join tblDefSuppliers on tblDefSuppliers.Supplier_Id = tblTemplate.SupplierId  Inner Join cboTableCollection on cboTableCollection.CboID= tblDefSuppliers.Supp_Region where ProductItemId=" + Conversions.ToString(ProductItemId) + " AND StartDate <= GetDate()  AND cboTableName = 'cboShopType') SELECT * FROM cte WHERE rn = 1 ";
			DataTable dataTable = new DALReports().GetDataTable(strSql);
			grdAllRecords.DataSource = dataTable;
			grdAllRecords.RetrieveStructure();
			ApplyGridSettings();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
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

	private void frmProductTemplates_KeyDown(object sender, KeyEventArgs e)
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

	private void frmProductTemplates_Load(object sender, EventArgs e)
	{
		try
		{
			Icon = Icon.FromHandle(((Bitmap)ModUtlVariables.gobjMyImageListForOperationBar.Images["Candela2"]).GetHicon());
			GetAllRecords();
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls("frmProcessRequisitionReq");
			MyProject.Forms.frmTempPO.SupplierID = 0;
			MyProject.Forms.frmTempPO.Rate = 0.0;
			MyProject.Forms.frmTempPO.POQty = 0.0;
			MyProject.Forms.frmTempPO.MinQty = 0.0;
			MyProject.Forms.frmTempPO.MaxQty = 0.0;
			chkMinQty.Checked = true;
			ChkMaxQty.Checked = false;
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void grdAllRecords_RowDoubleClick(object sender, RowActionEventArgs e)
	{
		try
		{
			MyProject.Forms.frmTempPO.SupplierID = Conversions.ToInteger(grdAllRecords.GetRow().Cells[2].Value);
			MyProject.Forms.frmTempPO.Rate = Conversions.ToDouble(grdAllRecords.GetRow().Cells[6].Value);
			if ((Operators.ConditionalCompareObjectGreaterEqual(POQty, grdAllRecords.GetRow().Cells[4].Value, TextCompare: false) && Operators.ConditionalCompareObjectLessEqual(POQty, grdAllRecords.GetRow().Cells[5].Value, TextCompare: false)) ? true : false)
			{
				MyProject.Forms.frmTempPO.POQty = 0.0;
			}
			else if (chkMinQty.Checked)
			{
				MyProject.Forms.frmTempPO.POQty = Conversions.ToDouble(grdAllRecords.GetRow().Cells[4].Value);
			}
			else if (ChkMaxQty.Checked)
			{
				MyProject.Forms.frmTempPO.POQty = Conversions.ToDouble(grdAllRecords.GetRow().Cells[5].Value);
			}
			MyProject.Forms.frmTempPO.MinQty = Conversions.ToDouble(grdAllRecords.GetRow().Cells[4].Value);
			MyProject.Forms.frmTempPO.MaxQty = Conversions.ToDouble(grdAllRecords.GetRow().Cells[5].Value);
			MyProject.Forms.frmTempPO.Sampling = Conversions.ToDouble(grdAllRecords.GetRow().Cells[7].Value);
			MyProject.Forms.frmTempPO.Scheme = Conversions.ToDouble(grdAllRecords.GetRow().Cells[8].Value);
			MyProject.Forms.frmTempPO.FOC = Conversions.ToDouble(grdAllRecords.GetRow().Cells[9].Value);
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

	private void chkMinQty_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (chkMinQty.Checked)
			{
				ChkMaxQty.Checked = false;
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

	private void ChkMaxQty_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (ChkMaxQty.Checked)
			{
				chkMinQty.Checked = false;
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
