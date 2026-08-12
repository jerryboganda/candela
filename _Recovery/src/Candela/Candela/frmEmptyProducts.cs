using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;

namespace Candela;

[DesignerGenerated]
public class frmEmptyProducts : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("GridEX1")]
	private GridEX _GridEX1;

	[AccessedThroughProperty("Button1")]
	private Button _Button1;

	private string con_str;

	internal virtual GridEX GridEX1
	{
		[DebuggerNonUserCode]
		get
		{
			return _GridEX1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GridEX1 = value;
		}
	}

	internal virtual Button Button1
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button1_Click;
			if (_Button1 != null)
			{
				_Button1.Click -= value2;
			}
			_Button1 = value;
			if (_Button1 != null)
			{
				_Button1.Click += value2;
			}
		}
	}

	public frmEmptyProducts()
	{
		base.Load += frmProducts_Load;
		__ENCAddToList(this);
		con_str = ConfigurationManager.ConnectionStrings["CON_STR"].ConnectionString;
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
		Janus.Windows.GridEX.GridEXLayout gridEXLayout = new Janus.Windows.GridEX.GridEXLayout();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmEmptyProducts));
		this.GridEX1 = new Janus.Windows.GridEX.GridEX();
		this.Button1 = new System.Windows.Forms.Button();
		((System.ComponentModel.ISupportInitialize)this.GridEX1).BeginInit();
		this.SuspendLayout();
		gridEXLayout.LayoutString = resources.GetString("GridEX1_DesignTimeLayout.LayoutString");
		this.GridEX1.DesignTimeLayout = gridEXLayout;
		this.GridEX1.Dock = System.Windows.Forms.DockStyle.Fill;
		this.GridEX1.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.GridEX1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		Janus.Windows.GridEX.GridEX gridEX = this.GridEX1;
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
		gridEX.Location = location;
		this.GridEX1.Name = "GridEX1";
		this.GridEX1.RecordNavigator = true;
		Janus.Windows.GridEX.GridEX gridEX2 = this.GridEX1;
		System.Drawing.Size size = new System.Drawing.Size(709, 375);
		gridEX2.Size = size;
		this.GridEX1.TabIndex = 1;
		this.Button1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button = this.Button1;
		location = new System.Drawing.Point(614, 6);
		button.Location = location;
		this.Button1.Name = "Button1";
		System.Windows.Forms.Button button2 = this.Button1;
		size = new System.Drawing.Size(75, 23);
		button2.Size = size;
		this.Button1.TabIndex = 2;
		this.Button1.Text = "Delete";
		this.Button1.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(709, 375);
		this.ClientSize = size;
		this.Controls.Add(this.Button1);
		this.Controls.Add(this.GridEX1);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmEmptyProducts";
		this.ShowInTaskbar = false;
		this.Text = "Empty Products";
		((System.ComponentModel.ISupportInitialize)this.GridEX1).EndInit();
		this.ResumeLayout(false);
	}

	private void frmProducts_Load(object sender, EventArgs e)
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
		LoadProducts();
	}

	public void LoadProducts()
	{
		try
		{
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter();
			DataTable dataTable = new DataTable();
			string empty = string.Empty;
			empty = "select * from tblDefproducts where product_id not in(select product_id from tblproductitem)";
			sqlDataAdapter = new SqlDataAdapter(empty, SQLHelper.CON_STR);
			dataTable.Clear();
			sqlDataAdapter.Fill(dataTable);
			GridEX1.DataSource = dataTable;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox(ex2.Message, MsgBoxStyle.Critical);
			ProjectData.ClearProjectError();
		}
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		if (GridEX1.GetCheckedRows().Length <= 0)
		{
			Interaction.MsgBox("No record selected", MsgBoxStyle.Information);
		}
		else
		{
			if (Interaction.MsgBox("Are you sure you want to delete ?", MsgBoxStyle.YesNo | MsgBoxStyle.Question) != MsgBoxResult.Yes)
			{
				return;
			}
			SqlCommand sqlCommand = new SqlCommand();
			SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
			SqlTransaction sqlTransaction = default(SqlTransaction);
			try
			{
				sqlCommand.CommandType = CommandType.Text;
				sqlCommand.Connection = sqlConnection;
				if (sqlConnection.State != ConnectionState.Open)
				{
					sqlConnection.Open();
				}
				sqlTransaction = (sqlCommand.Transaction = sqlConnection.BeginTransaction());
				ActivityLog activityLog = new ActivityLog();
				GridEXRow[] rows = GridEX1.GetRows();
				foreach (GridEXRow gridEXRow in rows)
				{
					if (gridEXRow.IsChecked)
					{
						sqlCommand.CommandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("delete from tblDefproducts where product_id = ", gridEXRow.Cells[1].Value));
						sqlCommand.ExecuteNonQuery();
						activityLog.TableName = "tblDefproducts";
						activityLog.SQLType = "Delete";
						activityLog.ShopID = 0;
						activityLog.SQL = sqlCommand.CommandText;
						UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
					}
				}
				sqlTransaction.Commit();
				LoadProducts();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				sqlTransaction.Rollback();
				Interaction.MsgBox(ex2.Message, MsgBoxStyle.Critical);
				ProjectData.ClearProjectError();
			}
		}
	}
}
