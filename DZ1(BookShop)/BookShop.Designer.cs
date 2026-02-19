using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.Xml.Linq;
namespace DZ1_BookShop_
{
    partial class BookShop
    {
        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.удалитьКнигуToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.редактироватьКнигуToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.contextMenuStrip2 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.удалитьКнигуToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.редактироватьToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.contextMenuStrip3 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.MenuItemRemoveBook = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuItemEditBook = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.contextMenuStrip1.SuspendLayout();
            this.contextMenuStrip2.SuspendLayout();
            this.contextMenuStrip3.SuspendLayout();
            this.SuspendLayout();
            //dataGridView1
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(12, 47);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.Size = new System.Drawing.Size(566, 448);
            this.dataGridView1.TabIndex = 0;
            //contextMenuStrip1
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.удалитьКнигуToolStripMenuItem,
            this.редактироватьКнигуToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(223, 52);
            //удалитьКнигуToolStripMenuItem
            this.удалитьКнигуToolStripMenuItem.Name = "удалитьКнигуToolStripMenuItem";
            this.удалитьКнигуToolStripMenuItem.Size = new System.Drawing.Size(222, 24);
            this.удалитьКнигуToolStripMenuItem.Text = "Удалить книгу";
            //редактироватьКнигуToolStripMenuItem
            this.редактироватьКнигуToolStripMenuItem.Name = "редактироватьКнигуToolStripMenuItem";
            this.редактироватьКнигуToolStripMenuItem.Size = new System.Drawing.Size(222, 24);
            this.редактироватьКнигуToolStripMenuItem.Text = "Редактировать книгу";
            //contextMenuStrip2
            this.contextMenuStrip2.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip2.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.удалитьКнигуToolStripMenuItem1,
            this.редактироватьToolStripMenuItem});
            this.contextMenuStrip2.Name = "contextMenuStrip2";
            this.contextMenuStrip2.Size = new System.Drawing.Size(181, 52);
            //удалитьКнигуToolStripMenuItem1
            this.удалитьКнигуToolStripMenuItem1.Name = "удалитьКнигуToolStripMenuItem1";
            this.удалитьКнигуToolStripMenuItem1.Size = new System.Drawing.Size(180, 24);
            this.удалитьКнигуToolStripMenuItem1.Text = "Удалить книгу";
            //редактироватьToolStripMenuItem
            this.редактироватьToolStripMenuItem.Name = "редактироватьToolStripMenuItem";
            this.редактироватьToolStripMenuItem.Size = new System.Drawing.Size(180, 24);
            this.редактироватьToolStripMenuItem.Text = "Редактировать";
            //contextMenuStrip3
            this.contextMenuStrip3.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip3.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.MenuItemRemoveBook,
            this.MenuItemEditBook});
            this.contextMenuStrip3.Name = "contextMenuStrip3";
            this.contextMenuStrip3.Size = new System.Drawing.Size(223, 52);
            //MenuItemRemoveBook
            this.MenuItemRemoveBook.Name = "MenuItemRemoveBook";
            this.MenuItemRemoveBook.Size = new System.Drawing.Size(222, 24);
            this.MenuItemRemoveBook.Text = "Удалить книгу";
            //MenuItemEditBook
            this.MenuItemEditBook.Name = "MenuItemEditBook";
            this.MenuItemEditBook.Size = new System.Drawing.Size(222, 24);
            this.MenuItemEditBook.Text = "Редактировать книгу";
            //BookShop
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.HighlightText;
            this.ClientSize = new System.Drawing.Size(1089, 504);
            this.Controls.Add(this.dataGridView1);
            this.Name = "BookShop";
            this.Text = "BookShop";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.contextMenuStrip1.ResumeLayout(false);
            this.contextMenuStrip2.ResumeLayout(false);
            this.contextMenuStrip3.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private DataGridView dataGridView1;
        private ContextMenuStrip contextMenuStrip1;
        private System.ComponentModel.IContainer components;
        private ToolStripMenuItem удалитьКнигуToolStripMenuItem;
        private ToolStripMenuItem редактироватьКнигуToolStripMenuItem;
        private ContextMenuStrip contextMenuStrip2;
        private ToolStripMenuItem удалитьКнигуToolStripMenuItem1;
        private ToolStripMenuItem редактироватьToolStripMenuItem;
        private ContextMenuStrip contextMenuStrip3;
        private ToolStripMenuItem MenuItemRemoveBook;
        private ToolStripMenuItem MenuItemEditBook;
    }


}


