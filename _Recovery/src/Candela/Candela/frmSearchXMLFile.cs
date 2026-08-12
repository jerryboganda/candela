using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmSearchXMLFile : Form, IGeneral
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("grdHelp")]
	private GridEX _grdHelp;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	private global::Utility.Utility.EnumProjectForms _enumForm;

	private string _FormText;

	private NameValueCollection mobjControlListForGRN;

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
			KeyEventHandler value2 = grdHelp_KeyDown;
			ColumnActionEventHandler value3 = grdHelp_ColumnButtonClick;
			RowActionEventHandler value4 = grdHelp_RowDoubleClick;
			EventHandler value5 = grdHelp_DoubleClick;
			RowLoadEventHandler value6 = grdHelp_LoadingRow;
			if (_grdHelp != null)
			{
				_grdHelp.KeyDown -= value2;
				_grdHelp.ColumnButtonClick -= value3;
				_grdHelp.RowDoubleClick -= value4;
				_grdHelp.DoubleClick -= value5;
				_grdHelp.LoadingRow -= value6;
			}
			_grdHelp = value;
			if (_grdHelp != null)
			{
				_grdHelp.KeyDown += value2;
				_grdHelp.ColumnButtonClick += value3;
				_grdHelp.RowDoubleClick += value4;
				_grdHelp.DoubleClick += value5;
				_grdHelp.LoadingRow += value6;
			}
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
			EventHandler value2 = BtnExit_Click;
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

	public global::Utility.Utility.EnumProjectForms enumForms
	{
		get
		{
			return _enumForm;
		}
		set
		{
			_enumForm = value;
		}
	}

	public string FormText
	{
		get
		{
			return _FormText;
		}
		set
		{
			_FormText = value;
		}
	}

	[DebuggerNonUserCode]
	public frmSearchXMLFile()
	{
		base.KeyDown += frmSearchXMLFile_KeyDown;
		base.Load += frmSearchXMLFile_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmSearchXMLFile));
		this.grdHelp = new Janus.Windows.GridEX.GridEX();
		this.btnExit = new System.Windows.Forms.Button();
		((System.ComponentModel.ISupportInitialize)this.grdHelp).BeginInit();
		this.SuspendLayout();
		this.grdHelp.AllowDelete = Janus.Windows.GridEX.InheritableBoolean.True;
		this.grdHelp.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdHelp.AlternatingColors = true;
		gridEXLayout.LayoutString = resources.GetString("grdHelp_DesignTimeLayout.LayoutString");
		this.grdHelp.DesignTimeLayout = gridEXLayout;
		this.grdHelp.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdHelp.GroupByBoxVisible = false;
		this.grdHelp.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdHelp;
		System.Drawing.Point location = new System.Drawing.Point(1, 0);
		gridEX.Location = location;
		this.grdHelp.Name = "grdHelp";
		this.grdHelp.RecordNavigator = true;
		this.grdHelp.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.Default;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdHelp;
		System.Drawing.Size size = new System.Drawing.Size(328, 240);
		gridEX2.Size = size;
		this.grdHelp.TabIndex = 3;
		this.grdHelp.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdHelp.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2003;
		System.Windows.Forms.Button button = this.btnExit;
		location = new System.Drawing.Point(264, 250);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		size = new System.Drawing.Size(52, 46);
		button2.Size = size;
		this.btnExit.TabIndex = 4;
		this.btnExit.UseVisualStyleBackColor = true;
		this.AccessibleRole = System.Windows.Forms.AccessibleRole.Dialog;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.SystemColors.InactiveCaptionText;
		size = new System.Drawing.Size(328, 309);
		this.ClientSize = size;
		this.Controls.Add(this.btnExit);
		this.Controls.Add(this.grdHelp);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmSearchXMLFile";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Search Hold Files";
		((System.ComponentModel.ISupportInitialize)this.grdHelp).EndInit();
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			grdHelp.RootTable.Columns["Delete"].ButtonStyle = ButtonStyle.ButtonCell;
			grdHelp.RootTable.Columns["Delete"].ButtonDisplayMode = CellButtonDisplayMode.Always;
			if (Operators.CompareString(Condition, "frmSuppPurchaseAndReturn", TextCompare: false) == 0)
			{
				mobjControlListForGRN = ModUtlGlobalFunctions.GetFormSecurityControls("frmGRN");
				if (mobjControlListForGRN["AllowDeletingHeldInv"] == null)
				{
					grdHelp.RootTable.Columns["Delete"].Visible = false;
				}
				else
				{
					grdHelp.RootTable.Columns["Delete"].Visible = true;
				}
			}
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, grdHelp.Name, grdHelp);
			grdHelp.RootTable.Columns["Creation Time"].FormatString = "dd/MMM/yyyy hh:mm:ss tt";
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
		try
		{
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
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
			if (_enumForm == global::Utility.Utility.EnumProjectForms.frmPurchaseOrderNew)
			{
				DataTable holdingRecordsInformation = new PurchaseOrderDAL().GetHoldingRecordsInformation(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
				grdHelp.DataSource = holdingRecordsInformation;
				grdHelp.RetrieveStructure();
				ApplyGridSettings();
			}
			else if (_enumForm == global::Utility.Utility.EnumProjectForms.frmSuppPurchaseAndReturn)
			{
				DataTable holdingRecordsInformation2 = new GRNDAL().GetHoldingRecordsInformation(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
				grdHelp.DataSource = holdingRecordsInformation2;
				grdHelp.RetrieveStructure();
				ApplyGridSettings(_enumForm.ToString());
			}
			else
			{
				DirectoryInfo directoryInfo = new DirectoryInfo(Application.StartupPath + "\\SystemXML\\" + _enumForm.ToString() + "\\");
				FileInfo[] files = directoryInfo.GetFiles("M-" + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + "*.XML");
				grdHelp.DataSource = files;
				Refresh();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Console.WriteLine(ex2.Message);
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

	private void BtnExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void grdHelp_ColumnButtonClick(object sender, ColumnActionEventArgs e)
	{
		try
		{
			grdHelp.AllowDelete = InheritableBoolean.True;
			int num = (int)MessageBox.Show("Are you sure you want to delete? ", "Candela", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
			if (num != 6)
			{
				return;
			}
			if (_enumForm == global::Utility.Utility.EnumProjectForms.frmPurchaseOrderNew)
			{
				if (!new PurchaseOrderDAL().DeletedHold(grdHelp.CurrentRow.Cells[0].Text.ToString(), ModUtlVariables.gObjUserInfo.ShopInfo.ShopID))
				{
				}
			}
			else if (_enumForm == global::Utility.Utility.EnumProjectForms.frmSuppPurchaseAndReturn)
			{
				if (!new GRNDAL().DeletedHold(grdHelp.CurrentRow.Cells[0].Text.ToString(), ModUtlVariables.gObjUserInfo.ShopInfo.ShopID))
				{
				}
			}
			else if (grdHelp.RecordCount == 1)
			{
				File.Delete(Application.StartupPath + "\\SystemXML\\" + _enumForm.ToString() + "\\" + grdHelp.CurrentRow.Cells[0].Text + ".xml");
				object[] array = grdHelp.CurrentRow.Cells[0].Text.Split('-');
				File.Delete(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat(string.Concat(Application.StartupPath + "\\SystemXML\\", _enumForm.ToString()), "\\D-"), array[1]), "-"), array[2]), "-"), array[3]), ".xml")));
				grdHelp.DataSource = null;
			}
			else
			{
				File.Delete(Application.StartupPath + "\\SystemXML\\" + _enumForm.ToString() + "\\" + grdHelp.CurrentRow.Cells[0].Text + ".xml");
				object[] array2 = grdHelp.CurrentRow.Cells[0].Text.Split('-');
				File.Delete(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat(string.Concat(Application.StartupPath + "\\SystemXML\\", _enumForm.ToString()), "\\D-"), array2[1]), "-"), array2[2]), "-"), array2[3]), ".xml")));
			}
			GetAllRecords();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void frmSearchXMLFile_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			DialogResult = DialogResult.Cancel;
		}
		else if ((e.KeyCode == Keys.Control && e.KeyCode == Keys.X) ? true : false)
		{
			btnExit.PerformClick();
			Close();
		}
	}

	private void frmSearchXMLFile_Load(object sender, EventArgs e)
	{
		Text = FormText + " on Hold";
		ModUtlGlobalFunctions.ApplyStyleSheet(this, Name);
		GetAllRecords();
	}

	private void grdAllRecords_FormattingRow(object sender, RowLoadEventArgs e)
	{
	}

	private void grdHelp_DoubleClick(object sender, EventArgs e)
	{
	}

	private void grdHelp_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.KeyCode == Keys.Return)
			{
				if ((_enumForm == global::Utility.Utility.EnumProjectForms.frmPurchaseOrderNew) | (_enumForm == global::Utility.Utility.EnumProjectForms.frmSuppPurchaseAndReturn))
				{
					Tag = grdHelp.CurrentRow.Cells[0].Text;
				}
				else
				{
					Tag = grdHelp.CurrentRow.Cells[0].Text + ".xml";
				}
				DialogResult = DialogResult.OK;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void grdHelp_LoadingRow(object sender, RowLoadEventArgs e)
	{
		try
		{
			if (e.Row.RowType == RowType.Record)
			{
				e.Row.Cells[0].Text = e.Row.Cells[0].Text.Replace(".xml", "");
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
			if ((_enumForm == global::Utility.Utility.EnumProjectForms.frmPurchaseOrderNew) | (_enumForm == global::Utility.Utility.EnumProjectForms.frmSuppPurchaseAndReturn))
			{
				Tag = grdHelp.CurrentRow.Cells[0].Text;
			}
			else
			{
				Tag = grdHelp.CurrentRow.Cells[0].Text + ".xml";
			}
			DialogResult = DialogResult.OK;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}
}
