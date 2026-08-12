using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Candela;

[DesignerGenerated]
public class GridExportSettings : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("GridProperty")]
	private PropertyGrid _GridProperty;

	[AccessedThroughProperty("btnSubmit")]
	private Button _btnSubmit;

	[AccessedThroughProperty("btnCancel")]
	private Button _btnCancel;

	internal virtual PropertyGrid GridProperty
	{
		[DebuggerNonUserCode]
		get
		{
			return _GridProperty;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GridProperty = value;
		}
	}

	internal virtual Button btnSubmit
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSubmit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSubmit_Click;
			if (_btnSubmit != null)
			{
				_btnSubmit.Click -= value2;
			}
			_btnSubmit = value;
			if (_btnSubmit != null)
			{
				_btnSubmit.Click += value2;
			}
		}
	}

	internal virtual Button btnCancel
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCancel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCancel_Click;
			if (_btnCancel != null)
			{
				_btnCancel.Click -= value2;
			}
			_btnCancel = value;
			if (_btnCancel != null)
			{
				_btnCancel.Click += value2;
			}
		}
	}

	[DebuggerNonUserCode]
	public GridExportSettings()
	{
		base.Load += GridExportSettings_Load;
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
		this.GridProperty = new System.Windows.Forms.PropertyGrid();
		this.btnSubmit = new System.Windows.Forms.Button();
		this.btnCancel = new System.Windows.Forms.Button();
		this.SuspendLayout();
		System.Windows.Forms.PropertyGrid gridProperty = this.GridProperty;
		System.Drawing.Point location = new System.Drawing.Point(12, 12);
		gridProperty.Location = location;
		this.GridProperty.Name = "GridProperty";
		System.Windows.Forms.PropertyGrid gridProperty2 = this.GridProperty;
		System.Drawing.Size size = new System.Drawing.Size(268, 242);
		gridProperty2.Size = size;
		this.GridProperty.TabIndex = 0;
		System.Windows.Forms.Button button = this.btnSubmit;
		location = new System.Drawing.Point(124, 269);
		button.Location = location;
		this.btnSubmit.Name = "btnSubmit";
		System.Windows.Forms.Button button2 = this.btnSubmit;
		size = new System.Drawing.Size(75, 23);
		button2.Size = size;
		this.btnSubmit.TabIndex = 1;
		this.btnSubmit.Text = "Submit";
		this.btnSubmit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnCancel;
		location = new System.Drawing.Point(205, 269);
		button3.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button4 = this.btnCancel;
		size = new System.Drawing.Size(75, 23);
		button4.Size = size;
		this.btnCancel.TabIndex = 2;
		this.btnCancel.Text = "Cancel";
		this.btnCancel.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(292, 304);
		this.ClientSize = size;
		this.Controls.Add(this.btnCancel);
		this.Controls.Add(this.btnSubmit);
		this.Controls.Add(this.GridProperty);
		this.Name = "GridExportSettings";
		this.Text = "Grid Export Settings";
		this.ResumeLayout(false);
	}

	private void btnSubmit_Click(object sender, EventArgs e)
	{
		DialogResult = DialogResult.OK;
	}

	private void GridExportSettings_Load(object sender, EventArgs e)
	{
		try
		{
			Icon = Icon.FromHandle(((Bitmap)ModUtlVariables.gobjMyImageListForOperationBar.Images["Candela2"]).GetHicon());
			MaximizeBox = false;
			MinimizeBox = false;
			CancelButton = btnCancel;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		DialogResult = DialogResult.Cancel;
	}
}
