using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmWOStockLevel : Form, IGeneral
{
	private enum EnumGrdStock
	{
		MaterialName,
		MaterialCode,
		WorkOrderQty,
		Inventory,
		Difference,
		Status
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("UiCtrlGridBar2")]
	private uiCtrlGridBar _UiCtrlGridBar2;

	[AccessedThroughProperty("grdStockLevel")]
	private GridEX _grdStockLevel;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	private NameValueCollection mobjControlList;

	public WOStockLevel objModel;

	private WOStockLevelDAL objDAL;

	private int intValueRound;

	private int intQtyRound;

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

	internal virtual uiCtrlGridBar UiCtrlGridBar2
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlGridBar2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlGridBar2 = value;
		}
	}

	internal virtual GridEX grdStockLevel
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdStockLevel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdStockLevel = value;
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
			_btnExit = value;
		}
	}

	public frmWOStockLevel()
	{
		base.KeyDown += frmWOStockLevel_KeyDown;
		base.Load += frmWOStockLevel_Load;
		__ENCAddToList(this);
		objModel = new WOStockLevel();
		objDAL = new WOStockLevelDAL();
		intValueRound = Conversions.ToInteger(new ProductionConfigurationDAL().GetProductionConfigurationValue("DecimalPointsInValue"));
		intQtyRound = Conversions.ToInteger(new ProductionConfigurationDAL().GetProductionConfigurationValue("DecimalPointsInQty"));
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
		Janus.Windows.GridEX.GridEXLayout gridEXLayout = new Janus.Windows.GridEX.GridEXLayout();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmWOStockLevel));
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.UiCtrlGridBar2 = new Candela.uiCtrlGridBar();
		this.grdStockLevel = new Janus.Windows.GridEX.GridEX();
		this.btnExit = new System.Windows.Forms.Button();
		this.GroupBox1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdStockLevel).BeginInit();
		this.SuspendLayout();
		this.GroupBox1.Controls.Add(this.UiCtrlGridBar2);
		this.GroupBox1.Controls.Add(this.grdStockLevel);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		System.Drawing.Point location = new System.Drawing.Point(5, 5);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		System.Drawing.Size size = new System.Drawing.Size(656, 309);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 7;
		this.GroupBox1.TabStop = false;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar2;
		location = new System.Drawing.Point(7, 15);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar2.MyGrid = this.grdStockLevel;
		this.UiCtrlGridBar2.Name = "UiCtrlGridBar2";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar2;
		size = new System.Drawing.Size(561, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar2.TabIndex = 8;
		this.UiCtrlGridBar2.TabStop = false;
		this.grdStockLevel.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		gridEXLayout.LayoutString = resources.GetString("grdStockLevel_DesignTimeLayout.LayoutString");
		this.grdStockLevel.DesignTimeLayout = gridEXLayout;
		this.grdStockLevel.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdStockLevel.EmptyRows = true;
		this.grdStockLevel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdStockLevel.GroupByBoxVisible = false;
		this.grdStockLevel.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdStockLevel;
		location = new System.Drawing.Point(7, 47);
		gridEX.Location = location;
		this.grdStockLevel.Name = "grdStockLevel";
		this.grdStockLevel.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdStockLevel;
		size = new System.Drawing.Size(643, 254);
		gridEX2.Size = size;
		this.grdStockLevel.TabIndex = 7;
		this.grdStockLevel.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdStockLevel.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.btnExit.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		System.Windows.Forms.Button button = this.btnExit;
		location = new System.Drawing.Point(602, 325);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button2.Size = size;
		this.btnExit.TabIndex = 10;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.CancelButton = this.btnExit;
		size = new System.Drawing.Size(662, 380);
		this.ClientSize = size;
		this.Controls.Add(this.btnExit);
		this.Controls.Add(this.GroupBox1);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.Name = "frmWOStockLevel";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Work Order Stock Level";
		this.GroupBox1.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdStockLevel).EndInit();
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			grdStockLevel.RootTable.Columns[2].FormatString = "";
			grdStockLevel.RootTable.Columns[3].FormatString = "";
			grdStockLevel.RootTable.Columns[4].FormatString = "";
			grdStockLevel.RootTable.Columns[2].TextAlignment = TextAlignment.Far;
			grdStockLevel.RootTable.Columns[3].TextAlignment = TextAlignment.Far;
			grdStockLevel.RootTable.Columns[4].TextAlignment = TextAlignment.Far;
			grdStockLevel.RootTable.Columns[2].FormatString = Strings.Format(Math.Round(0m, intQtyRound), Conversions.ToString(Interaction.IIf(intQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', intQtyRound))));
			grdStockLevel.RootTable.Columns[3].FormatString = Strings.Format(Math.Round(0m, intQtyRound), Conversions.ToString(Interaction.IIf(intQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', intQtyRound))));
			grdStockLevel.RootTable.Columns[4].FormatString = Strings.Format(Math.Round(0m, intQtyRound), Conversions.ToString(Interaction.IIf(intQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', intQtyRound))));
			grdStockLevel.EmptyRows = false;
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdStockLevel", grdStockLevel);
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
			DataTable workOrderStockLevel = objDAL.GetWorkOrderStockLevel(objModel.WorkOrderID, objModel.ColorID, objModel.ShopID);
			if (workOrderStockLevel.Rows.Count > 0)
			{
				grdStockLevel.DataSource = workOrderStockLevel;
				grdStockLevel.RetrieveStructure();
			}
			else
			{
				ModUtlGlobalFunctions.ShowValidationMessage("Materials against this workorder are not available at the selected shop.");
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

	private void frmWOStockLevel_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.Control & (e.KeyCode == Keys.Escape))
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

	private void frmWOStockLevel_Load(object sender, EventArgs e)
	{
		try
		{
			GetAllRecords();
			ApplyGridSettings();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}
}
