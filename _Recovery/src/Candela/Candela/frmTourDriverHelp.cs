using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic.CompilerServices;

namespace Candela;

[DesignerGenerated]
public class frmTourDriverHelp : Form
{
	public enum EnumGridTrourDriver
	{
		CompanyID,
		CompanyName,
		ID,
		Code,
		Name,
		IDNumber,
		License,
		Contact,
		Commissionid,
		Commission,
		IsFreelance,
		FreelanceCommissionid,
		FreelanceCommission,
		EnteredUser,
		EnterDate,
		EditedUser,
		EditedDate,
		Address
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("grdHelp")]
	private GridEX _grdHelp;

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
			RowActionEventHandler value2 = grdHelp_RowDoubleClick;
			if (_grdHelp != null)
			{
				_grdHelp.RowDoubleClick -= value2;
			}
			_grdHelp = value;
			if (_grdHelp != null)
			{
				_grdHelp.RowDoubleClick += value2;
			}
		}
	}

	[DebuggerNonUserCode]
	public frmTourDriverHelp()
	{
		base.Load += frmTourCompanHelp_Load;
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
		this.grdHelp = new Janus.Windows.GridEX.GridEX();
		((System.ComponentModel.ISupportInitialize)this.grdHelp).BeginInit();
		this.SuspendLayout();
		this.grdHelp.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdHelp.AlternatingColors = true;
		this.grdHelp.AutoEdit = true;
		this.grdHelp.ColumnAutoResize = true;
		this.grdHelp.DefaultFilterRowComparison = Janus.Windows.GridEX.FilterConditionOperator.Contains;
		this.grdHelp.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdHelp.EnterKeyBehavior = Janus.Windows.GridEX.EnterKeyBehavior.None;
		this.grdHelp.FilterMode = Janus.Windows.GridEX.FilterMode.Automatic;
		this.grdHelp.FilterRowButtonStyle = Janus.Windows.GridEX.FilterRowButtonStyle.ConditionOperatorDropDown;
		this.grdHelp.FilterRowUpdateMode = Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
		this.grdHelp.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdHelp.GroupByBoxVisible = false;
		this.grdHelp.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdHelp;
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
		gridEX.Location = location;
		this.grdHelp.Name = "grdHelp";
		this.grdHelp.RecordNavigator = true;
		this.grdHelp.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.Default;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdHelp;
		System.Drawing.Size size = new System.Drawing.Size(903, 528);
		gridEX2.Size = size;
		this.grdHelp.TabIndex = 3;
		this.grdHelp.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdHelp.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2003;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(903, 528);
		this.ClientSize = size;
		this.Controls.Add(this.grdHelp);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmTourDriverHelp";
		this.ShowInTaskbar = false;
		this.Text = "Tour Bus Driver Search";
		((System.ComponentModel.ISupportInitialize)this.grdHelp).EndInit();
		this.ResumeLayout(false);
	}

	private void frmTourCompanHelp_Load(object sender, EventArgs e)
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
		grdHelp.DataSource = new TourBusDriverDAL().GetAll();
		grdHelp.RetrieveStructure();
		grdHelp.RootTable.Columns[0].FormatString = "";
		grdHelp.RootTable.Columns[9].FormatString = "";
		grdHelp.RootTable.Columns[0].Visible = false;
		grdHelp.RootTable.Columns[2].FormatString = "";
		grdHelp.RootTable.Columns[2].Visible = false;
		grdHelp.RootTable.Columns[8].FormatString = "";
		grdHelp.RootTable.Columns[8].Visible = false;
		grdHelp.RootTable.Columns[11].FormatString = "";
		grdHelp.RootTable.Columns[11].Visible = false;
		grdHelp.RootTable.Columns[14].Visible = false;
		grdHelp.RootTable.Columns[13].Visible = false;
		grdHelp.RootTable.Columns[16].Visible = false;
		grdHelp.RootTable.Columns[15].Visible = false;
		grdHelp.RootTable.Columns[17].Visible = false;
		grdHelp.RootTable.PreviewRow = true;
		grdHelp.RootTable.PreviewRowMember = "Address";
		grdHelp.AutoSizeColumns();
		grdHelp.TotalRowFormatStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
		grdHelp.RootTable.Columns[13].FormatString = "";
		grdHelp.RootTable.Columns[15].FormatString = "";
		ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdHelp", grdHelp);
	}

	private void grdHelp_RowDoubleClick(object sender, RowActionEventArgs e)
	{
		try
		{
			Tag = RuntimeHelpers.GetObjectValue(grdHelp.GetRow().DataRow);
			DialogResult = DialogResult.OK;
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
}
