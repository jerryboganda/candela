using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Candela.My;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmHMSSales : Form, IGeneral
{
	private enum EnumGridWebStore
	{
		OrderId,
		ShopId,
		OrderDate,
		Status,
		Comments
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("grpBoxMain")]
	private GroupBox _grpBoxMain;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("KeyTimer")]
	private Timer _KeyTimer;

	[AccessedThroughProperty("TextBox1")]
	private TextBox _TextBox1;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	private NameValueCollection mobjControlList;

	private bool byPassRest;

	private Process OSK;

	private string barcode;

	private DateTime lastTime;

	private static string GlobalString = string.Empty;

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

	internal virtual GroupBox grpBoxMain
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpBoxMain;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpBoxMain = value;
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
			KeyEventHandler value2 = grdAllRecords_KeyDown;
			EventHandler value3 = grdAllRecords_SelectionChanged;
			RowActionEventHandler value4 = grdAllRecords_RowDoubleClick;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.KeyDown -= value2;
				_grdAllRecords.SelectionChanged -= value3;
				_grdAllRecords.RowDoubleClick -= value4;
			}
			_grdAllRecords = value;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.KeyDown += value2;
				_grdAllRecords.SelectionChanged += value3;
				_grdAllRecords.RowDoubleClick += value4;
			}
		}
	}

	internal virtual Timer KeyTimer
	{
		[DebuggerNonUserCode]
		get
		{
			return _KeyTimer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_KeyTimer = value;
		}
	}

	internal virtual TextBox TextBox1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TextBox1 = value;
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
		this.btnExit = new System.Windows.Forms.Button();
		this.grpBoxMain = new System.Windows.Forms.GroupBox();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.KeyTimer = new System.Windows.Forms.Timer(this.components);
		this.grpBoxMain.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.SuspendLayout();
		System.Windows.Forms.Button button = this.btnExit;
		System.Drawing.Point location = new System.Drawing.Point(671, 427);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		System.Drawing.Size size = new System.Drawing.Size(48, 48);
		button2.Size = size;
		this.btnExit.TabIndex = 6;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		this.grpBoxMain.Controls.Add(this.UiCtrlGridBar1);
		this.grpBoxMain.Controls.Add(this.grdAllRecords);
		System.Windows.Forms.GroupBox groupBox = this.grpBoxMain;
		location = new System.Drawing.Point(4, 0);
		groupBox.Location = location;
		this.grpBoxMain.Name = "grpBoxMain";
		System.Windows.Forms.GroupBox groupBox2 = this.grpBoxMain;
		size = new System.Drawing.Size(726, 421);
		groupBox2.Size = size;
		this.grpBoxMain.TabIndex = 7;
		this.grpBoxMain.TabStop = false;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(8, 12);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(712, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 14;
		this.UiCtrlGridBar1.TabStop = false;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdAllRecords.HideColumnsWhenGrouped = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(8, 43);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RecordNavigator = true;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(712, 369);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 3;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(731, 485);
		this.ClientSize = size;
		this.Controls.Add(this.grpBoxMain);
		this.Controls.Add(this.btnExit);
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmHMSSales";
		this.ShowInTaskbar = false;
		this.Text = "Online Sales";
		this.grpBoxMain.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.ResumeLayout(false);
	}

	public frmHMSSales()
	{
		base.Activated += frmHMSSales_Activated;
		base.Load += frmHMSSales_Load;
		base.KeyDown += frmHMSSales_KeyDown;
		__ENCAddToList(this);
		try
		{
			InitializeComponent();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void frmHMSSales_Activated(object sender, EventArgs e)
	{
	}

	private void frmHMSSales_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(MyProject.Forms.frmSaleAndReturn.Name.ToString());
			if ((mobjControlList["BypassEConnectRestr"] == null && Operators.CompareString(ShopDAL.GetShopConfigurationValue(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, "IsWebShop").ToUpper(), "TRUE", TextCompare: false) == 0) ? true : false)
			{
				byPassRest = false;
				grdAllRecords.Enabled = false;
			}
			else
			{
				byPassRest = true;
				grdAllRecords.Enabled = true;
			}
			Icon = Icon.FromHandle(((Bitmap)ModUtlVariables.gobjMyImageListForOperationBar.Images["Candela2"]).GetHicon());
			if (grdAllRecords.RowCount > 0)
			{
				grdAllRecords.DataSource = ((DataTable)grdAllRecords.DataSource).Clone();
				ApplyGridSettings();
			}
			grdAllRecords.Col = 0;
			if (grdAllRecords.FilterMode != FilterMode.None)
			{
			}
			Application.DoEvents();
			Application.DoEvents();
			GetPendingOrders();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public void GetPendingOrders(string condition = "")
	{
		try
		{
			string text = "";
			string text2 = "";
			text = " Select distinct (sale_id) as [Order ID],sale_date as [Order Date], shop_id as [Shop ID],Status,Comments from tblsaleshms where Status ='Processing' and shop_id = " + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + " " + condition + " ";
			DataTable dataTable = new DAL.DALReports().GetDataTable(text);
			if (grdAllRecords.RowCount > 0)
			{
				grdAllRecords.DataSource = null;
			}
			grdAllRecords.DataSource = dataTable;
			grdAllRecords.RetrieveStructure();
			ApplyGridSettings();
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			throw new Exception(ex2.Message);
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
	}

	private DataTable FilterOrders(string orderid)
	{
		try
		{
			return (DataTable)((DataTable)grdAllRecords.DataSource).Compute("OrderId = " + orderid + " ", "");
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void grdAllRecords_RowDoubleClick(object sender, RowActionEventArgs e)
	{
		try
		{
			MyProject.Forms.frmSaleAndReturn.ReSetControls();
			string text = grdAllRecords.GetValue(0).ToString();
			string text2 = "";
			string text3 = "";
			text2 = "SELECT sli.sale_id, sli.Product_code, ISNULL(sli.qty, 0) AS Qty, ISNULL(sli.ItemAmount, 0) AS ItemAmount, ISNULL(sh.Comments, '') AS Comments, sli.Status, ISNULL(sli.ItemAmount, 0) * ISNULL(sli.qty, 0) AS ItemTotal, ISNULL(sli.avg_Cost, 0) AS ShippingCost, sh.Cust_name AS CustomerName FROM tblSalesLineItemsHMS sli INNER JOIN tblSalesHMS sh ON sli.sale_id = sh.sale_id AND sli.shop_id = sh.shop_id WHERE sli.sale_id = '" + text + "' AND sli.shop_id = " + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + " ";
			MyProject.Forms.frmSaleAndReturn.dtWebstoreSales = new DAL.DALReports().GetDataTable(text2);
			if (MyProject.Forms.frmSaleAndReturn.dtWebstoreSales.Rows.Count > 0)
			{
				MyProject.Forms.frmSaleAndReturn.OnlineStoreAction = "Load";
				Close();
			}
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			throw new Exception(ex2.Message);
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			grdAllRecords.RootTable.Columns[0].FormatString = "";
			grdAllRecords.RootTable.Columns[1].FormatString = "";
			grdAllRecords.RootTable.Columns[2].FormatString = "";
			grdAllRecords.RootTable.Columns[3].FormatString = "";
			grdAllRecords.RootTable.Columns[4].FormatString = "";
			grdAllRecords.RootTable.Columns[1].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[2].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[1].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[2].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.GroupByBoxVisible = false;
			grdAllRecords.TotalRow = InheritableBoolean.False;
			grdAllRecords.RecordNavigator = true;
			if (!byPassRest)
			{
				grdAllRecords.FilterMode = FilterMode.None;
			}
			else
			{
				grdAllRecords.FilterMode = FilterMode.Automatic;
			}
			grdAllRecords.RootTable.RowHeight = 25;
			grdAllRecords.HeaderFormatStyle.FontSize = 13f;
			grdAllRecords.Font = new Font("Microsoft Sans Serif", 12f, FontStyle.Regular, GraphicsUnit.Point, 0);
			grdAllRecords.ScrollBarWidth = 25;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw new Exception(ex2.Message);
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

	private void frmHMSSales_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.Control & (e.KeyCode == Keys.X))
			{
				Close();
			}
			if (OSK != null && ((!OSK.HasExited && e.KeyCode == Keys.Escape) ? true : false))
			{
				try
				{
					OSK.Kill();
					OSK.Close();
					OSK = null;
					return;
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					ProjectData.ClearProjectError();
					return;
				}
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ProjectData.ClearProjectError();
		}
	}

	private void grdAllRecords_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode != Keys.Return)
		{
			return;
		}
		try
		{
			if (grdAllRecords.GetRow().RowType == RowType.Record)
			{
				RowActionEventArgs e2 = default(RowActionEventArgs);
				grdAllRecords_RowDoubleClick(RuntimeHelpers.GetObjectValue(sender), e2);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void grdAllRecords_SelectionChanged(object sender, EventArgs e)
	{
		try
		{
			if (grdAllRecords.RecordCount != 0 && grdAllRecords.GetRow().RowType == RowType.Record)
			{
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

	private void btnloadOrders_Click(object sender, EventArgs e)
	{
		try
		{
			GetPendingOrders();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void Label1_Click(object sender, EventArgs e)
	{
	}
}
