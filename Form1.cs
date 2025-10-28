using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

//命名空間，避免類別名稱衝突，本專案名稱為WindowsFormsApp2
namespace WindowsFormsApp2
{
    //public代表說明這個類別可以被其他類別存取
    //partial表示這個類別可能分割多個檔案來撰寫
    //:代表繼承，Form1是一個表單子類別，繼承自Form類別，Form1是一個視窗
    public partial class Form1 : Form
    {
        //變數
        private int firstnum = 0;
        private string operation = "";

        public Form1()
        {
            //初始化元件，這個方法是由Visual Studio自動產生的，用來設定畫面上的所有控制項
            InitializeComponent();
        }

        //這個函示表示事件處理方法，當按鈕被點擊時會執行這個方法
        //sender
        private void button1_Click(object sender, EventArgs e)
        {

        }
        private void button15_Click(object sender, EventArgs e)
        {

        }
    }
}
