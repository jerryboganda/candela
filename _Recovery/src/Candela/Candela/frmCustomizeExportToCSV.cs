using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmCustomizeExportToCSV : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("optAll")]
	private RadioButton _optAll;

	[AccessedThroughProperty("optSelected")]
	private RadioButton _optSelected;

	[AccessedThroughProperty("btnOk")]
	private Button _btnOk;

	[AccessedThroughProperty("lstColumns")]
	private CheckedListBox _lstColumns;

	[AccessedThroughProperty("chk")]
	private CheckBox _chk;

	private GridEX CSVGrid;

	public string SelectedColumns;

	public bool IsExport;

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

	internal virtual RadioButton optAll
	{
		[DebuggerNonUserCode]
		get
		{
			return _optAll;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optAll_CheckedChanged;
			if (_optAll != null)
			{
				_optAll.CheckedChanged -= value2;
			}
			_optAll = value;
			if (_optAll != null)
			{
				_optAll.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optSelected
	{
		[DebuggerNonUserCode]
		get
		{
			return _optSelected;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optSelected_CheckedChanged;
			if (_optSelected != null)
			{
				_optSelected.CheckedChanged -= value2;
			}
			_optSelected = value;
			if (_optSelected != null)
			{
				_optSelected.CheckedChanged += value2;
			}
		}
	}

	internal virtual Button btnOk
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnOk;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnOk_Click;
			if (_btnOk != null)
			{
				_btnOk.Click -= value2;
			}
			_btnOk = value;
			if (_btnOk != null)
			{
				_btnOk.Click += value2;
			}
		}
	}

	internal virtual CheckedListBox lstColumns
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstColumns;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstColumns = value;
		}
	}

	internal virtual CheckBox chk
	{
		[DebuggerNonUserCode]
		get
		{
			return _chk;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chk_CheckedChanged;
			if (_chk != null)
			{
				_chk.CheckedChanged -= value2;
			}
			_chk = value;
			if (_chk != null)
			{
				_chk.CheckedChanged += value2;
			}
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
		if ((disposing && components != null) ? true : false)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	[System.Diagnostics.DebuggerStepThrough]
	private void InitializeComponent()
	{
		this.Panel1 = new System.Windows.Forms.Panel();
		this.chk = new System.Windows.Forms.CheckBox();
		this.lstColumns = new System.Windows.Forms.CheckedListBox();
		this.optAll = new System.Windows.Forms.RadioButton();
		this.optSelected = new System.Windows.Forms.RadioButton();
		this.btnOk = new System.Windows.Forms.Button();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.Panel1.AutoScroll = true;
		this.Panel1.Controls.Add(this.chk);
		this.Panel1.Controls.Add(this.lstColumns);
		System.Windows.Forms.Panel panel = this.Panel1;
		System.Drawing.Point location = new System.Drawing.Point(186, 12);
		panel.Location = location;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel2 = this.Panel1;
		System.Drawing.Size size = new System.Drawing.Size(199, 305);
		panel2.Size = size;
		this.Panel1.TabIndex = 0;
		this.chk.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chk;
		location = new System.Drawing.Point(13, 4);
		checkBox.Location = location;
		this.chk.Name = "chk";
		System.Windows.Forms.CheckBox checkBox2 = this.chk;
		size = new System.Drawing.Size(107, 17);
		checkBox2.Size = size;
		this.chk.TabIndex = 6;
		this.chk.Text = "Check/UnCheck";
		this.chk.UseVisualStyleBackColor = true;
		this.lstColumns.CheckOnClick = true;
		this.lstColumns.FormattingEnabled = true;
		System.Windows.Forms.CheckedListBox checkedListBox = this.lstColumns;
		location = new System.Drawing.Point(11, 25);
		checkedListBox.Location = location;
		this.lstColumns.Name = "lstColumns";
		System.Windows.Forms.CheckedListBox checkedListBox2 = this.lstColumns;
		size = new System.Drawing.Size(174, 274);
		checkedListBox2.Size = size;
		this.lstColumns.TabIndex = 5;
		this.optAll.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton = this.optAll;
		location = new System.Drawing.Point(31, 16);
		radioButton.Location = location;
		this.optAll.Name = "optAll";
		System.Windows.Forms.RadioButton radioButton2 = this.optAll;
		size = new System.Drawing.Size(95, 17);
		radioButton2.Size = size;
		this.optAll.TabIndex = 1;
		this.optAll.TabStop = true;
		this.optAll.Text = "Export All Data";
		this.optAll.UseVisualStyleBackColor = true;
		this.optSelected.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton3 = this.optSelected;
		location = new System.Drawing.Point(31, 38);
		radioButton3.Location = location;
		this.optSelected.Name = "optSelected";
		System.Windows.Forms.RadioButton radioButton4 = this.optSelected;
		size = new System.Drawing.Size(143, 17);
		radioButton4.Size = size;
		this.optSelected.TabIndex = 2;
		this.optSelected.TabStop = true;
		this.optSelected.Text = "Export Selected Columns";
		this.optSelected.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button = this.btnOk;
		location = new System.Drawing.Point(62, 74);
		button.Location = location;
		this.btnOk.Name = "btnOk";
		System.Windows.Forms.Button button2 = this.btnOk;
		size = new System.Drawing.Size(64, 26);
		button2.Size = size;
		this.btnOk.TabIndex = 3;
		this.btnOk.Text = "Ok";
		this.btnOk.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(528, 374);
		this.ClientSize = size;
		this.Controls.Add(this.btnOk);
		this.Controls.Add(this.optSelected);
		this.Controls.Add(this.optAll);
		this.Controls.Add(this.Panel1);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmCustomizeExportToCSV";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Customize Export To CSV";
		this.Panel1.ResumeLayout(false);
		this.Panel1.PerformLayout();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	public frmCustomizeExportToCSV()
	{
		base.KeyUp += frmCustomizeExportToCSV_KeyUp;
		base.Load += frmCustomizeExportToCSV_Load;
		__ENCAddToList(this);
		SelectedColumns = "";
		IsExport = false;
		InitializeComponent();
	}

	public frmCustomizeExportToCSV(GridEX _MyGrid)
		: this()
	{
		if (_MyGrid.RowCount <= 0)
		{
			Interaction.MsgBox("No data to export", MsgBoxStyle.Critical);
		}
		else
		{
			CSVGrid = _MyGrid;
		}
	}

	private void frmCustomizeExportToCSV_KeyUp(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void frmCustomizeExportToCSV_Load(object sender, EventArgs e)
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
		try
		{
			if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("WL").ToLower(), "1", TextCompare: false) == 0)
			{
				ShowIcon = false;
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ProjectData.ClearProjectError();
		}
		Height = 152;
		Width = 180;
		optAll.Checked = true;
		GenerateColumns();
		chk.Checked = true;
		Checked_UnChecked_All(chk.Checked);
		IsExport = false;
	}

	private void optAll_CheckedChanged(object sender, EventArgs e)
	{
		Height = 152;
		Width = 180;
		chk.Checked = true;
	}

	private void optSelected_CheckedChanged(object sender, EventArgs e)
	{
		Height = 361;
		Width = 396;
		chk.Checked = false;
	}

	private GridEX Grid_ColumnSetting()
	{
		GridEX result = default(GridEX);
		return result;
	}

	private void btnOk_Click(object sender, EventArgs e)
	{
		foreach (object checkedItem in lstColumns.CheckedItems)
		{
			object objectValue = RuntimeHelpers.GetObjectValue(checkedItem);
			SelectedColumns = SelectedColumns + "," + objectValue.ToString();
		}
		SelectedColumns = Strings.Mid(SelectedColumns, 2, Strings.Len(SelectedColumns));
		IsExport = true;
		Close();
	}

	private void GenerateColumns()
	{
		checked
		{
			int num = CSVGrid.RootTable.Columns.Count - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 <= num4)
				{
					CheckedListBox checkedListBox = lstColumns;
					if (CSVGrid.RootTable.Columns[num2].Visible)
					{
						checkedListBox.Items.Add(CSVGrid.RootTable.Columns[num2].Caption);
					}
					checkedListBox = null;
					num2++;
					continue;
				}
				break;
			}
		}
	}

	private void Checked_UnChecked_All(bool chk)
	{
		checked
		{
			int num = lstColumns.Items.Count - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 <= num4)
				{
					lstColumns.SetItemChecked(num2, chk);
					num2++;
					continue;
				}
				break;
			}
		}
	}

	private void chk_CheckedChanged(object sender, EventArgs e)
	{
		Checked_UnChecked_All(chk.Checked);
	}
}
