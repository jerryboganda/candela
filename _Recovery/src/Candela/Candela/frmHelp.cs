using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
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
public class frmHelp : Form
{
	public enum EnumHelp
	{
		ProductCode,
		ProductName,
		ProductItemID,
		DrugType
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabControl1")]
	private TabControl _TabControl1;

	[AccessedThroughProperty("TabPage1")]
	private TabPage _TabPage1;

	[AccessedThroughProperty("txtProductName")]
	private TextBox _txtProductName;

	[AccessedThroughProperty("txtProductCode")]
	private TextBox _txtProductCode;

	[AccessedThroughProperty("lblProductName")]
	private Label _lblProductName;

	[AccessedThroughProperty("lblProductCode")]
	private Label _lblProductCode;

	[AccessedThroughProperty("grdHelp")]
	private GridEX _grdHelp;

	private DataTable dt;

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
			EventHandler value4 = txtProductName_GotFocus;
			if (_txtProductName != null)
			{
				_txtProductName.KeyDown -= value2;
				_txtProductName.KeyUp -= value3;
				_txtProductName.GotFocus -= value4;
			}
			_txtProductName = value;
			if (_txtProductName != null)
			{
				_txtProductName.KeyDown += value2;
				_txtProductName.KeyUp += value3;
				_txtProductName.GotFocus += value4;
			}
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
			EventHandler value4 = txtProductCode_GotFocus;
			if (_txtProductCode != null)
			{
				_txtProductCode.KeyUp -= value2;
				_txtProductCode.KeyDown -= value3;
				_txtProductCode.GotFocus -= value4;
			}
			_txtProductCode = value;
			if (_txtProductCode != null)
			{
				_txtProductCode.KeyUp += value2;
				_txtProductCode.KeyDown += value3;
				_txtProductCode.GotFocus += value4;
			}
		}
	}

	internal virtual Label lblProductName
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblProductName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblProductName = value;
		}
	}

	internal virtual Label lblProductCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblProductCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblProductCode = value;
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
			RowActionEventHandler value2 = grdHelp_RowDoubleClick;
			EventHandler value3 = grdHelp_SelectionChanged;
			KeyEventHandler value4 = grdHelp_KeyDown;
			if (_grdHelp != null)
			{
				_grdHelp.RowDoubleClick -= value2;
				_grdHelp.SelectionChanged -= value3;
				_grdHelp.KeyDown -= value4;
			}
			_grdHelp = value;
			if (_grdHelp != null)
			{
				_grdHelp.RowDoubleClick += value2;
				_grdHelp.SelectionChanged += value3;
				_grdHelp.KeyDown += value4;
			}
		}
	}

	[DebuggerNonUserCode]
	public frmHelp()
	{
		base.Activated += frmHelp_Activated;
		base.FormClosing += frmHelp_FormClosing;
		base.KeyDown += frmHelp_KeyDown;
		base.Load += frmHelp_Load;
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
		this.TabControl1 = new System.Windows.Forms.TabControl();
		this.TabPage1 = new System.Windows.Forms.TabPage();
		this.grdHelp = new Janus.Windows.GridEX.GridEX();
		this.txtProductName = new System.Windows.Forms.TextBox();
		this.txtProductCode = new System.Windows.Forms.TextBox();
		this.lblProductName = new System.Windows.Forms.Label();
		this.lblProductCode = new System.Windows.Forms.Label();
		this.TabControl1.SuspendLayout();
		this.TabPage1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdHelp).BeginInit();
		this.SuspendLayout();
		this.TabControl1.Controls.Add(this.TabPage1);
		System.Windows.Forms.TabControl tabControl = this.TabControl1;
		System.Drawing.Point location = new System.Drawing.Point(2, 3);
		tabControl.Location = location;
		this.TabControl1.Name = "TabControl1";
		this.TabControl1.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabControl2 = this.TabControl1;
		System.Drawing.Size size = new System.Drawing.Size(733, 511);
		tabControl2.Size = size;
		this.TabControl1.TabIndex = 0;
		this.TabPage1.Controls.Add(this.grdHelp);
		this.TabPage1.Controls.Add(this.txtProductName);
		this.TabPage1.Controls.Add(this.txtProductCode);
		this.TabPage1.Controls.Add(this.lblProductName);
		this.TabPage1.Controls.Add(this.lblProductCode);
		System.Windows.Forms.TabPage tabPage = this.TabPage1;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.TabPage1.Name = "TabPage1";
		System.Windows.Forms.TabPage tabPage2 = this.TabPage1;
		System.Windows.Forms.Padding padding = new System.Windows.Forms.Padding(3);
		tabPage2.Padding = padding;
		System.Windows.Forms.TabPage tabPage3 = this.TabPage1;
		size = new System.Drawing.Size(725, 485);
		tabPage3.Size = size;
		this.TabPage1.TabIndex = 0;
		this.TabPage1.Text = "Product Code Help";
		this.TabPage1.UseVisualStyleBackColor = true;
		this.grdHelp.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdHelp.AlternatingColors = true;
		this.grdHelp.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdHelp.EnterKeyBehavior = Janus.Windows.GridEX.EnterKeyBehavior.None;
		this.grdHelp.FilterMode = Janus.Windows.GridEX.FilterMode.Automatic;
		this.grdHelp.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdHelp.GroupByBoxVisible = false;
		this.grdHelp.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdHelp;
		location = new System.Drawing.Point(6, 45);
		gridEX.Location = location;
		this.grdHelp.Name = "grdHelp";
		this.grdHelp.RecordNavigator = true;
		this.grdHelp.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdHelp;
		size = new System.Drawing.Size(713, 437);
		gridEX2.Size = size;
		this.grdHelp.TabIndex = 3;
		this.grdHelp.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdHelp.TabStop = false;
		this.grdHelp.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2003;
		System.Windows.Forms.TextBox textBox = this.txtProductName;
		location = new System.Drawing.Point(174, 19);
		textBox.Location = location;
		this.txtProductName.Name = "txtProductName";
		System.Windows.Forms.TextBox textBox2 = this.txtProductName;
		size = new System.Drawing.Size(162, 20);
		textBox2.Size = size;
		this.txtProductName.TabIndex = 2;
		System.Windows.Forms.TextBox textBox3 = this.txtProductCode;
		location = new System.Drawing.Point(6, 19);
		textBox3.Location = location;
		this.txtProductCode.Name = "txtProductCode";
		System.Windows.Forms.TextBox textBox4 = this.txtProductCode;
		size = new System.Drawing.Size(162, 20);
		textBox4.Size = size;
		this.txtProductCode.TabIndex = 1;
		this.lblProductName.AutoSize = true;
		this.lblProductName.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label = this.lblProductName;
		location = new System.Drawing.Point(171, 3);
		label.Location = location;
		this.lblProductName.Name = "lblProductName";
		System.Windows.Forms.Label label2 = this.lblProductName;
		size = new System.Drawing.Size(87, 13);
		label2.Size = size;
		this.lblProductName.TabIndex = 1;
		this.lblProductName.Text = "Product Name";
		this.lblProductCode.AutoSize = true;
		this.lblProductCode.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label3 = this.lblProductCode;
		location = new System.Drawing.Point(3, 3);
		label3.Location = location;
		this.lblProductCode.Name = "lblProductCode";
		System.Windows.Forms.Label label4 = this.lblProductCode;
		size = new System.Drawing.Size(84, 13);
		label4.Size = size;
		this.lblProductCode.TabIndex = 0;
		this.lblProductCode.Text = "Product Code";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(733, 514);
		this.ClientSize = size;
		this.Controls.Add(this.TabControl1);
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmHelp";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Product Code Help";
		this.TabControl1.ResumeLayout(false);
		this.TabPage1.ResumeLayout(false);
		this.TabPage1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdHelp).EndInit();
		this.ResumeLayout(false);
	}

	public void ShowRecord()
	{
		try
		{
			string text = "";
			text = "select product_code AS [ProductCode], item_name AS [ProductName], product_item_id AS [ProductItemID], field_name AS [DrugType] from tblDefProducts inner join tblProductItem on tblDefProducts.product_id=tblProductItem.product_id inner join cboProductLifeType on tblDefProducts.product_life_type=cboProductLifeType.product_life_type_id where field_name in ('Narcotics','Drug','Narcotic', 'Norcotic', 'Norcotics')";
			dt = new DAL.DALReports().GetDataTable(text);
			grdHelp.DataSource = dt;
			grdHelp.RetrieveStructure();
			ApplyGridSetting();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public void ApplyGridSetting()
	{
		try
		{
			grdHelp.RootTable.Columns[2].Visible = false;
			grdHelp.RootTable.Columns[3].Visible = false;
			grdHelp.RootTable.Columns[0].Width = 268;
			grdHelp.RootTable.Columns[1].Width = 425;
			grdHelp.RootTable.Columns[0].Visible = true;
			grdHelp.RootTable.Columns[1].Visible = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmHelp_Activated(object sender, EventArgs e)
	{
		try
		{
			ModUtlGlobalFunctions.ApplyStyleSheet(this, Name);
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

	private void frmHelp_FormClosing(object sender, FormClosingEventArgs e)
	{
		e.Cancel = true;
		Hide();
	}

	private void frmHelp_KeyDown(object sender, KeyEventArgs e)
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

	private void frmHelp_Load(object sender, EventArgs e)
	{
		try
		{
			Icon = Icon.FromHandle(((Bitmap)ModUtlVariables.gobjMyImageListForOperationBar.Images["Candela2"]).GetHicon());
			rptControlDrugReport.product_item_id = 0m;
			rptControlDrugReport.product_code = "";
			rptControlDrugReport.product_name = "";
			ShowRecord();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			frmHelp_Activated(this, e);
			ProjectData.ClearProjectError();
		}
	}

	private void txtProductCode_GotFocus(object sender, EventArgs e)
	{
		txtProductCode.SelectAll();
	}

	private void txtProductCode_KeyDown(object sender, KeyEventArgs e)
	{
		checked
		{
			try
			{
				if (e.KeyCode == Keys.Escape)
				{
					Close();
				}
				if (grdHelp.RowCount < 1)
				{
					return;
				}
				if (e.KeyCode == Keys.Return)
				{
					MyProject.Forms.rptControlDrugReport.txtProduct.Text = Conversions.ToString(grdHelp.GetRow().Cells[0].Value);
					rptControlDrugReport.product_item_id = Conversions.ToDecimal(grdHelp.GetRow().Cells[2].Value);
					rptControlDrugReport.product_code = Conversions.ToString(grdHelp.GetRow().Cells[0].Value);
					rptControlDrugReport.product_name = Conversions.ToString(grdHelp.GetRow().Cells[1].Value);
					Close();
				}
				if (e.KeyCode == Keys.Escape)
				{
					Close();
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
			if (((e.KeyCode == Keys.OemOpenBrackets) | (e.KeyCode == Keys.OemCloseBrackets)) || ((e.KeyCode == Keys.Down) | (e.KeyCode == Keys.Up) | (e.KeyCode == Keys.F1) | (e.KeyCode == Keys.F5) | (e.KeyCode == Keys.F6) | (e.KeyCode == Keys.F4) | (e.KeyCode == Keys.Return) | (e.KeyCode == Keys.Tab)))
			{
				return;
			}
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
			DataView dataSource = (((text2.ToString().Trim().Length >= 1 || text.ToString().Length >= 1) && 0 == 0) ? global::Utility.Utility.GetFilterDataFromDataTable(dt, text + "[ProductCode] like '" + text2 + "%'", "[ProductCode]") : dt.DefaultView);
			grdHelp.DataSource = dataSource;
			dataSource = null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void txtProductName_GotFocus(object sender, EventArgs e)
	{
		txtProductName.SelectAll();
	}

	private void txtProductName_KeyDown(object sender, KeyEventArgs e)
	{
		checked
		{
			try
			{
				if (e.KeyCode == Keys.Escape)
				{
					txtProductName.Text = "";
					Close();
				}
				if (grdHelp.RowCount < 1)
				{
					return;
				}
				if (e.KeyCode == Keys.Return)
				{
					MyProject.Forms.rptControlDrugReport.txtProduct.Text = Conversions.ToString(grdHelp.GetRow().Cells[0].Value);
					rptControlDrugReport.product_item_id = Conversions.ToDecimal(grdHelp.GetRow().Cells[2].Value);
					rptControlDrugReport.product_code = Conversions.ToString(grdHelp.GetRow().Cells[0].Value);
					rptControlDrugReport.product_name = Conversions.ToString(grdHelp.GetRow().Cells[1].Value);
					Close();
				}
				if (e.KeyCode == Keys.Escape)
				{
					txtProductName.Text = "";
					Close();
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

	private void txtProductName_KeyUp(object sender, KeyEventArgs e)
	{
		try
		{
			if (((e.KeyCode == Keys.OemOpenBrackets) | (e.KeyCode == Keys.OemCloseBrackets)) || ((e.KeyCode == Keys.Down) | (e.KeyCode == Keys.Up) | (e.KeyCode == Keys.F1) | (e.KeyCode == Keys.F5) | (e.KeyCode == Keys.F6) | (e.KeyCode == Keys.F4) | (e.KeyCode == Keys.Return) | (e.KeyCode == Keys.Tab)))
			{
				return;
			}
			string text = "";
			string text2;
			if (txtProductName.Text.Trim().Length > 1)
			{
				if (Operators.CompareString(txtProductName.Text.Trim().Substring(0, 1), "*", TextCompare: false) == 0)
				{
					text2 = ("%" + txtProductName.Text.Trim().Substring(1).Replace("*", "[*]")).ToString().Replace("'", "''");
					text2 = ("%" + text2.ToString().Trim().Substring(1)
						.Replace("%", "[%]")).ToString().Replace("'", "''");
				}
				else
				{
					text2 = (txtProductName.Text.Trim().Substring(0, 1) + txtProductName.Text.Trim().Substring(1).Replace("*", "[*]")).ToString().Replace("'", "''");
					text2 = (txtProductName.Text.Trim().Substring(0, 1) + text2.ToString().Trim().Substring(1)
						.Replace("%", "[%]")).ToString().Replace("'", "''");
				}
			}
			else
			{
				text2 = txtProductName.Text.Trim().Replace("'", "''");
			}
			DataView dataSource = (((text2.ToString().Trim().Length >= 1 || text.ToString().Length >= 1) && 0 == 0) ? global::Utility.Utility.GetFilterDataFromDataTable(dt, text + "[ProductName] like '" + text2 + "%'", "[ProductName]") : dt.DefaultView);
			grdHelp.DataSource = dataSource;
			dataSource = null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void grdHelp_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			if (grdHelp.RecordCount > 0)
			{
				if (grdHelp.GetRow().RowType == RowType.FilterRow)
				{
					grdHelp.Row = 0;
				}
				MyProject.Forms.rptControlDrugReport.txtProduct.Text = Conversions.ToString(grdHelp.GetRow().Cells[0].Value);
				rptControlDrugReport.product_item_id = Conversions.ToDecimal(grdHelp.GetRow().Cells[2].Value);
				Close();
			}
		}
		else if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void grdHelp_RowDoubleClick(object sender, RowActionEventArgs e)
	{
		rptControlDrugReport.product_code = Conversions.ToString(grdHelp.GetRow().Cells[0].Value);
		rptControlDrugReport.product_name = Conversions.ToString(grdHelp.GetRow().Cells[1].Value);
		MyProject.Forms.rptControlDrugReport.txtProduct.Text = Conversions.ToString(grdHelp.GetRow().Cells[1].Value);
		rptControlDrugReport.product_item_id = Conversions.ToDecimal(grdHelp.GetRow().Cells[2].Value);
		Close();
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
