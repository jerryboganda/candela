using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace ConfigMessagingUtility;

[DesignerGenerated]
public class frmShopPOS : Form
{
	private IContainer components;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnSelect")]
	private Button _btnSelect;

	public string POSCode;

	internal virtual Button btnSelect
	{
		[CompilerGenerated]
		get
		{
			return _btnSelect;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnSelect_Click;
			Button button = _btnSelect;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnSelect = value;
			button = _btnSelect;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	[field: AccessedThroughProperty("GroupBox1")]
	internal virtual GroupBox GroupBox1
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("grdAllRecords")]
	internal virtual DataGridView grdAllRecords
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label1")]
	internal virtual Label Label1
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	public frmShopPOS()
	{
		POSCode = string.Empty;
		InitializeComponent();
	}

	[DebuggerNonUserCode]
	protected override void Dispose(bool disposing)
	{
		try
		{
			if (disposing && components != null)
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ConfigMessagingUtility.frmShopPOS));
		this.btnSelect = new System.Windows.Forms.Button();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.grdAllRecords = new System.Windows.Forms.DataGridView();
		this.Label1 = new System.Windows.Forms.Label();
		this.GroupBox1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		base.SuspendLayout();
		this.btnSelect.Location = new System.Drawing.Point(307, 199);
		this.btnSelect.Name = "btnSelect";
		this.btnSelect.Size = new System.Drawing.Size(60, 23);
		this.btnSelect.TabIndex = 1;
		this.btnSelect.Text = "Select";
		this.btnSelect.UseVisualStyleBackColor = true;
		this.GroupBox1.Controls.Add(this.Label1);
		this.GroupBox1.Controls.Add(this.grdAllRecords);
		this.GroupBox1.Controls.Add(this.btnSelect);
		this.GroupBox1.Location = new System.Drawing.Point(6, -1);
		this.GroupBox1.Name = "GroupBox1";
		this.GroupBox1.Size = new System.Drawing.Size(373, 229);
		this.GroupBox1.TabIndex = 3;
		this.GroupBox1.TabStop = false;
		this.grdAllRecords.AllowUserToAddRows = false;
		this.grdAllRecords.AllowUserToDeleteRows = false;
		this.grdAllRecords.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this.grdAllRecords.Location = new System.Drawing.Point(6, 41);
		this.grdAllRecords.MultiSelect = false;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.Size = new System.Drawing.Size(361, 152);
		this.grdAllRecords.TabIndex = 3;
		this.Label1.AutoSize = true;
		this.Label1.Location = new System.Drawing.Point(4, 18);
		this.Label1.Name = "Label1";
		this.Label1.Size = new System.Drawing.Size(339, 13);
		this.Label1.TabIndex = 4;
		this.Label1.Text = "Select one POS Code to reconfigure your shop against that POS Code";
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(386, 232);
		base.ControlBox = false;
		base.Controls.Add(this.GroupBox1);
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.Name = "frmShopPOS";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Shop POS";
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		base.ResumeLayout(false);
	}

	private void ApplyGridSettings()
	{
		try
		{
			grdAllRecords.Columns["POS Code"].ReadOnly = true;
			grdAllRecords.Columns["Last Transaction Date"].ReadOnly = true;
			grdAllRecords.Columns["POS Code"].ValueType = typeof(string);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void btnSelect_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				int num = 0;
				int num2 = grdAllRecords.Rows.Count - 1;
				int num3 = num2;
				for (int i = 0; i <= num3; i++)
				{
					if (Conversions.ToBoolean(grdAllRecords.Rows[i].Cells["chk"].Value))
					{
						num++;
					}
				}
				if (num <= 0)
				{
					MessageBox.Show("Select atleast one Record");
					POSCode = string.Empty;
				}
				else if (num > 1)
				{
					MessageBox.Show("Select only one Record");
					POSCode = string.Empty;
				}
				else if (num == 1)
				{
					int num4 = num2;
					for (int j = 0; j <= num4; j++)
					{
						if (Conversions.ToBoolean(grdAllRecords.Rows[j].Cells["chk"].Value))
						{
							POSCode = grdAllRecords.Rows[j].Cells["pos code"].Value.ToString();
						}
					}
				}
				ApplyGridSettings();
				Close();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
	}
}
