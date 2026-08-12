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
public class frmAPILicense : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("grdDtlRecords")]
	private GridEX _grdDtlRecords;

	[AccessedThroughProperty("btnClose")]
	private Button _btnClose;

	internal virtual GridEX grdDtlRecords
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdDtlRecords;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdDtlRecords = value;
		}
	}

	internal virtual Button btnClose
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnClose;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnClose_Click;
			if (_btnClose != null)
			{
				_btnClose.Click -= value2;
			}
			_btnClose = value;
			if (_btnClose != null)
			{
				_btnClose.Click += value2;
			}
		}
	}

	[DebuggerNonUserCode]
	public frmAPILicense()
	{
		base.Load += frmAPILicense_Load;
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
		this.grdDtlRecords = new Janus.Windows.GridEX.GridEX();
		this.btnClose = new System.Windows.Forms.Button();
		((System.ComponentModel.ISupportInitialize)this.grdDtlRecords).BeginInit();
		this.SuspendLayout();
		this.grdDtlRecords.AllowDelete = Janus.Windows.GridEX.InheritableBoolean.True;
		gridEXLayout.LayoutString = "<GridEXLayoutData><RootTable><GroupCondition /></RootTable></GridEXLayoutData>";
		this.grdDtlRecords.DesignTimeLayout = gridEXLayout;
		this.grdDtlRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdDtlRecords.EnterKeyBehavior = Janus.Windows.GridEX.EnterKeyBehavior.NextCell;
		this.grdDtlRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdDtlRecords.FrozenColumns = 7;
		this.grdDtlRecords.GroupByBoxVisible = false;
		this.grdDtlRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdDtlRecords;
		System.Drawing.Point location = new System.Drawing.Point(1, -1);
		gridEX.Location = location;
		this.grdDtlRecords.Name = "grdDtlRecords";
		this.grdDtlRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		this.grdDtlRecords.ShowErrors = false;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdDtlRecords;
		System.Drawing.Size size = new System.Drawing.Size(505, 328);
		gridEX2.Size = size;
		this.grdDtlRecords.TabIndex = 5;
		this.grdDtlRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdDtlRecords.Tag = "NotSearchScreen";
		this.grdDtlRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		System.Windows.Forms.Button button = this.btnClose;
		location = new System.Drawing.Point(395, 333);
		button.Location = location;
		this.btnClose.Name = "btnClose";
		System.Windows.Forms.Button button2 = this.btnClose;
		size = new System.Drawing.Size(111, 23);
		button2.Size = size;
		this.btnClose.TabIndex = 6;
		this.btnClose.Text = "Close";
		this.btnClose.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		size = new System.Drawing.Size(518, 370);
		this.ClientSize = size;
		this.Controls.Add(this.btnClose);
		this.Controls.Add(this.grdDtlRecords);
		this.Name = "frmAPILicense";
		this.ShowInTaskbar = false;
		this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
		this.Text = "API Information";
		((System.ComponentModel.ISupportInitialize)this.grdDtlRecords).EndInit();
		this.ResumeLayout(false);
	}

	private void btnClose_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void FillGrid()
	{
		try
		{
			string strSql = "With CTE (AppId, AppKey ,ApiGroup, Del)  As(select ApiGroup as AppId, LicenseValue as AppKey ,ApiGroup , row_number() over (partition by  APIGroup order by APIGroup desc) as Del  from tblmultirowdata where isnull(LicenseValue,'') <> '')  select * from CTE Where Del =2  and ApiGroup <> ''  union all  select convert(nvarchar(200), LicenseID) as AppId ,LicenseValue as AppKey,APIName, '' as Del from tblmultirowdata where ApiGroup = '' and isnull(LicenseValue,'') <> ''";
			DataTable dataTable = new DALReports().GetDataTable(strSql);
			if (dataTable != null)
			{
				grdDtlRecords.DataSource = dataTable;
				grdDtlRecords.RetrieveStructure();
				grdDtlRecords.RootTable.Columns[0].Width = 60;
				grdDtlRecords.RootTable.Columns[1].Width = 250;
				grdDtlRecords.RootTable.Columns[2].Width = 160;
				grdDtlRecords.RootTable.Columns[2].Caption = "API Group";
				grdDtlRecords.RootTable.Columns[3].Visible = false;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void frmAPILicense_Load(object sender, EventArgs e)
	{
		FillGrid();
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
		MaximizeBox = false;
		MinimizeBox = false;
	}
}
