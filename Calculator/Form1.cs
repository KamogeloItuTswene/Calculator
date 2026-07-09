using System;
using System.Collections;
using System.Diagnostics;
using System.Diagnostics.Eventing.Reader;
using System.Text.RegularExpressions;
using static System.Net.Mime.MediaTypeNames;

namespace Calculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        readonly string operators = "([\\+\\-\\*\\/\\% ])";

        private void GetTotal()
        {
            string tempDisplayText = txtDisplay.Text;
            double total = 0;
            string[]? tempArray = null;
            //string[] operators = { "+", "-", "*", "/" };+


            /*tempArray = tempDisplayText.Split(operators);

             if (tempDisplayText.Length == 1)
             {
                 if (double.TryParse(tempDisplayText, out double result))
                 {
                     total = result;
                 }
                 else if (operators.Any(word => tempDisplayText.Contains(word)))
                 {
                     anotherTempDisplayText = "0" + tempDisplayText;
                     tempDisplayText = anotherTempDisplayText;
                     total = 0;
                 }
             }*/

            /*if (count > 0)
            {
                if (sOperator.CompareTo("+") == 0)
                {
                    total = double.Parse(txtTotal.Text) + double.Parse(tempArray[0]);
                }
                else if (tempDisplayText.Contains('-'))
                {
                    total = double.Parse(tempArray[0]) - double.Parse(tempArray[1]);
                }
                else if (tempDisplayText.Contains('*'))
                {
                    total = double.Parse(tempArray[0]) * double.Parse(tempArray[1]); 
                }
                else if (tempDisplayText.Contains('/'))
                {
                    total = double.Parse(tempArray[0]) / double.Parse(tempArray[1]);
                }*/
            if (operators.Any(word => tempDisplayText.Contains(word)))
            {
                tempArray = Regex.Split(tempDisplayText, operators);
                ArrayList tempArrayList = new(tempArray);
                int countD = tempDisplayText.AsSpan().Count('/');
                int countM = tempDisplayText.AsSpan().Count('*');
                int countA = tempDisplayText.AsSpan().Count('+');
                int countS = tempDisplayText.AsSpan().Count('-');
                int countMod = tempDisplayText.AsSpan().Count('%');

                Debug.WriteLine("arrayList length: " + tempArrayList.Count);
                for (int x = 0; x < tempArrayList.Count; x++)
                {
                    double num1 = 0;
                    double num2 = 0;
                    Debug.WriteLine("x: {0} x+1:{1} x-1:{2}", x, x + 1, x - 1);

                    if (x > 0)
                    {

                        Debug.WriteLine("num1:{0} num2:{1}", num1, num2);
                        if (countD > 0)
                        {
                            if (tempArrayList[x]?.ToString() == "/")
                            {
                                if (double.TryParse(tempArrayList[x - 1]?.ToString(), out double result))
                                {
                                    num1 = result;
                                }
                                if (double.TryParse(tempArrayList[x + 1]?.ToString(), out double result2))
                                {
                                    num2 = result2;
                                }

                                total = num1 / num2;
                                tempArrayList[x - 1] = total;
                                tempArrayList.RemoveAt(x + 1);
                                tempArrayList.RemoveAt(x);
                                countD--;
                                x = 0;
                            }
                        }
                        else if (countM > 0)
                        {

                            if (tempArrayList[x]?.ToString() == "*")
                            {
                                if (double.TryParse(tempArrayList[x - 1]?.ToString(), out double result))
                                {
                                    num1 = result;
                                }
                                if (double.TryParse(tempArrayList[x + 1]?.ToString(), out double result2))
                                {
                                    num2 = result2;
                                }

                                total = num1 * num2;
                                tempArrayList[x - 1] = total;
                                tempArrayList.RemoveAt(x + 1);
                                tempArrayList.RemoveAt(x);
                                countM--;
                                x = 0;
                            }
                        }
                        else if (countMod > 0)
                        {
                            if (tempArrayList[x]?.ToString() == "%")
                            {
                                string op = string.Empty;
                                if (double.TryParse(tempArrayList[x - 1]?.ToString(), out double result))
                                {
                                    num1 = result;
                                }
                                if (double.TryParse(tempArrayList[x + 1]?.ToString(), out double result2))
                                { 
                                    num2 = result2;
                                    total = num1 % num2; 
                                }
                                else
                                {
                                    num2 = 100;
                                    total = num1 / num2;
                                }

                                    
                                tempArrayList[x - 1] = total;
                                tempArrayList.RemoveAt(x + 1);
                                tempArrayList.RemoveAt(x);
                                countMod--;
                                x = 0;
                            }
                        }
                        else if (countA > 0)
                        {


                            if (tempArrayList[x]?.ToString() == "+")
                            {
                                Debug.WriteLine("In+! countA: {0}", countA);
                                if (double.TryParse(tempArrayList[x - 1]?.ToString(), out double result))
                                {
                                    num1 = result;
                                }
                                if (double.TryParse(tempArrayList[x + 1]?.ToString(), out double result2))
                                {
                                    num2 = result2;
                                }
                                total = num1 + num2;
                                tempArrayList[x - 1] = total;
                                tempArrayList.RemoveAt(x + 1);
                                tempArrayList.RemoveAt(x);
                                countA--;
                                x = 0;
                            }
                        }
                        else if (countS > 0)
                        {
                            if (tempArrayList[x]?.ToString() == "-")
                            {
                                if (double.TryParse(tempArrayList[x - 1]?.ToString(), out double result))
                                {
                                    num1 = result;
                                }
                                if (double.TryParse(tempArrayList[x + 1]?.ToString(), out double result2))
                                {
                                    num2 = result2;
                                }
                                total = num1 - num2;
                                tempArrayList[x - 1] = total;
                                tempArrayList.RemoveAt(x + 1);
                                tempArrayList.RemoveAt(x);
                                countS--;
                                x = 0;
                            }
                        }

                    }
                }
                /* if (tempArray.Length == 2)
                 {
                     if (tempDisplayText.Contains('+'))
                     {
                         total = double.Parse(tempArray[0]) + double.Parse(tempArray[1]);
                     }
                     else if (tempDisplayText.Contains('-'))
                     {
                         total = double.Parse(tempArray[0]) - double.Parse(tempArray[1]);
                     }
                     else if (tempDisplayText.Contains('*'))
                     {
                         total = double.Parse(tempArray[0]) * double.Parse(tempArray[1]);
                     }
                     else if (tempDisplayText.Contains('/'))
                     {
                         total = double.Parse(tempArray[0]) / double.Parse(tempArray[1]);
                         tempArray.
                     }
                 }
                 else
                 {
                     total = double.Parse(tempArray[0]);
                 }*/

            }

            /*if (tempDisplayText.Contains('+'))
            {
                tempArray = tempDisplayText.Split('+');
                if (tempArray.Length == 2)
                {
                    total = double.Parse(tempArray[0]) + double.Parse(tempArray[1]);
                }
                else
                {
                    total = double.Parse(tempArray[0]);
                }

            }
            else if (tempDisplayText.Contains('-'))
            {
                tempArray = tempDisplayText.Split('-');
                total = float.Parse(tempArray[0]) - float.Parse(tempArray[1]);

            }
            else if (tempDisplayText.Contains('*'))
            {
                tempArray = tempDisplayText.Split('*');
                total = float.Parse(tempArray[0]) * float.Parse(tempArray[1]);

            }
            else if (tempDisplayText.Contains('/'))
            {
                tempArray = tempDisplayText.Split('/');
                total = float.Parse(tempArray[0]) / float.Parse(tempArray[1]);

            }
            else
            {
            }*/
            txtTotal.Text = total.ToString();
            txtDisplay.Text = tempDisplayText;

            // count++;


        }

        private void Button1_Click(object sender, EventArgs e)
        {
            /* if (txtTotal.Text != "0")
             {
                txtDisplay.Text = button1.Text;
             }
             else
             {*/
            txtDisplay.Text += button1.Text;
            //}
        }
        private void Button2_Click(object sender, EventArgs e)
        {
            /* if (txtTotal.Text == "0")
             {
                 txtDisplay.Text = button2.Text;

             }
             else
             {*/
            txtDisplay.Text += button2.Text;
            //}
        }

        private void Button3_Click(object sender, EventArgs e)
        {
            /*if (txtTotal.Text == "0")
            {
                txtDisplay.Text = button3.Text;

            }
            else
            {*/
            txtDisplay.Text += button3.Text;
            //}
        }

        private void Button4_Click(object sender, EventArgs e)
        {
            /*  if (txtTotal.Text == "0")
              {
                  txtDisplay.Text = button4.Text;

              }
              else
              {*/
            txtDisplay.Text += button4.Text;
            //}
        }
        private void Button5_Click(object sender, EventArgs e)
        {
            /* if (txtTotal.Text == "0")
             {
                 txtDisplay.Text = button5.Text;

             }
             else
             {*/
            txtDisplay.Text += button5.Text;
            //}
        }
        private void Button6_Click(object sender, EventArgs e)
        {
            /*if (txtTotal.Text == "0")
            {
                txtDisplay.Text = button6.Text;

            }
            else
            {*/
            txtDisplay.Text += button6.Text;
            // }
        }

        private void Button7_Click(object sender, EventArgs e)
        {
            /*  if (txtTotal.Text == "0")
              {
                  txtDisplay.Text = button7.Text;

              }
              else
              {*/
            txtDisplay.Text += button7.Text;
            //}
        }

        private void Button8_Click(object sender, EventArgs e)
        {
            /*if (txtTotal.Text == "0")
            {
                txtDisplay.Text = button8.Text;

            }
            else
            {*/
            txtDisplay.Text += button8.Text;
            // }
        }

        private void Button9_Click(object sender, EventArgs e)
        {
            /*if (txtTotal.Text == "0")
            {
                txtDisplay.Text = button9.Text;
            }
            else
            {*/
            txtDisplay.Text += button9.Text;
            // }
        }

        private void Button0_Click(object sender, EventArgs e)
        {
            txtDisplay.Text += button0.Text;
        }

        private void BtnPlus_Click(object sender, EventArgs e)
        {
            if (txtTotal.Text != "0")
            {
                txtDisplay.Text = txtTotal.Text + btnPlus.Text;
            }
            else
            {
                txtDisplay.Text += btnPlus.Text;
            }
            //getTotal(btnPlus.Text);
        }

        private void BtnDivide_Click(object sender, EventArgs e)
        {
            if (txtTotal.Text != "0")
            {
                txtDisplay.Text = txtTotal.Text + btnDivide.Text;
            }
            else
            {
                txtDisplay.Text += btnDivide.Text;
            }
            // getTotal(btnDivide.Text);
        }

        private void BtnMultiply_Click(object sender, EventArgs e)
        {
            if (txtTotal.Text != "0")
            {
                txtDisplay.Text = txtTotal.Text + btnMultiply.Text;
            }
            else
            {
                txtDisplay.Text += btnMultiply.Text;
            }
            //   getTotal(btnMultiply.Text);
        }

        private void BtnMinus_Click(object sender, EventArgs e)
        {
            if (txtTotal.Text != "0")
            {
                txtDisplay.Text = txtTotal.Text + btnMinus.Text;
            }
            else
            {
                txtDisplay.Text += btnMinus.Text;
            }
            //   getTotal(btnMinus.Text);
        }
        private void BtnEquals_Click(object sender, EventArgs e)
        {
            if (txtTotal.Text == "0")
            {
                GetTotal();
            }
            else
            {
                string[]? tempArr;
                tempArr = Regex.Split(txtDisplay.Text, operators);
                ArrayList arrList = new(tempArr);
                txtDisplay.Text = txtTotal.Text + arrList[^2] + arrList[^1];
                GetTotal();
            }
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            txtDisplay.Text = "";
            txtTotal.Text = "0";
        }

        private void BtnBackspace_Click(object sender, EventArgs e)
        {
            if (txtTotal.Text == "0")
            {
                if (txtDisplay.TextLength > 0)
                {
                    string txtTempTest = txtDisplay.Text[..(txtDisplay.TextLength - 1)];
                    txtDisplay.Text = txtTempTest;
                }
            }
            else
            {
                txtDisplay.Text = "";
                txtTotal.Text = "0";
            }

        }

        private void BtnMod_Click(object sender, EventArgs e)
        {
            if (txtTotal.Text != "0")
            {
                txtDisplay.Text = txtTotal.Text + btnMod.Text;
            }
            else
            {
                txtDisplay.Text += btnMod.Text;
            }
        }

        private void BtnPlusMinus_Click(object sender, EventArgs e)
        {
            if (txtTotal.Text != "0")
            {
                txtDisplay.Text = txtTotal.Text + btnPlusMinus.Text;
            }
           
        }
        
        private void BtnComma_Click(object sender, EventArgs e)
        {
            if (txtTotal.Text == "0" && txtDisplay.Text == "")
            {
                txtDisplay.Text = txtTotal.Text + btnComma.Text;
            }
            else
            {
                txtDisplay.Text += btnComma.Text;
            }
        }
    }
}
