using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic.CompilerServices;

namespace Candela;

[DesignerGenerated]
public class frmSTRHelp : Form
{
	public enum EnumGridHelp
	{
		STRNo,
		ReceiveDate,
		Status
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("btnSearch")]
	private Button _btnSearch;

	[AccessedThroughProperty("dtpEnd")]
	private DateTimePicker _dtpEnd;

	[AccessedThroughProperty("dtpStart")]
	private DateTimePicker _dtpStart;

	[AccessedThroughProperty("grdHelp")]
	private GridEX _grdHelp;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	private int _ShopID;

	internal virtual Panel Panel1
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel1 = value;
		}
	}

	internal virtual Panel Panel2
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel2 = value;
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

	internal virtual DateTimePicker dtpEnd
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpEnd;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpEnd = value;
		}
	}

	internal virtual DateTimePicker dtpStart
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpStart;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpStart = value;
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
			EventHandler value2 = grdHelp_DoubleClick;
			if (_grdHelp != null)
			{
				_grdHelp.DoubleClick -= value2;
			}
			_grdHelp = value;
			if (_grdHelp != null)
			{
				_grdHelp.DoubleClick += value2;
			}
		}
	}

	internal virtual Label Label1
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label1 = value;
		}
	}

	public int ShopID
	{
		set
		{
			_ShopID = value;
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
		this.Panel1 = new System.Windows.Forms.Panel();
		this.Label1 = new System.Windows.Forms.Label();
		this.btnSearch = new System.Windows.Forms.Button();
		this.dtpEnd = new System.Windows.Forms.DateTimePicker();
		this.dtpStart = new System.Windows.Forms.DateTimePicker();
		this.Panel2 = new System.Windows.Forms.Panel();
		this.grdHelp = new Janus.Windows.GridEX.GridEX();
		this.Panel1.SuspendLayout();
		this.Panel2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdHelp).BeginInit();
		this.SuspendLayout();
		this.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel1.Controls.Add(this.Label1);
		this.Panel1.Controls.Add(this.btnSearch);
		this.Panel1.Controls.Add(this.dtpEnd);
		this.Panel1.Controls.Add(this.dtpStart);
		System.Windows.Forms.Panel panel = this.Panel1;
		System.Drawing.Point location = new System.Drawing.Point(0, 1);
		panel.Location = location;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel2 = this.Panel1;
		System.Drawing.Size size = new System.Drawing.Size(475, 49);
		panel2.Size = size;
		this.Panel1.TabIndex = 0;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label = this.Label1;
		location = new System.Drawing.Point(188, 10);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		size = new System.Drawing.Size(13, 13);
		label2.Size = size;
		this.Label1.TabIndex = 1;
		this.Label1.Text = "_";
		System.Windows.Forms.Button button = this.btnSearch;
		location = new System.Drawing.Point(384, 7);
		button.Location = location;
		this.btnSearch.Name = "btnSearch";
		System.Windows.Forms.Button button2 = this.btnSearch;
		size = new System.Drawing.Size(81, 32);
		button2.Size = size;
		this.btnSearch.TabIndex = 3;
		this.btnSearch.Text = "Search";
		this.btnSearch.UseVisualStyleBackColor = true;
		this.dtpEnd.CustomFormat = "dd/MMM/yyyy";
		this.dtpEnd.Font = new System.Drawing.Font("Century Gothic", 15f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.dtpEnd.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpEnd;
		location = new System.Drawing.Point(207, 7);
		dateTimePicker.Location = location;
		this.dtpEnd.Name = "dtpEnd";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpEnd;
		size = new System.Drawing.Size(171, 32);
		dateTimePicker2.Size = size;
		this.dtpEnd.TabIndex = 2;
		this.dtpStart.CustomFormat = "dd/MMM/yyyy";
		this.dtpStart.Font = new System.Drawing.Font("Century Gothic", 15f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.dtpStart.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpStart;
		location = new System.Drawing.Point(12, 7);
		dateTimePicker3.Location = location;
		this.dtpStart.Name = "dtpStart";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpStart;
		size = new System.Drawing.Size(170, 32);
		dateTimePicker4.Size = size;
		this.dtpStart.TabIndex = 0;
		this.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel2.Controls.Add(this.grdHelp);
		System.Windows.Forms.Panel panel3 = this.Panel2;
		location = new System.Drawing.Point(0, 56);
		panel3.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel4 = this.Panel2;
		size = new System.Drawing.Size(479, 263);
		panel4.Size = size;
		this.Panel2.TabIndex = 1;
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
		location = new System.Drawing.Point(2, 4);
		gridEX.Location = location;
		this.grdHelp.Name = "grdHelp";
		this.grdHelp.RecordNavigator = true;
		this.grdHelp.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdHelp;
		size = new System.Drawing.Size(472, 254);
		gridEX2.Size = size;
		this.grdHelp.TabIndex = 0;
		this.grdHelp.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdHelp.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2003;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(478, 318);
		this.ClientSize = size;
		this.Controls.Add(this.Panel2);
		this.Controls.Add(this.Panel1);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmSTRHelp";
		this.Text = "STR Help";
		this.Panel1.ResumeLayout(false);
		this.Panel1.PerformLayout();
		this.Panel2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdHelp).EndInit();
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			grdHelp.TotalRow = InheritableBoolean.True;
			grdHelp.AutomaticSort = false;
			foreach (GridEXColumn column in grdHelp.RootTable.Columns)
			{
				column.FormatString = string.Empty;
			}
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, grdHelp.Name, grdHelp);
			grdHelp.RootTable.RowHeight = 25;
			grdHelp.HeaderFormatStyle.FontSize = 13f;
			grdHelp.Font = new Font("Microsoft Sans Serif", 12f, FontStyle.Regular, GraphicsUnit.Point, 0);
			grdHelp.RootTable.Columns[0].Width = 100;
			grdHelp.RootTable.Columns[1].Width = 180;
			grdHelp.RootTable.Columns[2].Width = 170;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void frmCustomerHelp_Load(object sender, EventArgs e)
	{
		try
		{
			Icon = Icon.FromHandle(((Bitmap)ModUtlVariables.gobjMyImageListForOperationBar.Images["Candela2"]).GetHicon());
			dtpStart.Font = new Font("Century Gothic", 15f, FontStyle.Regular, GraphicsUnit.Point);
			dtpEnd.Font = new Font("Century Gothic", 15f, FontStyle.Regular, GraphicsUnit.Point);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public frmSTRHelp()
	{
		base.Load += frmCustomerHelp_Load;
		__ENCAddToList(this);
		_ShopID = 0;
		InitializeComponent();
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

	private void btnSearch_Click(object sender, EventArgs e)
	{
		try
		{
			grdHelp.TotalRow = InheritableBoolean.False;
			grdHelp.DataSource = null;
			grdHelp.ClearStructure();
			grdHelp.Refresh();
			string strSql = "SELECT     str_number as [STR No], receive_date as [Receive Date], str_status as [STR Status] From tblStrs Where (tblStrs.receive_shop_id in (" + Conversions.ToString(_ShopID) + "  )) AND  (tblStrs.receive_date BETWEEN convert(DATETIME ,'" + dtpStart.Value.ToString("yyyy-MM-dd") + "',102) AND convert(datetime,'" + dtpEnd.Value.ToString("yyyy-MM-dd") + "',102) )   ORDER BY str_number DESC";
			DataTable dataTable = new DALReports().GetDataTable(strSql);
			grdHelp.DataSource = dataTable;
			grdHelp.RetrieveStructure();
			ApplyGridSettings();
			dataTable = null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}
}
