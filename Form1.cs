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
        private double firstnum = 0;
        private string operation = "";
        private double secNum;
        private double result;
        double theValue;

        public Form1()
        {
            //初始化元件，這個方法是由Visual Studio自動產生的，用來設定畫面上的所有控制項
            InitializeComponent();

            //number
            button1.Click += NumberButton_Click;
            button2.Click += NumberButton_Click;
            button3.Click += NumberButton_Click;
            button4.Click += NumberButton_Click;
            button5.Click += NumberButton_Click;
            button6.Click += NumberButton_Click;
            button7.Click += NumberButton_Click;
            button8.Click += NumberButton_Click;
            button9.Click += NumberButton_Click;
            button10.Click += NumberButton_Click;
            
            //operator
            button11.Click += OperatorButton_Click; // +
            button12.Click += OperatorButton_Click; // -
            button13.Click += OperatorButton_Click; // *
            button14.Click += OperatorButton_Click; // /

            //clear
            button16.Click += Clear_Click;
            
            
        }
        //函示表示事件處理方法，當按鈕被點擊時會執行這個方法
        //sender 通過這個參數可以取得觸發事件的物件


        //數字鍵事件
        private void NumberButton_Click(object sender, EventArgs e)
        {
            var btn = sender as Button;
            if (btn == null) return;

            if(textBox1.Text == "0")
            {
                textBox1.Text = btn.Text;
            }
            else
                textBox1.Text += btn.Text;
        }

        //運算符號事件
        private void OperatorButton_Click(object sender, EventArgs e)
        {
            var btn = sender as Button;
            if (btn == null) return;

            //因為輸入的數字是字串，需要轉換成數字，parsed就是轉換後的數字
            double parsed;
            //TryParse會將字串轉換成數字，如果轉換成功就會跳過if區塊，失敗才進入，使parsed =0必免計算機出現錯誤
            if (!double.TryParse(textBox1.Text, out parsed))
                parsed = 0;
            
            firstnum = parsed;
            operation = btn.Text; //btn 是sender取得的按鈕物件，可以取得運算元
            textBox1.Text = ""; //點擊運算元後清空文字框，可以輸入下一個要運算的數字

        }
        
        //等於事件
        private void button15_Click(object sender, EventArgs e)
        {
            //當第二個數字沒輸入的狀況，會輸出第一個數字，運算元會清空
            if (!double.TryParse(textBox1.Text, out secNum))
            {
                textBox1.Text = firstnum.ToString();
                operation = "";
                return;
            }
            result = 0;
            switch (operation)
            {
                case "+":
                    result = firstnum + secNum;
                    break;
                case "-":
                    result = firstnum - secNum;
                    break;
                case "*":
                    result = firstnum * secNum;
                    break;
                case "/": 
                    //除數為0狀況
                    if(secNum == 0)
                    {
                        MessageBox.Show("被除數不得為0","計算錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        textBox1.Text = "";
                        operation = "";
                        return;
                    }
                    result = firstnum / secNum;
                    break;
                //沒選擇運算元
                default:
                    result = secNum;
                    operation = "";
                    break;
            }

            //結果顯示
            textBox1.Text = result.ToString();
            theValue = result;
            operation = "";
        }

        //清除事件
        private void Clear_Click(object sender, EventArgs e)
        {
            textBox1.Text = "0";
            firstnum = 0;
            secNum = 0;
            result = 0;
            theValue = result;
            operation = "";
        }
    }
}
