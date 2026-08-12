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
public class frmQtyChangeRefund : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("LabelQty")]
	private Label _LabelQty;

	[AccessedThroughProperty("ButtonQtyAdd")]
	private Button _ButtonQtyAdd;

	[AccessedThroughProperty("ButtonQtyM")]
	private Button _ButtonQtyM;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("btnOK")]
	private Button _btnOK;

	private int _Qty;

	internal virtual Label LabelQty
	{
		[DebuggerNonUserCode]
		get
		{
			return _LabelQty;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LabelQty = value;
		}
	}

	internal virtual Button ButtonQtyAdd
	{
		[DebuggerNonUserCode]
		get
		{
			return _ButtonQtyAdd;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ButtonQtyAdd_Click;
			if (_ButtonQtyAdd != null)
			{
				_ButtonQtyAdd.Click -= value2;
			}
			_ButtonQtyAdd = value;
			if (_ButtonQtyAdd != null)
			{
				_ButtonQtyAdd.Click += value2;
			}
		}
	}

	internal virtual Button ButtonQtyM
	{
		[DebuggerNonUserCode]
		get
		{
			return _ButtonQtyM;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ButtonQtyM_Click;
			if (_ButtonQtyM != null)
			{
				_ButtonQtyM.Click -= value2;
			}
			_ButtonQtyM = value;
			if (_ButtonQtyM != null)
			{
				_ButtonQtyM.Click += value2;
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

	internal virtual Button btnOK
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnOK;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnOK_Click;
			if (_btnOK != null)
			{
				_btnOK.Click -= value2;
			}
			_btnOK = value;
			if (_btnOK != null)
			{
				_btnOK.Click += value2;
			}
		}
	}

	public int Qty
	{
		get
		{
			return _Qty;
		}
		set
		{
			_Qty = value;
		}
	}

	public frmQtyChangeRefund()
	{
		base.Load += frmQtyChangeRefund_Load;
		base.KeyDown += frmQtyChangeRefund_KeyDown;
		__ENCAddToList(this);
		_Qty = 1;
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
		this.LabelQty = new System.Windows.Forms.Label();
		this.ButtonQtyAdd = new System.Windows.Forms.Button();
		this.ButtonQtyM = new System.Windows.Forms.Button();
		this.Label1 = new System.Windows.Forms.Label();
		this.btnOK = new System.Windows.Forms.Button();
		this.SuspendLayout();
		this.LabelQty.AutoSize = true;
		this.LabelQty.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.LabelQty.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.Label labelQty = this.LabelQty;
		System.Drawing.Point location = new System.Drawing.Point(118, 46);
		labelQty.Location = location;
		this.LabelQty.Name = "LabelQty";
		System.Windows.Forms.Label labelQty2 = this.LabelQty;
		System.Drawing.Size size = new System.Drawing.Size(19, 20);
		labelQty2.Size = size;
		this.LabelQty.TabIndex = 7;
		this.LabelQty.Text = "1";
		this.ButtonQtyAdd.BackColor = System.Drawing.Color.WhiteSmoke;
		this.ButtonQtyAdd.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.ButtonQtyAdd.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button buttonQtyAdd = this.ButtonQtyAdd;
		location = new System.Drawing.Point(156, 32);
		buttonQtyAdd.Location = location;
		this.ButtonQtyAdd.Name = "ButtonQtyAdd";
		System.Windows.Forms.Button buttonQtyAdd2 = this.ButtonQtyAdd;
		size = new System.Drawing.Size(52, 49);
		buttonQtyAdd2.Size = size;
		this.ButtonQtyAdd.TabIndex = 6;
		this.ButtonQtyAdd.Text = "+";
		this.ButtonQtyAdd.UseVisualStyleBackColor = false;
		this.ButtonQtyM.BackColor = System.Drawing.Color.WhiteSmoke;
		this.ButtonQtyM.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.ButtonQtyM.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button buttonQtyM = this.ButtonQtyM;
		location = new System.Drawing.Point(50, 32);
		buttonQtyM.Location = location;
		this.ButtonQtyM.Name = "ButtonQtyM";
		System.Windows.Forms.Button buttonQtyM2 = this.ButtonQtyM;
		size = new System.Drawing.Size(52, 49);
		buttonQtyM2.Size = size;
		this.ButtonQtyM.TabIndex = 5;
		this.ButtonQtyM.Text = "-";
		this.ButtonQtyM.UseVisualStyleBackColor = false;
		this.Label1.AutoSize = true;
		this.Label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label1.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.Label label = this.Label1;
		location = new System.Drawing.Point(93, 9);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		size = new System.Drawing.Size(76, 20);
		label2.Size = size;
		this.Label1.TabIndex = 4;
		this.Label1.Text = "Quantity";
		this.btnOK.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.btnOK.Font = new System.Drawing.Font("Century Gothic", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.btnOK.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.Button button = this.btnOK;
		location = new System.Drawing.Point(50, 98);
		button.Location = location;
		this.btnOK.Name = "btnOK";
		System.Windows.Forms.Button button2 = this.btnOK;
		size = new System.Drawing.Size(158, 50);
		button2.Size = size;
		this.btnOK.TabIndex = 21;
		this.btnOK.Text = "OK";
		this.btnOK.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(259, 165);
		this.ClientSize = size;
		this.Controls.Add(this.btnOK);
		this.Controls.Add(this.LabelQty);
		this.Controls.Add(this.ButtonQtyAdd);
		this.Controls.Add(this.ButtonQtyM);
		this.Controls.Add(this.Label1);
		this.KeyPreview = true;
		size = new System.Drawing.Size(275, 204);
		this.MaximumSize = size;
		size = new System.Drawing.Size(275, 204);
		this.MinimumSize = size;
		this.Name = "frmQtyChangeRefund";
		this.Text = "Qty Change";
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void frmQtyChangeRefund_Load(object sender, EventArgs e)
	{
		try
		{
			Icon = Icon.FromHandle(((Bitmap)ModUtlVariables.gobjMyImageListForOperationBar.Images["Candela2"]).GetHicon());
			btnOK.BackColor = Color.FromArgb(26, 188, 156);
			LabelQty.Text = Conversions.ToString(Qty);
			BackColor = Color.FromArgb(47, 51, 57);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void ButtonQtyM_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				if (Math.Abs(Convert.ToInt64(LabelQty.Text)) != 1)
				{
					if (Convert.ToInt64(LabelQty.Text) < 0)
					{
						LabelQty.Text = Conversions.ToString(Convert.ToInt64(LabelQty.Text) + 1);
					}
					else
					{
						LabelQty.Text = Conversions.ToString(Convert.ToInt64(LabelQty.Text) - 1);
					}
				}
				Qty = (int)Convert.ToInt64(LabelQty.Text);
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

	private void ButtonQtyAdd_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				if (Convert.ToInt64(LabelQty.Text) < 0)
				{
					LabelQty.Text = Conversions.ToString((Math.Abs(Convert.ToInt64(LabelQty.Text)) + 1) * -1);
				}
				else
				{
					LabelQty.Text = Conversions.ToString(Convert.ToInt64(LabelQty.Text) + 1);
				}
				Qty = (int)Convert.ToInt64(LabelQty.Text);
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

	private void btnOK_Click(object sender, EventArgs e)
	{
		try
		{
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

	private void frmQtyChangeRefund_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.Control & (e.KeyCode == Keys.X))
			{
				Close();
			}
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
}
