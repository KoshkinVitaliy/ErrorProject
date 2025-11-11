using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;

namespace ErrorProject
{
    public partial class MainWindow : Window
    {
        private List<string> data;

        public MainWindow()
        {
            InitializeComponent();

            InitalizeData();
        }

        private void InitializeData()
        {
            data = new List<string> { "Элемент 1", "Элемент 2", "Элемент 3" };
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            string input = txtInput.Text;

            try
            {
                int number = int.Parse(input);
                int result = number * 2;
                lstResults.Items.Add($"Результат: {result}");
            }
            catch
            {

            }
        }

        private void btnNullReference_Click(object sender, RoutedEventArgs e)
        {
            string text = null;
            int length = text.Length;
            lstResults.Items.Add($"Длина: {length}");
        }

        private void btnFormat_Click(object sender, RoutedEventArgs e)
        {
            string invalidNumber = "abc123";
            int number = int.Parse(invalidNumber);
            lstResults.Items.Add($"Число: {number}");
        }

        private void btnIndex_Click(object sender, RoutedEventArgs e)
        {
            string element = data[10];
            lstResults.Items.Add($"Элемент: {element}");
        }

        private void btnFile_Click(object sender, RoutedEventArgs e)
        {
            string content = File.ReadAllText(@"C:\nonexistent\file.txt");
            lstResults.Items.Add($"Содержимое: {content}");
        }

        private int unusedVariable = 10;

        private void UnusedMethod()
        {
            MessageBox.Show("Этот метод никогда не вызывается");
        }
    }
}