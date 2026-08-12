using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class FrmWaiterSelection : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("lstWaiters")]
	private ListBox _lstWaiters;

	[AccessedThroughProperty("btnOKWaiter")]
	private Button _btnOKWaiter;

	private bool selectedFirsttime;

	internal virtual ListBox lstWaiters
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstWaiters;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = lstWaiters_SelectedIndexChanged;
			EventHandler value3 = btnOKWaiter_Click;
			if (_lstWaiters != null)
			{
				_lstWaiters.SelectedIndexChanged -= value2;
				_lstWaiters.DoubleClick -= value3;
			}
			_lstWaiters = value;
			if (_lstWaiters != null)
			{
				_lstWaiters.SelectedIndexChanged += value2;
				_lstWaiters.DoubleClick += value3;
			}
		}
	}

	internal virtual Button btnOKWaiter
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnOKWaiter;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnOKWaiter_Click;
			if (_btnOKWaiter != null)
			{
				_btnOKWaiter.Click -= value2;
			}
			_btnOKWaiter = value;
			if (_btnOKWaiter != null)
			{
				_btnOKWaiter.Click += value2;
			}
		}
	}

	public FrmWaiterSelection()
	{
		base.KeyDown += FrmWaiterSelection_KeyDown;
		base.Load += FrmWaiterSelection_Load;
		__ENCAddToList(this);
		selectedFirsttime = true;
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
		this.lstWaiters = new System.Windows.Forms.ListBox();
		this.btnOKWaiter = new System.Windows.Forms.Button();
		this.SuspendLayout();
		this.lstWaiters.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lstWaiters.FormattingEnabled = true;
		this.lstWaiters.ItemHeight = 18;
		System.Windows.Forms.ListBox listBox = this.lstWaiters;
		System.Drawing.Point location = new System.Drawing.Point(12, 37);
		listBox.Location = location;
		this.lstWaiters.Name = "lstWaiters";
		System.Windows.Forms.ListBox listBox2 = this.lstWaiters;
		System.Drawing.Size size = new System.Drawing.Size(274, 310);
		listBox2.Size = size;
		this.lstWaiters.TabIndex = 1;
		this.btnOKWaiter.BackColor = System.Drawing.SystemColors.HotTrack;
		this.btnOKWaiter.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.Button button = this.btnOKWaiter;
		location = new System.Drawing.Point(189, 365);
		button.Location = location;
		this.btnOKWaiter.Name = "btnOKWaiter";
		System.Windows.Forms.Button button2 = this.btnOKWaiter;
		size = new System.Drawing.Size(97, 41);
		button2.Size = size;
		this.btnOKWaiter.TabIndex = 2;
		this.btnOKWaiter.Text = "OK";
		this.btnOKWaiter.UseVisualStyleBackColor = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(299, 417);
		this.ClientSize = size;
		this.Controls.Add(this.btnOKWaiter);
		this.Controls.Add(this.lstWaiters);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.Name = "FrmWaiterSelection";
		this.ShowInTaskbar = false;
		this.Text = "Waiter";
		this.ResumeLayout(false);
	}

	private void FrmWaiterSelection_Load(object sender, EventArgs e)
	{
		try
		{
			lstWaiters.Font = new Font("Century Gothic", 16f, FontStyle.Bold, GraphicsUnit.Point);
			btnOKWaiter.BackColor = ColorTranslator.FromHtml("#497EFC");
			btnOKWaiter.Font = new Font(btnOKWaiter.Font.FontFamily, 8f, FontStyle.Bold);
			selectedFirsttime = true;
			ControlBox = false;
			DataTable dataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetShopEmployeeList.ToString()], " [Shop ID] =" + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + " AND [Is Sales Person]=1").ToTable();
			DataRow dataRow = dataTable.NewRow();
			dataRow["Shop Employee ID"] = 0;
			dataRow["Shop Employee Name"] = "None";
			dataRow["Shop ID"] = 0;
			dataRow["Shop Employee Code"] = "None";
			dataRow["Type"] = "";
			dataRow["Salary"] = 0;
			dataRow["Start Date"] = DateTime.Now;
			dataRow["End Date"] = DateTime.Now;
			dataRow["Is Sales Person"] = "";
			dataRow["Sort Order"] = 0;
			dataRow["Read Only"] = "";
			dataTable.Rows.InsertAt(dataRow, 0);
			lstWaiters.DataSource = dataTable;
			lstWaiters.DisplayMember = "Shop Employee Name";
			lstWaiters.ValueMember = "Shop Employee ID";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void lstWaiters_SelectedIndexChanged(object sender, EventArgs e)
	{
	}

	private void btnOKWaiter_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void FrmWaiterSelection_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}
}
